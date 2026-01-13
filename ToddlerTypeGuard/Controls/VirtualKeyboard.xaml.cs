using Microsoft.Maui.Controls.Shapes;
using ToddlerTypeGuard.Native;

namespace ToddlerTypeGuard.Controls;

public partial class VirtualKeyboard : ContentView
{
    private readonly Dictionary<int, Border> _keyVisuals = new();

    private static readonly Color NormalKeyColor = Color.FromArgb("#2d4059");
    private static readonly Color PressedKeyColor = Color.FromArgb("#e94560");
    private static readonly Color KeyTextColor = Colors.White;

    public VirtualKeyboard()
    {
        InitializeComponent();
        GenerateKeyboard();
    }

    public void HighlightKey(int vkCode, bool isPressed)
    {
        if (_keyVisuals.TryGetValue(vkCode, out var border))
        {
            border.BackgroundColor = isPressed ? PressedKeyColor : NormalKeyColor;
            if (isPressed)
            {
                // Quick scale animation for feedback
                border.ScaleTo(1.1, 50).ContinueWith(_ =>
                    MainThread.BeginInvokeOnMainThread(() => border.ScaleTo(1.0, 100)));
            }
        }
    }

    private void GenerateKeyboard()
    {
        // Row 0: ` 1 2 3 4 5 6 7 8 9 0 - = Backspace
        var row0Keys = new (int vk, string text, double width)[]
        {
            (VK.OEM_3, "`", 1), (VK.KEY_1, "1", 1), (VK.KEY_2, "2", 1), (VK.KEY_3, "3", 1),
            (VK.KEY_4, "4", 1), (VK.KEY_5, "5", 1), (VK.KEY_6, "6", 1), (VK.KEY_7, "7", 1),
            (VK.KEY_8, "8", 1), (VK.KEY_9, "9", 1), (VK.KEY_0, "0", 1), (VK.OEM_MINUS, "-", 1),
            (VK.OEM_PLUS, "=", 1), (VK.BACK, "Back", 2)
        };
        BuildRow(Row0, row0Keys);

        // Row 1: Tab Q W E R T Y U I O P [ ] \
        var row1Keys = new (int vk, string text, double width)[]
        {
            (VK.TAB, "Tab", 1.5), (VK.Q, "Q", 1), (VK.W, "W", 1), (VK.E, "E", 1),
            (VK.R, "R", 1), (VK.T, "T", 1), (VK.Y, "Y", 1), (VK.U, "U", 1),
            (VK.I, "I", 1), (VK.O, "O", 1), (VK.P, "P", 1), (VK.OEM_4, "[", 1),
            (VK.OEM_6, "]", 1), (VK.OEM_5, "\\", 1.5)
        };
        BuildRow(Row1, row1Keys);

        // Row 2: Caps A S D F G H J K L ; ' Enter
        var row2Keys = new (int vk, string text, double width)[]
        {
            (VK.CAPITAL, "Caps", 1.75), (VK.A, "A", 1), (VK.S, "S", 1), (VK.D, "D", 1),
            (VK.F, "F", 1), (VK.G, "G", 1), (VK.H, "H", 1), (VK.J, "J", 1),
            (VK.K, "K", 1), (VK.L, "L", 1), (VK.OEM_1, ";", 1), (VK.OEM_7, "'", 1),
            (VK.RETURN, "Enter", 2.25)
        };
        BuildRow(Row2, row2Keys);

        // Row 3: Shift Z X C V B N M , . / Shift
        var row3Keys = new (int vk, string text, double width)[]
        {
            (VK.LSHIFT, "Shift", 2.25), (VK.Z, "Z", 1), (VK.X, "X", 1), (VK.C, "C", 1),
            (VK.V, "V", 1), (VK.B, "B", 1), (VK.N, "N", 1), (VK.M, "M", 1),
            (VK.OEM_COMMA, ",", 1), (VK.OEM_PERIOD, ".", 1), (VK.OEM_2, "/", 1),
            (VK.RSHIFT, "Shift", 2.75)
        };
        BuildRow(Row3, row3Keys);

        // Row 4: Ctrl Win Alt Space Alt Win Menu Ctrl
        var row4Keys = new (int vk, string text, double width)[]
        {
            (VK.LCONTROL, "Ctrl", 1.5), (VK.LWIN, "Win", 1.25), (VK.LMENU, "Alt", 1.25),
            (VK.SPACE, "", 6.25), (VK.RMENU, "Alt", 1.25), (VK.RWIN, "Win", 1.25),
            (VK.APPS, "Menu", 1.25), (VK.RCONTROL, "Ctrl", 1.5)
        };
        BuildRow(Row4, row4Keys);
    }

    private void BuildRow(Grid rowGrid, (int vk, string text, double width)[] keys)
    {
        rowGrid.ColumnDefinitions.Clear();
        rowGrid.Children.Clear();

        for (int i = 0; i < keys.Length; i++)
        {
            var (vk, text, width) = keys[i];
            rowGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(width, GridUnitType.Star)));

            var border = CreateKeyVisual(text);
            Grid.SetColumn(border, i);
            rowGrid.Children.Add(border);

            _keyVisuals[vk] = border;
        }
    }

    private static Border CreateKeyVisual(string text)
    {
        var border = new Border
        {
            BackgroundColor = NormalKeyColor,
            StrokeShape = new RoundRectangle { CornerRadius = 6 },
            Stroke = Color.FromArgb("#1a1a2e"),
            StrokeThickness = 1,
            Padding = new Thickness(4),
            Margin = new Thickness(1)
        };

        var label = new Label
        {
            Text = text,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            TextColor = KeyTextColor,
            FontSize = 14,
            FontAttributes = FontAttributes.Bold
        };

        border.Content = label;
        return border;
    }
}
