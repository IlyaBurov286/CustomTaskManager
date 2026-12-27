using System.Runtime.InteropServices;
using System.Text;
using TMCore;

public class WinApiProcProvider : IntrfProcProvider
{
    public WinApiProcProvider()
    {
        EnableDebugPrivilege(); // Vizov admin prav
    }
    public IReadOnlyList<ProcessInfo> GetAllProcesses()
    {
        var result = new List<ProcessInfo>();
        IntPtr snapshot = CreateToolhelp32Snapshot(0x00000002, 0);
        var Contain = new PROCESSENTRY32W(); // объявления не оказалось TODO размер dwSize, unicode
        Contain.dwSize = (uint)Marshal.SizeOf(Contain); // uint = DWORD
        if (snapshot == IntPtr.Zero || snapshot == new IntPtr(-1))
            return result;

        try {
        if (Process32FirstW(snapshot, ref Contain))
        {
            do
            {

                var dlls = GetProcessModules((int)Contain.th32ProcessID);

                (string? FullPath, DateTime? BootTime) = GetProcessDetails(Contain.th32ProcessID);

                string returnname = Contain.szExeFile;
                if (Contain.szExeFile == "svchost.exe" && dlls.Count > 0)
                {
                    returnname = ($"{Path.GetFileName(dlls[^1])} Загружено DLL: {dlls.Count} шт.");
                }
                result.Add(new ProcessInfo((int)Contain.th32ProcessID, (int)Contain.th32ParentProcessID, Contain.szExeFile, FullPath, BootTime, returnname));
            }
            while (Process32NextW(snapshot, ref Contain));

            }
        }
        finally
        {
            CloseHandle(snapshot); // мемори лик
        }
        return result;
    }
    public bool KillProcess(int pid)
    {
        IntPtr hProcess = OpenProcess(0x0001, false, (uint)pid);
        if (hProcess == IntPtr.Zero)
            return false;

        try
        {
            return TerminateProcess(hProcess, 1);
        }
        finally
        {
            CloseHandle(hProcess);
        }
    }


    // Функции
    static (string? Path, DateTime? StartTime) GetProcessDetails(uint pid)
    {
        if (pid <= 4) return (null, null);

        IntPtr hProcess = OpenProcess(0x1000, false, pid);
        if (hProcess == IntPtr.Zero) return (null, null);

        try
        {
            var buffer = new StringBuilder(1024);
            uint size = (uint)buffer.Capacity;
            string? path = QueryFullProcessImageNameW(hProcess, 0, buffer, ref size) ? buffer.ToString() : null;

            DateTime? startTime = GetProcessTimes(hProcess, out long creationTime, out _, out _, out _)
                ? DateTime.FromFileTime(creationTime)
                : null;

            return (path, startTime);
        }
        finally
        {
            CloseHandle(hProcess);
        }
    }

    /*

    */
    // Права
    static void EnableDebugPrivilege()
    {
        if (!OpenProcessToken(GetCurrentProcess(), 0x0028, out IntPtr hToken)) // с правом менять привилегии (0x0028)
            return;
        try
        {
            if (LookupPrivilegeValueW(null, "SeDebugPrivilege", out LUID luid))//  LUID SeDebugPrivilege
            {
                // авториз
                var tp = new TOKEN_PRIVILEGES // 
                {
                    PrivilegeCount = 1,
                    Luid = luid,
                    Attributes = 0x00000002 // SE_PRIVILEGE_ENABLED
                };
                // применение
                AdjustTokenPrivileges(hToken, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
            }
        }
        finally
        {
            CloseHandle(hToken); // мемлик
        }
    }
    // DLL fix
    public List<string> GetProcessModules(int pid)
    {
        var modules = new List<string>();
        if (pid <= 4) return modules;

        // TH32CS_SNAPMODULE (0x00000008) | TH32CS_SNAPMODULE32 (0x00000010)
        const uint flags = 0x00000008 | 0x00000010;
        IntPtr snapshot = CreateToolhelp32Snapshot(flags, (uint)pid);

        if (snapshot == IntPtr.Zero || snapshot == new IntPtr(-1))
            return modules;

        try
        {
            var Anketa = new MODULEENTRY32W();
            Anketa.dwSize = (uint)Marshal.SizeOf(Anketa);

            if (Module32FirstW(snapshot, ref Anketa))
            {
                do
                {
                    string ModPuth = Anketa.szExePath;
                    if (ModPuth.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                    {
                        modules.Add(ModPuth);
                    }
                }
                while (Module32NextW(snapshot, ref Anketa));
            }
        }
        finally
        {
            CloseHandle(snapshot);
        }

        return modules;
    }
    // ОПИСАНИЕ
    // DLL импорты
    [DllImport("kernel32.dll")]
    static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);

    [DllImport("kernel32.dll")]
    static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] // из-зада кириллицы Unicode
    static extern bool Process32FirstW(IntPtr hSnapshot, ref PROCESSENTRY32W lppe);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern bool Process32NextW(IntPtr hSnapshot, ref PROCESSENTRY32W lppe);
    [DllImport("kernel32.dll")]
    static extern bool CloseHandle(IntPtr hObject);
    [DllImport("kernel32.dll")]
    static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern bool QueryFullProcessImageNameW(IntPtr hProcess, uint dwFlags, StringBuilder lpExeName, ref uint lpdwSize);
    // IntPtr
    [DllImport("advapi32.dll")]
    static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
    static extern bool LookupPrivilegeValueW(string? lpSystemName, string lpName, out LUID lpLuid);
    [DllImport("advapi32.dll")]
    static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, uint BufferLength, IntPtr PreviousState, IntPtr ReturnLength);
    // DLL fix
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool Module32FirstW(IntPtr hSnapshot, ref MODULEENTRY32W lpme);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool Module32NextW(IntPtr hSnapshot, ref MODULEENTRY32W lpme);
    // Время
    [DllImport("kernel32.dll")]
    static extern bool GetProcessTimes(
        IntPtr hProcess,
        out long lpCreationTime,
        out long lpExitTime,
        out long lpKernelTime,
        out long lpUserTime);
    //
    [DllImport("kernel32.dll")]
    static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

    // PROCESSENTRY32W патч
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct PROCESSENTRY32W
    {
        public uint dwSize;
        public uint cntUsage;
        public uint th32ProcessID;
        public UIntPtr th32DefaultHeapID;
        public uint th32ModuleID;
        public uint cntThreads;
        public uint th32ParentProcessID;
        public int pcPriClassBase;
        public uint dwFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szExeFile;
    }
    // Токены
    [StructLayout(LayoutKind.Sequential)]
    struct LUID
    {
        public uint LowPart;
        public int HighPart;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct TOKEN_PRIVILEGES
    {
        public uint PrivilegeCount;
        public LUID Luid;
        public uint Attributes;
    }
    // DLL fix
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct MODULEENTRY32W
    {
        public uint dwSize;
        public uint th32ModuleID;
        public uint th32ProcessID;
        public uint GlblcntUsage;
        public uint ProccntUsage;
        public IntPtr modBaseAddr;
        public uint modBaseSize;
        public IntPtr hModule;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string szModule;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szExePath;
    }
}
