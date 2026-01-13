using System.Runtime.InteropServices;
using ToddlerTypeGuard.Native;

namespace ToddlerTypeGuard.Services;

/// <summary>
/// Global low-level keyboard hook service that intercepts all keyboard input
/// and suppresses system shortcuts while providing visual feedback events.
/// </summary>
public sealed class KeyboardHookService : IKeyboardHookService
{
    private IntPtr _hookId = IntPtr.Zero;
    private NativeMethods.LowLevelKeyboardProc? _hookCallback;
    private readonly HashSet<int> _currentlyPressedKeys = new();
    private bool _disposed;

    public event EventHandler<KeyPressedEventArgs>? KeyPressed;
    public event EventHandler<KeyReleasedEventArgs>? KeyReleased;

    public bool IsInstalled => _hookId != IntPtr.Zero;

    public void Install()
    {
        if (_hookId != IntPtr.Zero) return;

        // CRITICAL: Store delegate as class field to prevent GC
        _hookCallback = HookCallback;

        // For WH_KEYBOARD_LL, get the module handle from the current process
        using var curProcess = System.Diagnostics.Process.GetCurrentProcess();
        using var curModule = curProcess.MainModule;
        IntPtr moduleHandle = curModule?.BaseAddress ?? IntPtr.Zero;
        Console.WriteLine($"[KeyboardHook] Module handle: {moduleHandle}");

        _hookId = NativeMethods.SetWindowsHookEx(
            NativeMethods.WH_KEYBOARD_LL,
            _hookCallback,
            moduleHandle,
            0);

        if (_hookId == IntPtr.Zero)
        {
            int error = Marshal.GetLastWin32Error();
            Console.WriteLine($"[KeyboardHook] FAILED to install. Error: {error}");
            throw new InvalidOperationException($"Failed to install keyboard hook. Win32 Error: {error}");
        }

        Console.WriteLine($"[KeyboardHook] Installed successfully. Hook ID: {_hookId}");
    }

    public void Uninstall()
    {
        if (_hookId != IntPtr.Zero)
        {
            NativeMethods.UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
            _hookCallback = null;
            _currentlyPressedKeys.Clear();
            Console.WriteLine("[KeyboardHook] Uninstalled");
        }
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var kbd = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
            int vkCode = (int)kbd.vkCode;
            int msg = wParam.ToInt32();

            bool isKeyDown = msg == NativeMethods.WM_KEYDOWN || msg == NativeMethods.WM_SYSKEYDOWN;
            bool isKeyUp = msg == NativeMethods.WM_KEYUP || msg == NativeMethods.WM_SYSKEYUP;
            bool isSystemKey = msg == NativeMethods.WM_SYSKEYDOWN || msg == NativeMethods.WM_SYSKEYUP;

            Console.WriteLine($"[KeyboardHook] Key: {vkCode}, Down: {isKeyDown}, Up: {isKeyUp}");

            if (isKeyDown)
            {
                // Only fire event for new key presses (not key repeat)
                if (!_currentlyPressedKeys.Contains(vkCode))
                {
                    _currentlyPressedKeys.Add(vkCode);
                    RaiseKeyPressed(vkCode, isSystemKey);
                }
            }
            else if (isKeyUp)
            {
                _currentlyPressedKeys.Remove(vkCode);
                RaiseKeyReleased(vkCode);
            }

            // Suppress ALL keys to prevent any system actions
            // The only exception is Ctrl+Alt+Delete which is handled at kernel level
            return (IntPtr)1;
        }

        return NativeMethods.CallNextHookEx(_hookId, nCode, wParam, lParam);
    }

    private void RaiseKeyPressed(int vkCode, bool isSystemKey)
    {
        var displayChar = GetDisplayCharacter(vkCode);

        var args = new KeyPressedEventArgs
        {
            VirtualKeyCode = vkCode,
            DisplayCharacter = displayChar,
            IsSystemKey = isSystemKey
        };

        Console.WriteLine($"[KeyboardHook] Raising KeyPressed event for VK={vkCode}");

        // Marshal to UI thread
        if (Application.Current?.Dispatcher is { } dispatcher)
        {
            dispatcher.Dispatch(() => KeyPressed?.Invoke(this, args));
        }
        else
        {
            Console.WriteLine("[KeyboardHook] WARNING: No dispatcher available!");
        }
    }

    private void RaiseKeyReleased(int vkCode)
    {
        var args = new KeyReleasedEventArgs { VirtualKeyCode = vkCode };

        if (Application.Current?.Dispatcher is { } dispatcher)
        {
            dispatcher.Dispatch(() => KeyReleased?.Invoke(this, args));
        }
    }

    private static string? GetDisplayCharacter(int vkCode)
    {
        // Letters A-Z
        if (vkCode >= VK.A && vkCode <= VK.Z)
        {
            return ((char)vkCode).ToString();
        }

        // Numbers 0-9
        if (vkCode >= VK.KEY_0 && vkCode <= VK.KEY_9)
        {
            return ((char)vkCode).ToString();
        }

        // Numpad 0-9
        if (vkCode >= VK.NUMPAD0 && vkCode <= VK.NUMPAD9)
        {
            return (vkCode - VK.NUMPAD0).ToString();
        }

        // Special keys with display text
        return vkCode switch
        {
            VK.SPACE => " ",
            VK.RETURN => "Enter",
            VK.TAB => "Tab",
            VK.BACK => "Back",
            VK.ESCAPE => "Esc",
            VK.DELETE => "Del",
            VK.CAPITAL => "Caps",
            VK.SHIFT or VK.LSHIFT or VK.RSHIFT => "Shift",
            VK.CONTROL or VK.LCONTROL or VK.RCONTROL => "Ctrl",
            VK.MENU or VK.LMENU or VK.RMENU => "Alt",
            VK.LWIN or VK.RWIN => "Win",
            VK.LEFT => "<",
            VK.RIGHT => ">",
            VK.UP => "^",
            VK.DOWN => "v",
            VK.F1 => "F1",
            VK.F2 => "F2",
            VK.F3 => "F3",
            VK.F4 => "F4",
            VK.F5 => "F5",
            VK.F6 => "F6",
            VK.F7 => "F7",
            VK.F8 => "F8",
            VK.F9 => "F9",
            VK.F10 => "F10",
            VK.F11 => "F11",
            VK.F12 => "F12",
            VK.OEM_1 => ";",
            VK.OEM_PLUS => "=",
            VK.OEM_COMMA => ",",
            VK.OEM_MINUS => "-",
            VK.OEM_PERIOD => ".",
            VK.OEM_2 => "/",
            VK.OEM_3 => "`",
            VK.OEM_4 => "[",
            VK.OEM_5 => "\\",
            VK.OEM_6 => "]",
            VK.OEM_7 => "'",
            VK.MULTIPLY => "*",
            VK.ADD => "+",
            VK.SUBTRACT => "-",
            VK.DECIMAL => ".",
            VK.DIVIDE => "/",
            _ => null
        };
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            Uninstall();
            _disposed = true;
        }
    }
}
