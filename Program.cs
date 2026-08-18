using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

internal class Program
{
    // ========================================================
    // Configuration
    // ========================================================

    private const string ObsProcessName = "obs64";

    private const string LinuxHost = "deck";
    private const int LinuxPort = 5000;

    private const int WH_KEYBOARD_LL = 13;

    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;


    // ========================================================
    // Linux evdev key codes
    // ========================================================

    private const int KEY_ESC = 1;

    private const int KEY_1 = 2;
    private const int KEY_2 = 3;
    private const int KEY_3 = 4;
    private const int KEY_4 = 5;
    private const int KEY_5 = 6;
    private const int KEY_6 = 7;
    private const int KEY_7 = 8;
    private const int KEY_8 = 9;
    private const int KEY_9 = 10;
    private const int KEY_0 = 11;

    private const int KEY_MINUS = 12;
    private const int KEY_EQUAL = 13;

    private const int KEY_BACKSPACE = 14;
    private const int KEY_TAB = 15;

    private const int KEY_Q = 16;
    private const int KEY_W = 17;
    private const int KEY_E = 18;
    private const int KEY_R = 19;
    private const int KEY_T = 20;
    private const int KEY_Y = 21;
    private const int KEY_U = 22;
    private const int KEY_I = 23;
    private const int KEY_O = 24;
    private const int KEY_P = 25;

    private const int KEY_LEFTBRACE = 26;
    private const int KEY_RIGHTBRACE = 27;

    private const int KEY_ENTER = 28;
    private const int KEY_LEFTCTRL = 29;

    private const int KEY_A = 30;
    private const int KEY_S = 31;
    private const int KEY_D = 32;
    private const int KEY_F = 33;
    private const int KEY_G = 34;
    private const int KEY_H = 35;
    private const int KEY_J = 36;
    private const int KEY_K = 37;
    private const int KEY_L = 38;

    private const int KEY_SEMICOLON = 39;
    private const int KEY_APOSTROPHE = 40;
    private const int KEY_GRAVE = 41;

    private const int KEY_LEFTSHIFT = 42;
    private const int KEY_BACKSLASH = 43;

    private const int KEY_Z = 44;
    private const int KEY_X = 45;
    private const int KEY_C = 46;
    private const int KEY_V = 47;
    private const int KEY_B = 48;
    private const int KEY_N = 49;
    private const int KEY_M = 50;

    private const int KEY_COMMA = 51;
    private const int KEY_DOT = 52;
    private const int KEY_SLASH = 53;

    private const int KEY_RIGHTSHIFT = 54;

    private const int KEY_KPASTERISK = 55;
    private const int KEY_LEFTALT = 56;
    private const int KEY_SPACE = 57;
    private const int KEY_CAPSLOCK = 58;

    private const int KEY_F1 = 59;
    private const int KEY_F2 = 60;
    private const int KEY_F3 = 61;
    private const int KEY_F4 = 62;
    private const int KEY_F5 = 63;
    private const int KEY_F6 = 64;
    private const int KEY_F7 = 65;
    private const int KEY_F8 = 66;
    private const int KEY_F9 = 67;
    private const int KEY_F10 = 68;

    private const int KEY_NUMLOCK = 69;
    private const int KEY_SCROLLLOCK = 70;

    private const int KEY_F11 = 87;
    private const int KEY_F12 = 88;

    private const int KEY_RIGHTCTRL = 97;
    private const int KEY_RIGHTALT = 100;

    private const int KEY_HOME = 102;
    private const int KEY_UP = 103;
    private const int KEY_PAGEUP = 104;

    private const int KEY_LEFT = 105;
    private const int KEY_RIGHT = 106;

    private const int KEY_END = 107;
    private const int KEY_DOWN = 108;
    private const int KEY_PAGEDOWN = 109;

    private const int KEY_INSERT = 110;
    private const int KEY_DELETE = 111;

    private const int KEY_LEFTMETA = 125;
    private const int KEY_RIGHTMETA = 126;


    // ========================================================
    // Windows virtual key constants
    // ========================================================

