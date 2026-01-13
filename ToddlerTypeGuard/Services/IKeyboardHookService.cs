namespace ToddlerTypeGuard.Services;

/// <summary>
/// Interface for global keyboard hook service
/// </summary>
public interface IKeyboardHookService : IDisposable
{
    /// <summary>
    /// Fired when a key is pressed
    /// </summary>
    event EventHandler<KeyPressedEventArgs>? KeyPressed;

    /// <summary>
    /// Fired when a key is released
    /// </summary>
    event EventHandler<KeyReleasedEventArgs>? KeyReleased;

    /// <summary>
    /// Install the global keyboard hook
    /// </summary>
    void Install();

    /// <summary>
    /// Uninstall the global keyboard hook
    /// </summary>
    void Uninstall();

    /// <summary>
    /// Whether the hook is currently installed
    /// </summary>
    bool IsInstalled { get; }
}

/// <summary>
/// Event args for key pressed events
/// </summary>
public class KeyPressedEventArgs : EventArgs
{
    /// <summary>
    /// The virtual key code of the pressed key
    /// </summary>
    public int VirtualKeyCode { get; init; }

    /// <summary>
    /// The character representation of the key, if applicable
    /// </summary>
    public string? DisplayCharacter { get; init; }

    /// <summary>
    /// Whether this is a system key (Alt combinations)
    /// </summary>
    public bool IsSystemKey { get; init; }
}

/// <summary>
/// Event args for key released events
/// </summary>
public class KeyReleasedEventArgs : EventArgs
{
    /// <summary>
    /// The virtual key code of the released key
    /// </summary>
    public int VirtualKeyCode { get; init; }
}
