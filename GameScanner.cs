using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace GuruminTrainer
{
    /// <summary>
    /// 游戏进程扫描器：负责检测游戏是否运行，找到对应的窗口标题，并获取底层 DLL 的基址。
    /// </summary>
    public class GameScanner
    {
        // 核心属性对外公开，供修改器后续使用
        public Process GameProcess { get; private set; }        // 当前游戏进程对象
        public IntPtr BaseAddress { get; private set; }         // app.dll/app8.dll的基址
        public bool IsGameReady { get; private set; }           // 标记是否成功找到目标DLL
        public string ActiveModuleName { get; private set; }    // 记录当前使用的是app.dll还是app8.dll
        public bool ProcessExists { get; private set; }         // 标记是否找到了符合窗口标题的进程

        // 设置一个逻辑型变量，标记窗口已找到
        private bool hasNotifiedWindowFound = false;


        /// <summary>
        /// 底层模块搜索
        /// </summary>
        public class ModuleScanner
        {
            // 下面是 Win32 API 的声明，用于遍历进程模块，获取 DLL 基址
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);

            // 强制指定 CharSet.Ansi，防止读取 DLL 名字时出现乱码
            [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
            private static extern bool Module32First(IntPtr hSnapshot, ref MODULEENTRY32 lpme);

            [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
            private static extern bool Module32Next(IntPtr hSnapshot, ref MODULEENTRY32 lpme);

            [DllImport("kernel32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            private static extern bool CloseHandle(IntPtr hObject);

            // 下面是 CreateToolhelp32Snapshot 的标志，指定我们要遍历模块
            private const uint TH32CS_SNAPMODULE = 0x00000008;
            private const uint TH32CS_SNAPMODULE32 = 0x00000010;
            private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

            // 结构体也必须强制 ANSI 对齐
            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
            private struct MODULEENTRY32    // 严格按照Win32 API的要求来防止读取到的DLL名字会乱码，导致后续搜索失败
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

            /// <summary>
            /// &lt;句柄&gt;取DLL基址
            /// <param name="processId">( 整数型 进程ID, </param>
            /// <param name="moduleName">文本型 模块名)</param>
            /// <returns><para>成功返回找到的句柄</para></returns>
            /// </summary>
            public static IntPtr GetModuleBaseAddress(int processId, string moduleName)
            {
                // 初始化变量
                IntPtr baseAddress = IntPtr.Zero;
                IntPtr hSnapshot = CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, (uint)processId);

                // 检查CreateToolhelp32Snapshot的返回值的检查，否则直接返回 IntPtr.Zero
                if (hSnapshot != INVALID_HANDLE_VALUE)
                {
                    // 初始化 MODULEENTRY32 结构体时，必须设置 dwSize 字段，防止Module32First/Next失败而永远找不到 DLL 基址
                    MODULEENTRY32 modEntry = new MODULEENTRY32();
                    modEntry.dwSize = (uint)Marshal.SizeOf(typeof(MODULEENTRY32));

                    // 使用 Module32First 和 Module32Next 遍历模块列表，查找目标 DLL 的基址
                    if (Module32First(hSnapshot, ref modEntry))
                    {
                        do
                        {
                            if (!string.IsNullOrEmpty(modEntry.szModule) &&
                                modEntry.szModule.IndexOf(moduleName, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                baseAddress = modEntry.modBaseAddr;
                                break;
                            }
                        }
                        // 继续遍历下一个模块，直到找到目标 DLL 或者遍历完所有模块
                        while (Module32Next(hSnapshot, ref modEntry));
                    }
                    // 无论成功与否，最后都要关闭快照句柄，防止资源泄漏
                    CloseHandle(hSnapshot);
                }
                return baseAddress;
            }
        }

        /// <summary>
        /// 进程扫描
        /// </summary>
        public GameScanner()
        {
            ResetState();
        }

        /// <summary>
        /// 执行一次扫描
        /// </summary>
        public void Scan()
        {
            try
            {
                Process currentProcess = null;

                // 1. 遍历系统所有进程，查找特定的窗口标题
                Process[] allProcesses = Process.GetProcesses();
                foreach (Process p in allProcesses)
                {
                    // 获取当前进程的窗口标题（如果进程没有窗口，这会是一个空字符串）
                    string title = p.MainWindowTitle;

                    if (title.Contains("咕噜小天使Ver.1.2a.D9") || title.Contains("咕噜小天使Ver.1.2a.D8"))
                    {
                        currentProcess = p;
                        break; // 找到了就终端循环
                    }
                }

                if (currentProcess == null)
                {
                    // 如果没找到符合标题的窗口，重置状态
                    ResetState();
                    return;
                }

                // 标记找到了进程
                ProcessExists = true;

                // 2. 成功遍历到窗口标题，弹出提醒！
                // 上锁，
                hasNotifiedWindowFound = true;

                // 3. 继续遍历底层的 app.dll 或 app8.dll
                IntPtr targetBase = ModuleScanner.GetModuleBaseAddress(currentProcess.Id, "app.dll");
                string activeName = "app.dll";

                if (targetBase == IntPtr.Zero)
                {
                    targetBase = ModuleScanner.GetModuleBaseAddress(currentProcess.Id, "app8.dll");
                    activeName = "app8.dll";
                }

                // 4. 判定 DLL 是否找到
                if (targetBase != IntPtr.Zero)
                {
                    GameProcess = currentProcess;
                    BaseAddress = targetBase;
                    ActiveModuleName = activeName;
                    IsGameReady = true;
                    return;
                }
            }
            catch (Exception)           // 容错处理，防止在扫描过程中出现任何异常导致程序崩溃
            {
                ResetState();
            }
        }

        /// <summary>
        ////重置所有状态
        /// </summary>
        private void ResetState()
        {
            GameProcess = null;
            BaseAddress = IntPtr.Zero;
            ActiveModuleName = string.Empty;
            IsGameReady = false;
            ProcessExists = false;

            // 当游戏彻底关闭时，重置弹窗锁，以便下次打开游戏还能弹窗提示
            hasNotifiedWindowFound = false;
        }
    }
}