    private const int VK_BACK = 0x08;
    private const int VK_TAB = 0x09;
    private const int VK_RETURN = 0x0D;
    private const int VK_SHIFT = 0x10;
    private const int VK_CONTROL = 0x11;
    private const int VK_MENU = 0x12;
    private const int VK_PAUSE = 0x13;
    private const int VK_CAPITAL = 0x14;
    private const int VK_ESCAPE = 0x1B;
    private const int VK_SPACE = 0x20;

    private const int VK_PRIOR = 0x21;
    private const int VK_NEXT = 0x22;
    private const int VK_END = 0x23;
    private const int VK_HOME = 0x24;
    private const int VK_LEFT = 0x25;
    private const int VK_UP = 0x26;
    private const int VK_RIGHT = 0x27;
    private const int VK_DOWN = 0x28;

    private const int VK_INSERT = 0x2D;
    private const int VK_DELETE = 0x2E;

    private const int VK_LWIN = 0x5B;
    private const int VK_RWIN = 0x5C;

    private const int VK_NUMLOCK = 0x90;
    private const int VK_SCROLL = 0x91;

    private const int VK_F1 = 0x70;
    private const int VK_F2 = 0x71;
    private const int VK_F3 = 0x72;
    private const int VK_F4 = 0x73;
    private const int VK_F5 = 0x74;
    private const int VK_F6 = 0x75;
    private const int VK_F7 = 0x76;
    private const int VK_F8 = 0x77;
    private const int VK_F9 = 0x78;
    private const int VK_F10 = 0x79;
    private const int VK_F11 = 0x7A;
    private const int VK_F12 = 0x7B;


    // ========================================================
    // State
    // ========================================================

    private static volatile bool obsForeground;

    private static UdpClient? udp;
    private static IPEndPoint? linuxEndpoint;

    private static HookProc? hookCallback;
    private static IntPtr hookHandle;


    // ========================================================
    // Keys currently held on Linux
    //
    // IMPORTANT:
    //
    // This tracks the keys that THIS bridge has sent DOWN.
    //
    // If OBS loses focus before Windows sends the corresponding
    // KEYUP, we can explicitly release them on Linux.
    // ========================================================

    private static readonly HashSet<int> HeldKeys = new();

    private static readonly object HeldKeysLock = new();


    // ========================================================
    // Standard VK mapping
    // ========================================================

    private static readonly Dictionary<int, int> VkToEvdev = new()
    {
        // Numbers

        { 0x31, KEY_1 },
        { 0x32, KEY_2 },
        { 0x33, KEY_3 },
        { 0x34, KEY_4 },
        { 0x35, KEY_5 },
        { 0x36, KEY_6 },
        { 0x37, KEY_7 },
        { 0x38, KEY_8 },
        { 0x39, KEY_9 },
        { 0x30, KEY_0 },


        // Letters

        { 0x41, KEY_A },
        { 0x42, KEY_B },
        { 0x43, KEY_C },
        { 0x44, KEY_D },
        { 0x45, KEY_E },
        { 0x46, KEY_F },
        { 0x47, KEY_G },
        { 0x48, KEY_H },
        { 0x49, KEY_I },
        { 0x4A, KEY_J },
        { 0x4B, KEY_K },
        { 0x4C, KEY_L },
        { 0x4D, KEY_M },
        { 0x4E, KEY_N },
        { 0x4F, KEY_O },
        { 0x50, KEY_P },
        { 0x51, KEY_Q },
        { 0x52, KEY_R },
        { 0x53, KEY_S },
        { 0x54, KEY_T },
        { 0x55, KEY_U },
        { 0x56, KEY_V },
        { 0x57, KEY_W },
        { 0x58, KEY_X },
        { 0x59, KEY_Y },
        { 0x5A, KEY_Z },


        // Common

        { VK_ESCAPE, KEY_ESC },
        { VK_BACK, KEY_BACKSPACE },
        { VK_TAB, KEY_TAB },
        { VK_RETURN, KEY_ENTER },
        { VK_SPACE, KEY_SPACE },


        // Navigation

        { VK_HOME, KEY_HOME },
        { VK_END, KEY_END },
        { VK_PRIOR, KEY_PAGEUP },
        { VK_NEXT, KEY_PAGEDOWN },

        { VK_LEFT, KEY_LEFT },
        { VK_RIGHT, KEY_RIGHT },
        { VK_UP, KEY_UP },
        { VK_DOWN, KEY_DOWN },

        { VK_INSERT, KEY_INSERT },
        { VK_DELETE, KEY_DELETE },


        // Function keys

        { VK_F1, KEY_F1 },
        { VK_F2, KEY_F2 },
        { VK_F3, KEY_F3 },
        { VK_F4, KEY_F4 },
        { VK_F5, KEY_F5 },
        { VK_F6, KEY_F6 },
        { VK_F7, KEY_F7 },
        { VK_F8, KEY_F8 },
        { VK_F9, KEY_F9 },
        { VK_F10, KEY_F10 },
        { VK_F11, KEY_F11 },
        { VK_F12, KEY_F12 },


        // Lock keys

        { VK_CAPITAL, KEY_CAPSLOCK },
        { VK_NUMLOCK, KEY_NUMLOCK },
        { VK_SCROLL, KEY_SCROLLLOCK },
    };


