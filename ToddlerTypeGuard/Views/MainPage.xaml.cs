using Plugin.Maui.Audio;
using ToddlerTypeGuard.Native;
using ToddlerTypeGuard.Services;

namespace ToddlerTypeGuard.Views;

public partial class MainPage : ContentPage
{
    private readonly IKeyboardHookService _keyboardHook;
    private readonly IAudioManager _audioManager;

    // Rainbow color cycling
    private float _hue = 0f;
    private const float HueStep = 0.02f; // Small step for smooth gradient

    // William Tell Overture Finale - sequential notes
    private int _currentNoteIndex = 0;
    private const int TotalNotes = 39;

    public MainPage(IKeyboardHookService keyboardHook)
    {
        InitializeComponent();
        _keyboardHook = keyboardHook;
        _audioManager = AudioManager.Current;

        _keyboardHook.KeyPressed += OnKeyPressed;
        _keyboardHook.KeyReleased += OnKeyReleased;

        // Install hook immediately - OnAppearing may not be reliable
        try
        {
            _keyboardHook.Install();
            Console.WriteLine("[MainPage] Keyboard hook installed in constructor");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MainPage] Failed to install keyboard hook: {ex.Message}");
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("[MainPage] OnAppearing called");

        // Ensure hook is installed
        if (!_keyboardHook.IsInstalled)
        {
            try
            {
                _keyboardHook.Install();
                Console.WriteLine("[MainPage] Keyboard hook installed in OnAppearing");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MainPage] Failed to install keyboard hook: {ex.Message}");
            }
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Uninstall keyboard hook when page disappears
        _keyboardHook.Uninstall();
    }

    private void OnKeyPressed(object? sender, KeyPressedEventArgs e)
    {
        Console.WriteLine($"[MainPage] OnKeyPressed: VK={e.VirtualKeyCode}, Char={e.DisplayCharacter}");

        // Update hero display with the pressed key
        if (!string.IsNullOrEmpty(e.DisplayCharacter))
        {
            HeroCharacterLabel.Text = e.DisplayCharacter;

            // Cycle rainbow color
            var color = GetRainbowColor();
            HeroCharacterLabel.TextColor = color;
            PulseEffect.Fill = new SolidColorBrush(color);

            PlayPulseAnimation();
            PlayNextNote();
        }

        // Highlight key on virtual keyboard
        VirtualKeyboard.HighlightKey(e.VirtualKeyCode, true);
    }

    private void OnKeyReleased(object? sender, KeyReleasedEventArgs e)
    {
        // Unhighlight key on virtual keyboard
        VirtualKeyboard.HighlightKey(e.VirtualKeyCode, false);
    }

    private Color GetRainbowColor()
    {
        // Advance hue slightly for smooth gradient
        _hue += HueStep;
        if (_hue >= 1f)
            _hue = 0f;

        // Convert HSL to RGB (full saturation, medium lightness for vibrant colors)
        return Color.FromHsla(_hue, 1.0, 0.5);
    }

    private async void PlayNextNote()
    {
        try
        {
            // Advance to next note in William Tell Overture
            _currentNoteIndex++;
            if (_currentNoteIndex > TotalNotes)
                _currentNoteIndex = 1; // Loop back to start

            var soundFile = $"note{_currentNoteIndex:D2}.wav";
            var player = _audioManager.CreatePlayer(await FileSystem.OpenAppPackageFileAsync(soundFile));
            player.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MainPage] Failed to play sound: {ex.Message}");
        }
    }

    private async void PlayPulseAnimation()
    {
        // Reset pulse effect
        PulseEffect.Opacity = 0.4;
        PulseEffect.Scale = 0.5;

        // Animate pulse expanding and fading
        await Task.WhenAll(
            PulseEffect.FadeTo(0, 400, Easing.CubicOut),
            PulseEffect.ScaleTo(2.0, 400, Easing.CubicOut)
        );
    }

    private void OnCloseClicked(object? sender, EventArgs e)
    {
        // Release mouse confinement
        NativeMethods.ClipCursor(IntPtr.Zero);

        // Uninstall hook before closing
        _keyboardHook.Uninstall();
        Application.Current?.Quit();
    }
}
