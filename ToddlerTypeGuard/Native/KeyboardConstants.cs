namespace ToddlerTypeGuard.Native;

/// <summary>
/// Virtual key codes for keyboard input handling
/// </summary>
public static class VK
{
    // Modifier Keys
    public const int SHIFT = 0x10;
    public const int CONTROL = 0x11;
    public const int MENU = 0x12;       // Alt key
    public const int LWIN = 0x5B;       // Left Windows key
    public const int RWIN = 0x5C;       // Right Windows key
    public const int LSHIFT = 0xA0;
    public const int RSHIFT = 0xA1;
    public const int LCONTROL = 0xA2;
    public const int RCONTROL = 0xA3;
    public const int LMENU = 0xA4;      // Left Alt
    public const int RMENU = 0xA5;      // Right Alt

    // Special Keys
    public const int BACK = 0x08;       // Backspace
    public const int TAB = 0x09;
    public const int RETURN = 0x0D;     // Enter
    public const int ESCAPE = 0x1B;
    public const int SPACE = 0x20;
    public const int DELETE = 0x2E;
    public const int CAPITAL = 0x14;    // Caps Lock

    // Navigation
    public const int LEFT = 0x25;
    public const int UP = 0x26;
    public const int RIGHT = 0x27;
    public const int DOWN = 0x28;
    public const int HOME = 0x24;
    public const int END = 0x23;
    public const int PRIOR = 0x21;      // Page Up
    public const int NEXT = 0x22;       // Page Down
    public const int INSERT = 0x2D;

    // Function Keys
    public const int F1 = 0x70;
    public const int F2 = 0x71;
    public const int F3 = 0x72;
    public const int F4 = 0x73;
    public const int F5 = 0x74;
    public const int F6 = 0x75;
    public const int F7 = 0x76;
    public const int F8 = 0x77;
    public const int F9 = 0x78;
    public const int F10 = 0x79;
    public const int F11 = 0x7A;
    public const int F12 = 0x7B;

    // Number Keys (top row)
    public const int KEY_0 = 0x30;
    public const int KEY_1 = 0x31;
    public const int KEY_2 = 0x32;
    public const int KEY_3 = 0x33;
    public const int KEY_4 = 0x34;
    public const int KEY_5 = 0x35;
    public const int KEY_6 = 0x36;
    public const int KEY_7 = 0x37;
    public const int KEY_8 = 0x38;
    public const int KEY_9 = 0x39;

    // Letter Keys (A-Z)
    public const int A = 0x41;
    public const int B = 0x42;
    public const int C = 0x43;
    public const int D = 0x44;
    public const int E = 0x45;
    public const int F = 0x46;
    public const int G = 0x47;
    public const int H = 0x48;
    public const int I = 0x49;
    public const int J = 0x4A;
    public const int K = 0x4B;
    public const int L = 0x4C;
    public const int M = 0x4D;
    public const int N = 0x4E;
    public const int O = 0x4F;
    public const int P = 0x50;
    public const int Q = 0x51;
    public const int R = 0x52;
    public const int S = 0x53;
    public const int T = 0x54;
    public const int U = 0x55;
    public const int V = 0x56;
    public const int W = 0x57;
    public const int X = 0x58;
    public const int Y = 0x59;
    public const int Z = 0x5A;

    // OEM Keys (symbols)
    public const int OEM_1 = 0xBA;      // ;:
    public const int OEM_PLUS = 0xBB;   // =+
    public const int OEM_COMMA = 0xBC;  // ,<
    public const int OEM_MINUS = 0xBD;  // -_
    public const int OEM_PERIOD = 0xBE; // .>
    public const int OEM_2 = 0xBF;      // /?
    public const int OEM_3 = 0xC0;      // `~
    public const int OEM_4 = 0xDB;      // [{
    public const int OEM_5 = 0xDC;      // \|
    public const int OEM_6 = 0xDD;      // ]}
    public const int OEM_7 = 0xDE;      // '"

    // Numpad
    public const int NUMPAD0 = 0x60;
    public const int NUMPAD1 = 0x61;
    public const int NUMPAD2 = 0x62;
    public const int NUMPAD3 = 0x63;
    public const int NUMPAD4 = 0x64;
    public const int NUMPAD5 = 0x65;
    public const int NUMPAD6 = 0x66;
    public const int NUMPAD7 = 0x67;
    public const int NUMPAD8 = 0x68;
    public const int NUMPAD9 = 0x69;
    public const int MULTIPLY = 0x6A;
    public const int ADD = 0x6B;
    public const int SUBTRACT = 0x6D;
    public const int DECIMAL = 0x6E;
    public const int DIVIDE = 0x6F;
    public const int NUMLOCK = 0x90;

    // Other
    public const int SNAPSHOT = 0x2C;   // Print Screen
    public const int SCROLL = 0x91;     // Scroll Lock
    public const int PAUSE = 0x13;
    public const int APPS = 0x5D;       // Context menu key
}