    // ========================================================
    // Scan code mapping
    // ========================================================

    private static readonly Dictionary<uint, int> ScanCodeToEvdev = new()
    {
        // Number row

        { 0x02, KEY_1 },
        { 0x03, KEY_2 },
        { 0x04, KEY_3 },
        { 0x05, KEY_4 },
        { 0x06, KEY_5 },
        { 0x07, KEY_6 },
        { 0x08, KEY_7 },
        { 0x09, KEY_8 },
        { 0x0A, KEY_9 },
        { 0x0B, KEY_0 },

        { 0x0C, KEY_MINUS },
        { 0x0D, KEY_EQUAL },


        // Q row

        { 0x10, KEY_Q },
        { 0x11, KEY_W },
        { 0x12, KEY_E },
        { 0x13, KEY_R },
        { 0x14, KEY_T },
        { 0x15, KEY_Y },
        { 0x16, KEY_U },
        { 0x17, KEY_I },
        { 0x18, KEY_O },
        { 0x19, KEY_P },

        { 0x1A, KEY_LEFTBRACE },
        { 0x1B, KEY_RIGHTBRACE },


        // A row

        { 0x1E, KEY_A },
        { 0x1F, KEY_S },
        { 0x20, KEY_D },
        { 0x21, KEY_F },
        { 0x22, KEY_G },
        { 0x23, KEY_H },
        { 0x24, KEY_J },
        { 0x25, KEY_K },
        { 0x26, KEY_L },

        { 0x27, KEY_SEMICOLON },
        { 0x28, KEY_APOSTROPHE },
        { 0x29, KEY_GRAVE },


        // Z row

        { 0x2C, KEY_Z },
        { 0x2D, KEY_X },
        { 0x2E, KEY_C },
        { 0x2F, KEY_V },
        { 0x30, KEY_B },
        { 0x31, KEY_N },
        { 0x32, KEY_M },

        { 0x33, KEY_COMMA },
        { 0x34, KEY_DOT },
        { 0x35, KEY_SLASH },


        // Modifiers

        { 0x1D, KEY_LEFTCTRL },
        { 0x11D, KEY_RIGHTCTRL },

        { 0x38, KEY_LEFTALT },
        { 0x138, KEY_RIGHTALT },

        { 0x2A, KEY_LEFTSHIFT },
        { 0x36, KEY_RIGHTSHIFT },

        { 0x15B, KEY_LEFTMETA },
        { 0x15C, KEY_RIGHTMETA },


        // Other

        { 0x01, KEY_ESC },
        { 0x0E, KEY_BACKSPACE },
        { 0x0F, KEY_TAB },
        { 0x1C, KEY_ENTER },
        { 0x39, KEY_SPACE },

        { 0x3A, KEY_CAPSLOCK },

        { 0x3B, KEY_F1 },
        { 0x3C, KEY_F2 },
        { 0x3D, KEY_F3 },
        { 0x3E, KEY_F4 },
        { 0x3F, KEY_F5 },
        { 0x40, KEY_F6 },
        { 0x41, KEY_F7 },
        { 0x42, KEY_F8 },
        { 0x43, KEY_F9 },
        { 0x44, KEY_F10 },

        { 0x57, KEY_F11 },
        { 0x58, KEY_F12 },
    };


