using ToddlerTypeGuard.Services;
using ToddlerTypeGuard.Views;

namespace ToddlerTypeGuard;

public partial class App : Application
{
    private readonly IKeyboardHookService _keyboardHook;

    public App(IKeyboardHookService keyboardHook)
    {
        InitializeComponent();
        _keyboardHook = keyboardHook;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Create MainPage directly with injected service (bypasses Shell DataTemplate)
        return new Window(new MainPage(_keyboardHook));
    }
}