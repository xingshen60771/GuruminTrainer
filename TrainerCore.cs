using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace GuruminTrainer
{
    /// <summary>
    /// 修改器核心方法
    /// </summary>
    public class TrainerCore
    {
        // ==========================================
        // Win32 API声明
        // ==========================================
        
        // OpenProcess 用于打开目标进程，获取一个可以操作该进程的句柄
        [DllImport("kernel32.dll")]
        private static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        // WriteProcessMemory 用于将字节数组写入目标进程的指定内存地址
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesWritten);

        // CloseHandle 用于关闭之前打开的进程句柄，释放资源
        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr hObject);

        // ReadProcessMemory 用于从目标进程的指定内存地址读取数据到字节数组中
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesRead);

        // 拥有对进程的所有操作权限
        private const int PROCESS_ALL_ACCESS = 0x1F0FFF;

        // ==========================================
        // 核心变量
        // ==========================================
        private IntPtr hProcess = IntPtr.Zero; // 进程的操作句柄
        private IntPtr baseAddress = IntPtr.Zero; // 核心 DLL (app.dll/app8.dll) 的基址

        // ==========================================
        // 字节码与偏移地址配置区
        // ==========================================

        // 一击必杀
        // ------------------------------------------
        private const int OFFSET_SUPERKILL = 0x9A505; // 相对基址的偏移量
        // 原字节
        private readonly byte[] BYTES_SUPERKILL_ORIGINAL = new byte[] {
            0x2B, 0xC3
        };
        // 修改后字节
        private readonly byte[] BYTES_SUPERKILL_PATCHED = new byte[] {
            0x31, 0xC0  // 之前写成29 C0，变成sub eax,eax了，已修正
        };
        // ------------------------------------------

        // 免疫所有伤害
        // ------------------------------------------
        private const int OFFSET_GOD = 0x613F3;
        // 原字节
        private readonly byte[] BYTES_GOD_ORIGINAL = new byte[] { 0x07 };
        // 修改后字节
        private readonly byte[] BYTES_GOD_PATCHED = new byte[] { 0x00 };
        // ------------------------------------------

        // 钻头免疫
        // ------------------------------------------
        private const int OFFSET_DRILLIMMUNITY = 0x61524; // 相对基址的偏移量
        // 原字节
        private readonly byte[] BYTES_DRILLIMMUNITY_ORIGINAL = new byte[] {
            0x2B,0xC8
        };
        // 修改后字节
        private readonly byte[] BYTES_DRILLIMMUNITY_PATCHED = new byte[] {
            0x90, 0x90
         };
        // ------------------------------------------

        // 敌方碎石我方得分
        // ------------------------------------------
        private const int OFFSET_ROCKCRUSH = 0x8192B; // 相对基址的偏移量
        // 原字节
        private readonly byte[] BYTES_ROCKCRUSH_ORIGINAL = new byte[] {
            0x75 ,0x21
        };
        // 修改后字节
        private readonly byte[] BYTES_ROCKCRUSH_PATCHED = new byte[] {
            0x90 , 0x90
         };
        // ------------------------------------------

        // 无限打地鼠
        // ------------------------------------------
        private const int OFFSET_MOLECOMBO = 0x55DA3; // 相对基址的偏移量
        // 原字节
        private readonly byte[] BYTES_MOLECOMBO_ORIGINAL = new byte[] {
            0x0F ,0x84 ,0xE9 ,0x00 ,0x00 ,0x00
        };
        // 修改后字节
        private readonly byte[] BYTES_MOLECOMBO_PATCHED = new byte[] {
            0x90 , 0x90 , 0x90 , 0x90 , 0x90, 0x90
         };
        // ------------------------------------------

        // 躲避激光数自动增加
        // ------------------------------------------
        private const int OFFSET_LASERDODG = 0x573E3; // 相对基址的偏移量
        // 原字节
        private readonly byte[] BYTES_LASERDODG_ORIGINAL = new byte[] {
            0x74 ,0x42
        };
        // 修改后字节
        private readonly byte[] BYTES_LASERDODG_PATCHED = new byte[] {
            0x90 , 0x90
         };
        // ------------------------------------------

        // 敌方进球白送分 
        // ------------------------------------------
        private const int OFFSET_FOOTBALL = 0x8764F;// 相对基址的偏移量
        private const int RVA_ENEMY_SCORE = 0x20DEF0;//敌方进球积分临时地址偏移

        // 原始字节
        byte BYTES_FOOTBALL_ORIGINAL =  0xA1;

        // 修改后字节
        private readonly byte[] BYTES_FOOTBALL_PATCHED = new byte[] {
            0xE9, 0x11, 0x01, 0x00, 0x00
         };
        // ------------------------------------------

        // 足球赛、打地鼠时间暂停
        // ------------------------------------------
        private const int OFFSET_TIMEPAUSE1 = 0x55D44; // 相对基址的偏移量
        private const int OFFSET_TIMEPAUSE2 = 0x836DB; // 相对基址的偏移量
        // 原字节
        private readonly byte[] BYTES_TIMEPAUSE_ORIGINAL1 = new byte[] {
            0x48
        };
        private readonly byte[] BYTES_TIMEPAUSE_ORIGINAL2 = new byte[] {
            0x49
        };
        // 修改后字节
        private readonly byte[] BYTES_TIMEPAUSE_PATCHED = new byte[] {
            0x90
         };
        // ------------------------------------------


        // ==========================================
        // 资源修改配置区
        // ==========================================
        private const int RVA_MONEY = 0xDAC7C0;    // 金钱
        private const int RVA_FRAGMENT = 0xC6832C; // 装备碎片

        // 道具基址 RVA
        private const int RVA_ITEM_BASE = 0x316CE0;

        // 消耗品相对道具基址的偏移量
        private const int OFFSET_COOKIE = 0x4;      // 曲奇
        private const int OFFSET_CHOCOLATE = 0x5;   // 巧克力
        private const int OFFSET_CAKE = 0x14;       // 蛋糕
        private const int OFFSET_POWER_OIL = 0x13;  // 强化油
        private const int OFFSET_DURA_OIL = 0x16;   // 耐久油
        private const int OFFSET_LUCKY_BAG = 0x23;  // 福袋


        // ==========================================
        // 修改器核心方法
        // ==========================================

        /// <summary>
        /// 初始化连接
        /// </summary>
        public void Initialize(Process gameProcess, IntPtr dllBaseAddress)
        {
            // 如果之前有连接，先释放掉
            if (hProcess != IntPtr.Zero)
            {
                CloseHandle(hProcess);
            }

            // 打开进程，获取最高写入权限
            hProcess = OpenProcess(PROCESS_ALL_ACCESS, false, gameProcess.Id);
            baseAddress = dllBaseAddress;
        }

        /// <summary>
        /// 一击必杀功能开关
        /// <param name="enable">(逻辑型 开启状态)</param>
        /// </summary>
        public void SuperKill(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 核心寻址算法：DLL基址 + 指定偏移
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + OFFSET_SUPERKILL);

            // 根据传入的布尔值，决定写入哪一套字节码
            byte[] bufferToWrite = enable ? BYTES_SUPERKILL_PATCHED : BYTES_SUPERKILL_ORIGINAL;
            IntPtr bytesWritten;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress, bufferToWrite, bufferToWrite.Length, out bytesWritten);
        }


        /// <summary>
        /// 无敌开关
        /// <param name="enable">(逻辑型 开启状态)</param>
        /// </summary>
        public void God(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 核心寻址算法：DLL基址 + 指定偏移
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + OFFSET_GOD);

            // 根据传入的布尔值，决定写入哪一套字节码
            byte[] bufferToWrite = enable ? BYTES_GOD_PATCHED : BYTES_GOD_ORIGINAL;
            IntPtr bytesWritten;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress, bufferToWrite, bufferToWrite.Length, out bytesWritten);
        }

        /// <summary>
        /// 钻头不降级开关
        /// </summary>
        /// <param name="enable">(逻辑型 开启状态)</param>
        public void DrillImmunity(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 核心寻址算法：DLL基址 + 指定偏移
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + OFFSET_DRILLIMMUNITY);

            // 根据传入的布尔值，决定写入哪一套字节码
            byte[] bufferToWrite = enable ? BYTES_DRILLIMMUNITY_PATCHED : BYTES_DRILLIMMUNITY_ORIGINAL;
            IntPtr bytesWritten;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress, bufferToWrite, bufferToWrite.Length, out bytesWritten);
        }

        /// <summary>
        /// 敌方碎石头我方得分
        /// <param name="enable">(逻辑型 开启状态)</param>
        /// </summary>
        public void RockCrush(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 核心寻址算法：DLL基址 + 指定偏移
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + OFFSET_ROCKCRUSH);

            // 根据传入的布尔值，决定写入哪一套字节码
            byte[] bufferToWrite = enable ? BYTES_ROCKCRUSH_PATCHED : BYTES_ROCKCRUSH_ORIGINAL;
            IntPtr bytesWritten;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress, bufferToWrite, bufferToWrite.Length, out bytesWritten);
        }

        /// <summary>
        /// 无限打地鼠开关
        /// </summary>
        /// <param name="enable">(逻辑型 开启状态)</param>
        public void MoleCombo(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 核心寻址算法：DLL基址 + 指定偏移
            // 因为我们强制了 x86 编译，所以转成 Int32 相加是非常安全且标准的做法
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + OFFSET_MOLECOMBO);

            // 根据传入的布尔值，决定写入哪一套字节码
            byte[] bufferToWrite = enable ? BYTES_MOLECOMBO_PATCHED : BYTES_MOLECOMBO_ORIGINAL;
            IntPtr bytesWritten;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress, bufferToWrite, bufferToWrite.Length, out bytesWritten);
        }

        /// <summary>
        /// 无限躲激光开关
        /// <param name="enable">(逻辑型 开启状态)</param>
        /// </summary>
        public void LaserDodg(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 核心寻址算法：DLL基址 + 指定偏移
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + OFFSET_LASERDODG);

            // 根据传入的布尔值，决定写入哪一套字节码
            byte[] bufferToWrite = enable ? BYTES_LASERDODG_PATCHED : BYTES_LASERDODG_ORIGINAL;
            IntPtr bytesWritten;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress, bufferToWrite, bufferToWrite.Length, out bytesWritten);
        }

        /// <summary>
        /// 敌方进球白送分开关 
        /// <param name="enable">(逻辑型 开启状态)<</param>
        /// </summary>
        public void Football(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 计算绝对地址
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + OFFSET_FOOTBALL);
            int baseAddr = baseAddress.ToInt32();
            byte[] bufferToWrite;

            // 根据传入的布尔值，取消勾选则取非执行还原版指令
            if (!enable)
            {
                // Step1:计算绝对地址并转为小端序字节数组
                int rtEnemyBackend = baseAddr + RVA_ENEMY_SCORE;
                byte[] addressBytes = BitConverter.GetBytes(rtEnemyBackend);

                // Step1:创建一个长度为的新字节集数组 
                bufferToWrite = new byte[5];

                // Step3:将 0xA1 放入第 1 个位置
                bufferToWrite[0] = BYTES_FOOTBALL_ORIGINAL;

                // Step4:将计算出的 4 字节小端序地址追加到后面
                Buffer.BlockCopy(addressBytes, 0, bufferToWrite, 1, 4);
            }
            else
            {
                // 执行敌方进球白送分补丁
                bufferToWrite = BYTES_FOOTBALL_PATCHED;
            }
            IntPtr bytesWritten;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress, bufferToWrite, bufferToWrite.Length, out bytesWritten);

        }

        /// <summary>
        /// 时间暂停开关
        /// </summary>
        /// <param name="enable">(逻辑型 开启状态)</param>
        public void TimePause(bool enable)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 核心寻址算法：DLL基址 + 指定偏移
            IntPtr targetAddress1 = (IntPtr)(baseAddress.ToInt32() + OFFSET_TIMEPAUSE1);
            IntPtr targetAddress2 = (IntPtr)(baseAddress.ToInt32() + OFFSET_TIMEPAUSE2);
            // 根据传入的布尔值，决定写入哪一套字节码
            byte[] bufferToWrite1 = enable ? BYTES_TIMEPAUSE_PATCHED : BYTES_TIMEPAUSE_ORIGINAL1;
            byte[] bufferToWrite2 = enable ? BYTES_TIMEPAUSE_PATCHED : BYTES_TIMEPAUSE_ORIGINAL2;
            IntPtr bytesWritten1;
            IntPtr bytesWritten2;

            // 将字节码强行写入游戏内存
            WriteProcessMemory(hProcess, targetAddress1, bufferToWrite1, bufferToWrite1.Length, out bytesWritten1);
            WriteProcessMemory(hProcess, targetAddress2, bufferToWrite2, bufferToWrite2.Length, out bytesWritten2);
        }

        /// <summary>
        /// 增加金钱方法
        /// <param name="amount">(整数型 欲增加的金额)</param>
        /// </summary>
        public void AddMoney(int amount)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 计算绝对地址
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + RVA_MONEY);

            // 读取当前金钱
            byte[] buffer = new byte[4];
            IntPtr bytesRead;
            ReadProcessMemory(hProcess, targetAddress, buffer, 4, out bytesRead);

            // 将读取到的4字节小端序转换成整数
            int currentMoney = BitConverter.ToInt32(buffer, 0);

            // 计算新金钱
            int newMoney = currentMoney + amount;
            if (newMoney < 0) newMoney = 0; // 防止变负数

            // 将新数值转换回4个字节，写回内存
            byte[] writeBuffer = BitConverter.GetBytes(newMoney);
            IntPtr bytesWritten;

            // 写回内存
            WriteProcessMemory(hProcess, targetAddress, writeBuffer, 4, out bytesWritten);
        }


        /// <summary>
        /// 增加装备碎片 (读-改-写 操作)
        /// <param name="amount">(整数型 欲增加的碎片数量)</param>
        /// </summary>
        public void AddFragment(int amount)
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 计算绝对地址
            IntPtr targetAddress = (IntPtr)(baseAddress.ToInt32() + RVA_FRAGMENT);

            // 读取当前碎片数
            byte[] buffer = new byte[4];
            IntPtr bytesRead;
            ReadProcessMemory(hProcess, targetAddress, buffer, 4, out bytesRead);

            // 计算新碎片数
            int currentFragment = BitConverter.ToInt32(buffer, 0);
            int newFragment = currentFragment + amount;
            if (newFragment < 0) newFragment = 0;

            // 将新数值转换回4个字节，写回内存
            byte[] writeBuffer = BitConverter.GetBytes(newFragment);
            IntPtr bytesWritten;
            
            // 写回内存
            WriteProcessMemory(hProcess, targetAddress, writeBuffer, 4, out bytesWritten);
        }

        /// <summary>
        /// 加满所有消耗类道具 (将数量锁定或修改为最大值 7F)
        /// </summary>
        public void MaximizeConsumables()
        {
            // 安全判定：如果没有连接成功，直接退出
            if (hProcess == IntPtr.Zero || baseAddress == IntPtr.Zero) return;

            // 计算绝对基址
            int itemBaseAddr = baseAddress.ToInt32() + RVA_ITEM_BASE;

            // 准备要写入的数据：单字节，十六进制 0x7F (十进制 127)
            byte[] maxQuantity = new byte[] { 0x7F };
            IntPtr bytesWritten;

            // 逐个写入目标地址 (道具基址 + 各自偏移量)
            // 参数 1 表示只写入 1 个字节，绝对不会溢出覆盖到旁边其他的道具！
            WriteProcessMemory(hProcess, (IntPtr)(itemBaseAddr + OFFSET_COOKIE), maxQuantity, 1, out bytesWritten);
            WriteProcessMemory(hProcess, (IntPtr)(itemBaseAddr + OFFSET_CHOCOLATE), maxQuantity, 1, out bytesWritten);
            WriteProcessMemory(hProcess, (IntPtr)(itemBaseAddr + OFFSET_POWER_OIL), maxQuantity, 1, out bytesWritten);
            WriteProcessMemory(hProcess, (IntPtr)(itemBaseAddr + OFFSET_CAKE), maxQuantity, 1, out bytesWritten);
            WriteProcessMemory(hProcess, (IntPtr)(itemBaseAddr + OFFSET_DURA_OIL), maxQuantity, 1, out bytesWritten);
            WriteProcessMemory(hProcess, (IntPtr)(itemBaseAddr + OFFSET_LUCKY_BAG), maxQuantity, 1, out bytesWritten);
        }
    }
}