    // ========================================================
    // Release all currently held keys
    // ========================================================

    private static void ReleaseAllKeys()
    {
        int[] keys;

        lock (HeldKeysLock)
        {
            if (HeldKeys.Count == 0)
                return;

            keys = new int[HeldKeys.Count];
            HeldKeys.CopyTo(keys);
            HeldKeys.Clear();
        }


        Console.WriteLine(
            $"[OBS] Releasing {keys.Length} held key(s)."
        );


        foreach (int key in keys)
        {
            SendKey(
                key,
                0
            );

            Console.WriteLine(
                $"[RELEASE] EVDEV={key}"
            );
        }
    }


    // ========================================================
    // Update OBS foreground state
    // ========================================================

    private static void SetObsForeground(
        bool state
    )
    {
        bool previous =
            obsForeground;

        if (previous == state)
            return;


        obsForeground = state;


        if (state)
        {
            Console.WriteLine(
                "[OBS] foreground -> " +
                "INPUT BRIDGE ACTIVE"
            );
        }
        else
        {
            Console.WriteLine(
                "[OBS] background -> " +
                "INPUT BRIDGE INACTIVE"
            );


            // ------------------------------------------------
            // CRITICAL:
            //
            // OBS lost focus.
            //
            // Immediately release everything that the bridge
            // believes is currently held on Linux.
            // ------------------------------------------------

            ReleaseAllKeys();
        }
    }


    // ========================================================
    // OBS foreground watcher
    // ========================================================

    private static void WatchObs()
    {
        bool lastState =
            false;


        while (true)
        {
            bool currentState =
                IsObsForeground();


            SetObsForeground(
                currentState
            );


            lastState =
                currentState;


            Thread.Sleep(50);
        }
    }


    private static bool IsObsForeground()
    {
        IntPtr hwnd =
            GetForegroundWindow();


        if (hwnd == IntPtr.Zero)
            return false;


        GetWindowThreadProcessId(
            hwnd,
            out uint pid
        );


        if (pid == 0)
            return false;


        try
        {
            using Process process =
                Process.GetProcessById(
                    (int)pid
                );


            return process.ProcessName.Equals(
                ObsProcessName,
                StringComparison.OrdinalIgnoreCase
            );
        }
        catch
        {
            return false;
        }
    }


    // ========================================================
    // UDP
    // ========================================================

    private static void SetupUdp()
    {
        IPAddress[] addresses =
            Dns.GetHostAddresses(
                LinuxHost
            );


        if (addresses.Length == 0)
        {
            throw new Exception(
                $"Unable to resolve Linux host: {LinuxHost}"
            );
        }


        IPAddress? ipv4 =
            null;


        foreach (IPAddress address in addresses)
        {
            if (
                address.AddressFamily ==
                AddressFamily.InterNetwork
            )
            {
                ipv4 =
                    address;

                break;
            }
        }


        if (ipv4 == null)
        {
            throw new Exception(
                $"No IPv4 address found for {LinuxHost}"
            );
        }


        linuxEndpoint =
            new IPEndPoint(
                ipv4,
                LinuxPort
            );


        udp =
            new UdpClient(
                AddressFamily.InterNetwork
            );


        Console.WriteLine(
            $"Linux target: {linuxEndpoint}"
        );
    }


    private static void SendKey(
        int evdev,
        int value
    )
    {
        if (
            udp == null ||
            linuxEndpoint == null
        )
        {
            return;
        }


        string message =
            $"{evdev} {value}";


        byte[] data =
            Encoding.ASCII.GetBytes(
                message
            );


        try
        {
            udp.Send(
                data,
                data.Length,
                linuxEndpoint
            );
        }
        catch
        {
            // Never allow network errors to break
            // the keyboard hook.
        }
    }


    // ========================================================
    // Track key state
    // ========================================================

    private static void TrackKey(
        int evdev,
        int value
    )
    {
        lock (HeldKeysLock)
        {
            if (value != 0)
            {
                HeldKeys.Add(
                    evdev
                );
            }
            else
            {
                HeldKeys.Remove(
                    evdev
                );
            }
        }
    }


