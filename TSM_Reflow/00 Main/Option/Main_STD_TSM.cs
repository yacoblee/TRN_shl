using STD_TSM;
using IljinElectronicsIcheon.View;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;
using System.Reflection;
using System.IO;

namespace TSM_Reflow
{
    public partial class Main
    {
        // 26.02.24 대현 추가
        private STD_TSM_Main _std_tsmMain;

        private void InitializeSTD_TSM()
        {
            //lkb samhyun 조건 추가
            if (!PREF2.Get.IsSTD_TSM && !PREF2.Get.isSamHyun)
            {
                DisposeSTD_TSM();
                return;
            }

            if (_std_tsmMain != null)
                return;

            // 1. 필수 파일 체크
            if (!CheckRequiredFiles())
            {
                Debugs.Get.MMI.Error("[STD_TSM] Precheck failed: required file missing.");
                return;
            }

            // 2. Keyence DLL 로드 가능 여부 체크
            if (!PrecheckKeyenceAssembly())
            {
                Debugs.Get.MMI.Error("[STD_TSM] Precheck failed: Keyence assembly blocked or load failed.");
                return;
            }


            try
            {
                Debugs.Get.MMI.Info("[STD_TSM] Creating STD_TSM_Main...");

                _std_tsmMain = new STD_TSM_Main(this, PREF.Get().SetPWBMonitor == 1);

                Debugs.Get.MMI.Info("[STD_TSM] Created. Begin()...");   

                _std_tsmMain.Begin();

                Debugs.Get.MMI.Info("[STD_TSM] Begin() done.");
            }
            catch (Exception ex)
            {
                // 핵심 정보
                var log =
                    "[STD_TSM] Initialize failed\r\n" +
                    $"Type           : {ex.GetType().FullName}\r\n" +
                    $"Message        : {ex.Message}\r\n" +
                    $"HResult        : 0x{ex.HResult:X}\r\n" +
                    $"InnerException : {ex.InnerException?.GetType().FullName} / {ex.InnerException?.Message}\r\n" +
                    $"StackTrace     : {ex.StackTrace}\r\n";

                Debugs.Get.MMI.Error(log);

                // 실패 시 깨끗하게 정리 (재시도 가능하게)
                try { DisposeSTD_TSM(); } catch { }

                try
                {
                    ShowMsgBox2(Langs.STD_TSM_DLL_ERROR, TsmLangs.OK);
                }
                catch { }
            }
        }

        /// <summary>
        /// STD_TSM 구동에 필요한 필수 DLL 존재 여부를 확인한다.
        /// 실제 로드 가능 여부는 PrecheckKeyenceAssembly()에서 별도 확인한다.
        /// </summary>
        private bool CheckRequiredFiles()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                Debugs.Get.MMI.Info($"[PRECHECK] BaseDirectory: {baseDir}");

                // 현재 KeyenceCommandEthernet 코드 기준 의존 DLL 목록
                string[] requiredFiles =
                {
                    "KeyenceCommandEthernet.dll",
                    "TsmReference.dll"
                };

                bool allExists = true;

                foreach (string file in requiredFiles)
                {
                    string fullPath = Path.Combine(baseDir, file);
                    bool exists = System.IO.File.Exists(fullPath);

                    Debugs.Get.MMI.Info($"[PRECHECK] File check: {fullPath} => Exists={exists}");

                    if (!exists)
                        allExists = false;
                }

                return allExists;
            }
            catch (Exception ex)
            {
                var log =
                    "[PRECHECK] CheckRequiredFiles failed\r\n" +
                    $"Type           : {ex.GetType().FullName}\r\n" +
                    $"Message        : {ex.Message}\r\n" +
                    $"HResult        : 0x{ex.HResult:X}\r\n" +
                    $"InnerException : {ex.InnerException?.GetType().FullName} / {ex.InnerException?.Message}\r\n" +
                    $"StackTrace     : {ex.StackTrace}\r\n";

                Debugs.Get.MMI.Error(log);
                return false;
            }
        }

        /// <summary>
        /// KeyenceCommandEthernet.dll을 사전 로드하여
        /// 파일 누락 / 정책 차단 / 로드 실패 여부를 미리 확인한다.
        /// </summary>
        private bool PrecheckKeyenceAssembly()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(baseDir, "KeyenceCommandEthernet.dll");

                Debugs.Get.MMI.Info($"[PRECHECK] Try load assembly: {dllPath}");

                var asm = Assembly.LoadFrom(dllPath);

                Debugs.Get.MMI.Info($"[PRECHECK] Assembly load success: {asm.FullName}");
                return true;
            }
            catch (Exception ex)
            {
                var log =
                    "[PRECHECK] Assembly load failed\r\n" +
                    $"Type           : {ex.GetType().FullName}\r\n" +
                    $"Message        : {ex.Message}\r\n" +
                    $"HResult        : 0x{ex.HResult:X}\r\n" +
                    $"InnerException : {ex.InnerException?.GetType().FullName} / {ex.InnerException?.Message}\r\n" +
                    $"StackTrace     : {ex.StackTrace}\r\n";

                Debugs.Get.MMI.Error(log);
                return false;
            }
        }


        private void DisposeSTD_TSM()
        {
            if (_std_tsmMain != null)
            {
                _std_tsmMain.End();
                _std_tsmMain.Dispose();
                _std_tsmMain = null;
            }
        }

    }
}
