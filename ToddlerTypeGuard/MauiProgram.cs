using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using ToddlerTypeGuard.Native;
using ToddlerTypeGuard.Services;
using ToddlerTypeGuard.Views;

#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
using WinRT.Interop;
#endif

namespace ToddlerTypeGuard;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register services
        builder.Services.AddSingleton<IKeyboardHookService, KeyboardHookService>();
        builder.Services.AddTransient<MainPage>();

#if WINDOWS
        builder.ConfigureLifecycleEvents(events =>
        {
            events.AddWindows(windows =>
            {
                windows.OnWindowCreated(window =>
                {
                    try
                    {
                        Console.WriteLine("[MauiProgram] OnWindowCreated starting...");

                        // Get native window handle
                        IntPtr hWnd = WindowNative.GetWindowHandle(window);
                        WindowId windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
                        AppWindow appWindow = AppWindow.GetFromWindowId(windowId);

                        Console.WriteLine("[MauiProgram] Setting fullscreen...");

                        // Set to fullscreen mode (covers taskbar completely)
                        appWindow.SetPresenter(AppWindowPresenterKind.FullScreen);

                        Console.WriteLine("[MauiProgram] Fullscreen set successfully");

                        // Confine mouse cursor to the window after a short delay
                        // (need to wait for fullscreen to complete)
                        Task.Delay(500).ContinueWith(_ =>
                        {
                            if (NativeMethods.GetWindowRect(hWnd, out RECT rect))
                            {
                                NativeMethods.ClipCursor(ref rect);
                                Console.WriteLine($"[MauiProgram] Mouse confined to: {rect.Left},{rect.Top} - {rect.Right},{rect.Bottom}");
                            }
                        });
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[MauiProgram] ERROR in OnWindowCreated: {ex.Message}");
                    }
                });
            });
        });
#endif

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