    // ========================================================
    // Keyboard hook
    // ========================================================

    private delegate IntPtr HookProc(
        int nCode,
        IntPtr wParam,
        IntPtr lParam
    );


    private static IntPtr KeyboardHook(
        int nCode,
        IntPtr wParam,
        IntPtr lParam
    )
    {
        if (nCode < 0)
        {
            return CallNextHookEx(
                IntPtr.Zero,
                nCode,
                wParam,
                lParam
            );
        }


        // ----------------------------------------------------
        // IMPORTANT:
        //
        // Re-check OBS state on every keyboard event.
        //
        // This closes the small race window between the
        // foreground watcher polling intervals.
        // ----------------------------------------------------

        bool actualObsForeground =
            IsObsForeground();


        if (
            actualObsForeground !=
            obsForeground
        )
        {
            SetObsForeground(
                actualObsForeground
            );
        }


        // ----------------------------------------------------
        // OBS not focused:
        //
        // Completely transparent.
        // ----------------------------------------------------

        if (!obsForeground)
        {
            return CallNextHookEx(
                IntPtr.Zero,
                nCode,
                wParam,
                lParam
            );
        }


        bool keyDown =
            wParam == (IntPtr)WM_KEYDOWN ||
            wParam == (IntPtr)WM_SYSKEYDOWN;


        bool keyUp =
            wParam == (IntPtr)WM_KEYUP ||
            wParam == (IntPtr)WM_SYSKEYUP;


        if (
            !keyDown &&
            !keyUp
        )
        {
            return CallNextHookEx(
                IntPtr.Zero,
                nCode,
                wParam,
                lParam
            );
        }


        KBDLLHOOKSTRUCT keyboard =
            Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(
                lParam
            );


        int vkCode =
            (int)keyboard.vkCode;


        uint scanCode =
            keyboard.scanCode;


        // ----------------------------------------------------
        // Extended scan code
        // ----------------------------------------------------

        bool extended =
            (keyboard.flags & LLKHF_EXTENDED) != 0;


        uint physicalScanCode =
            extended
                ? scanCode | 0x100
                : scanCode;


        // ----------------------------------------------------
        // Resolve Linux key code.
        // ----------------------------------------------------

        int linuxKeyCode;


        if (
            !ScanCodeToEvdev.TryGetValue(
                physicalScanCode,
                out linuxKeyCode
            )
        )
        {
            if (
                !VkToEvdev.TryGetValue(
                    vkCode,
                    out linuxKeyCode
                )
            )
            {
                Console.WriteLine(
                    $"VK=0x{vkCode:X2} " +
                    $"SCAN=0x{physicalScanCode:X} " +
                    "UNMAPPED " +
                    $"{(keyDown ? "DOWN" : "UP")}"
                );


                // OBS owns the keyboard while focused.
                return (IntPtr)1;
            }
        }


        int value =
            keyDown
                ? 1
                : 0;


        // ----------------------------------------------------
        // Send to Linux.
        // ----------------------------------------------------

        SendKey(
            linuxKeyCode,
            value
        );


        // ----------------------------------------------------
        // Track state AFTER sending.
        //
        // This means HeldKeys always describes the state
        // that we believe exists on the Linux side.
        // ----------------------------------------------------

        TrackKey(
            linuxKeyCode,
            value
        );


        Console.WriteLine(
            $"VK=0x{vkCode:X2} " +
            $"SCAN=0x{physicalScanCode:X} " +
            $"EVDEV={linuxKeyCode} " +
            $"{(keyDown ? "DOWN" : "UP")}"
        );


        // ----------------------------------------------------
        // OBS owns the keyboard.
        // ----------------------------------------------------

        return (IntPtr)1;
    }


    // ========================================================
    // KBDLLHOOKSTRUCT
    // ========================================================

    [StructLayout(
        LayoutKind.Sequential
    )]
    private struct KBDLLHOOKSTRUCT
    {
        public uint vkCode;
        public uint scanCode;
        public uint flags;
        public uint time;
        public UIntPtr dwExtraInfo;
    }


    private const uint LLKHF_EXTENDED = 0x01;


    // ========================================================
    // Windows message loop
    // ========================================================

    private static void RunMessageLoop()
    {
        Console.WriteLine(
            "Keyboard message loop started."
        );


        while (true)
        {
            int result =
                GetMessage(
                    out MSG msg,
                    IntPtr.Zero,
                    0,
                    0
                );


            if (result == -1)
            {
                Console.WriteLine(
                    "GetMessage failed."
                );

                break;
            }


            if (result == 0)
            {
                break;
            }


            TranslateMessage(
                ref msg
            );


            DispatchMessage(
                ref msg
            );
        }
    }


    // ========================================================
    // Windows structures
    // ========================================================

    [StructLayout(
        LayoutKind.Sequential
    )]
    private struct POINT
    {
        public int X;
        public int Y;
    }


    [StructLayout(
        LayoutKind.Sequential
    )]
    private struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public UIntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public POINT pt;
    }


    // ========================================================
    // Windows API
    // ========================================================

    [DllImport(
        "user32.dll",
        SetLastError = true
    )]
    private static extern IntPtr SetWindowsHookEx(
        int idHook,
        HookProc lpfn,
        IntPtr hMod,
        uint dwThreadId
    );


    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(
        IntPtr hhk,
        int nCode,
        IntPtr wParam,
        IntPtr lParam
    );


    [DllImport("user32.dll")]
    private static extern bool UnhookWindowsHookEx(
        IntPtr hhk
    );


    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();


    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(
        IntPtr hWnd,
        out uint lpdwProcessId
    );


    [DllImport(
        "kernel32.dll",
        CharSet = CharSet.Unicode
    )]
    private static extern IntPtr GetModuleHandle(
        string? lpModuleName
    );


    [DllImport(
        "user32.dll",
        SetLastError = true
    )]
    private static extern int GetMessage(
        out MSG lpMsg,
        IntPtr hWnd,
        uint wMsgFilterMin,
        uint wMsgFilterMax
    );


    [DllImport("user32.dll")]
    private static extern bool TranslateMessage(
        ref MSG lpMsg
    );


    [DllImport("user32.dll")]
    private static extern IntPtr DispatchMessage(
        ref MSG lpMsg
    );


    // ========================================================
    // Main
    // ========================================================

    private static void Main()
    {
        Console.WriteLine(
            "OBS Input Bridge Windows ARM64"
        );


        Console.WriteLine(
            $"Target: {LinuxHost}:{LinuxPort}"
        );


        // ----------------------------------------------------
        // UDP
        // ----------------------------------------------------

        try
        {
            SetupUdp();
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"UDP setup failed: {ex.Message}"
            );

            return;
        }


        // ----------------------------------------------------
        // OBS watcher
        // ----------------------------------------------------

        Thread obsWatcher =
            new Thread(
                WatchObs
            )
            {
                IsBackground = true,
                Name = "OBS Foreground Watcher"
            };


        obsWatcher.Start();


        // ----------------------------------------------------
        // Keyboard hook
        // ----------------------------------------------------

        hookCallback =
            KeyboardHook;


        hookHandle =
            SetWindowsHookEx(
                WH_KEYBOARD_LL,
                hookCallback,
                GetModuleHandle(null),
                0
            );


        if (
            hookHandle ==
            IntPtr.Zero
        )
        {
            Console.WriteLine(
                "ERROR: Failed to install keyboard hook."
            );


            Console.WriteLine(
                $"Win32 error: " +
                $"{Marshal.GetLastWin32Error()}"
            );


            return;
        }


        Console.WriteLine(
            $"Hook installed: {hookHandle}"
        );


        // ----------------------------------------------------
        // Message loop
        // ----------------------------------------------------

        RunMessageLoop();


        // ----------------------------------------------------
        // Cleanup
        // ----------------------------------------------------

        ReleaseAllKeys();


        if (
            hookHandle !=
            IntPtr.Zero
        )
        {
            UnhookWindowsHookEx(
                hookHandle
            );


            hookHandle =
                IntPtr.Zero;
        }


        udp?.Dispose();
    }
}
