using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using NamkangControls;
using RTPM.Controls;
using System.Runtime.InteropServices;
using System.Text;
using System.IO;
using System.Net;
using System.Xml;

namespace RTPM
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static int SINGLE_PROGRAMS = 0x00;
        /// <summary>
        /// 해당 Form이 Front인지 구분하기 위한 인자.
        /// </summary>
        public static int DUAL_FRONT_PROGRAMS = 0x01;
        /// <summary>
        /// 해당 Form이 Rear인지 구분하기 위한 인자.
        /// </summary>
        public static int DUAL_REAR_PROGRAMS = 0x02;

        /// <summary>
        /// RTPM 버전정보를 포함한 타이틀
        /// </summary>
        public static string TITLE = "RTPM " + Application.ProductVersion + " - TSM Co.,Ltd. - ";

        /// <summary>
        /// VIEWER 모드를 구분하기 위한 구분자.
        /// </summary>
        public const string RTPM_VIEWER_NAME = "VIEWER";

        // Win32 API의 INI 읽기 함수.
        // 레거시에서 흔히 쓰는 INI 기반 설정 로딩 용도.
        [DllImport("kernel32.dll")]
        private static extern int GetPrivateProfileString(    // GetIniValue 를 위해
            String section,
            String key,
            String def,
            StringBuilder retVal,
            int size,
            String filePath);

        // Win32 API의 INI 쓰기 함수.
        // 역시 전역 설정 저장을 위해 쓰는 레거시 패턴.
        [DllImport("kernel32.dll")]
        private static extern long WritePrivateProfileString(  // SetIniValue를 위해
            String section,
            String key,
            String val,
            String filePath);

        [STAThread]
        static void Main(string[] args)
        {
            // 현재 실행 중인 프로세스 이름(= exe 파일명에서 확장자 제외)을 가져옴.
            // 즉, "RTPM_VIEWER.exe"로 실행하면 proc == "RTPM_VIEWER" (대개 이렇게 됨)
            string proc = Process.GetCurrentProcess().ProcessName;
            // 프로세스 이름에 "VIEWER"라는 문자열이 포함되면 "뷰어 모드"로 판단.
            if (proc.ToUpper().Contains(RTPM_VIEWER_NAME))
            {

                // WinForms의 비주얼 스타일 적용(표준 부팅 코드)
                Application.EnableVisualStyles();
                // WinForms 렌더링 호환 설정(표준 부팅 코드)
                Application.SetCompatibleTextRenderingDefault(false);
                //Application.Run( new ViewProfile.ProfileViewer( null, null, "" ) );
            }
            else
            {
                try
                {
#if DEBUG
                    //라이센스 키 우회용
                    if (true)
                    {
                        Process[] processes = Process.GetProcessesByName(proc);
                        // 싱글 인스턴스(중복 실행) 방지 로직
                        if (processes.Length > 1)
                        {
                            NMessageBox.Show("RTPM Program is already running.", "Error", NMessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        // MMI 프로세스가 실행중인지 확인
                        bool showMMI = Process.GetProcessesByName(NSocketUtils.TSM_REFLOW_NAME).Length > 0;
                        // WinForms의 비주얼 스타일 적용(표준 부팅 코드)
                        Application.EnableVisualStyles();
                        // WinForms 렌더링 호환 설정(표준 부팅 코드)
                        Application.SetCompatibleTextRenderingDefault(false);

                        // INI 설정 파일 경로 구성
                        string path = Path.GetDirectoryName(Application.ExecutablePath) + "\\Settings\\RTPM.ini";
                        var dir = Path.GetDirectoryName(path);
                        // Settings 디렉토리가 없으면 생성
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }

                        // INI에서 듀얼 모드 설정을 읽음
                        int dual = GetIntValue("DUAL_RTPM", "DUAL", path);
                        // 듀얼 모드면 DualMain 폼 실행
                        if (dual != SINGLE_PROGRAMS)
                        {
                            Application.Run(new DualMain(new string[] { showMMI ? "1" : "0" }));
                        }
                        // 단일 모드면 MainForm 실행
                        else
                        {
                            Application.Run(new MainForm(new string[] { showMMI ? "1" : "0" }, null, SINGLE_PROGRAMS));
                        }
                    }
                    else
                    {
                        MessageBox.Show("The RTPM lock key don't exist. Please, Insert RTPM Lock Key.");
                    }
#else
                    //라이센스 키 확인
                    if (Lock_Init_usb(0x8) == Constants.MEGA_ID)
                    {
                        Process[] processes = Process.GetProcessesByName( proc );
                        // 싱글 인스턴스(중복 실행) 방지 로직
                        if( processes.Length > 1 )
                        {
                            NMessageBox.Show( "RTPM Program is already running.", "Error", NMessageBoxButtons.OK, MessageBoxIcon.Error );
                            return;
                        }
                        // MMI 프로세스가 실행중인지 확인
                        bool showMMI = Process.GetProcessesByName( NSocketUtils.TSM_REFLOW_NAME ).Length > 0;
                        // WinForms의 비주얼 스타일 적용(표준 부팅 코드)
                        Application.EnableVisualStyles();
                        // WinForms 렌더링 호환 설정(표준 부팅 코드)
                        Application.SetCompatibleTextRenderingDefault( false );

                        // INI 설정 파일 경로 구성
                        string path = Path.GetDirectoryName( Application.ExecutablePath ) + "\\Settings\\RTPM.ini";
                        var dir = Path.GetDirectoryName(path);
                        // Settings 디렉토리가 없으면 생성
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }

                        // INI에서 듀얼 모드 설정을 읽음
                        int dual = GetIntValue( "DUAL_RTPM", "DUAL", path );
                        // 듀얼 모드면 DualMain 폼 실행
                        if( dual != SINGLE_PROGRAMS )
                        {
                            Application.Run( new DualMain( new string[] { showMMI ? "1" : "0" } ) );
                        }
                        // 단일 모드면 MainForm 실행
                        else
                        {
                            Application.Run( new MainForm( new string[] { showMMI ? "1" : "0" }, null, SINGLE_PROGRAMS ) );
                        }
                    }
                    else
                    {
                        MessageBox.Show("The RTPM lock key don't exist. Please, Insert RTPM Lock Key.");
                    }
#endif


                }
                catch (Exception ex)
                {
                    var dirPath = $@"C:\TSM\TsmLog\{DateTime.Now:yyyy-MM-dd}\";
                    if (!System.IO.Directory.Exists(dirPath))
                        System.IO.Directory.CreateDirectory(dirPath);
                    var message = $"{ex.Message}\r\n{ex.Source}\r\n{ex.StackTrace}\r\n";
                    System.IO.File.AppendAllText(dirPath + $"Error.log", message);

                    var msg = new System.Text.StringBuilder();
                    msg.AppendLine(ex.Message);
                    msg.AppendLine(ex.StackTrace);
                    msg.AppendLine($"\"{dirPath}\" 폴더를 CS 엔지니어에게 전달하여 점검 진행 바랍니다.");
                    msg.AppendLine($"확인 버튼을 누르면 프로그램이 종료 됩니다. 재시작 바랍니다.");
                    MessageBox.Show(msg.ToString(), "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Process.Start(dirPath);

                    System.Diagnostics.Process.GetCurrentProcess().Kill();
                }
            }
        }

        /// <summary>
        /// INI 파일에서 문자열 값을 읽어오는 헬퍼.
        /// Win32 API(GetPrivateProfileString)를 사용해 [Section]의 Key 값을 읽는다.
        /// </summary>
        /// <param name="Section">설정 섹션</param>
        /// <param name="Key">해당 섹션의 키값</param>
        /// <param name="iniPath">설정 파일 (.ini) 경로</param>
        /// <returns></returns>
        private static String GetValue(String Section, String Key, String iniPath)
        {
            // 읽어온 값을 담을 버퍼.
            StringBuilder temp = new StringBuilder(255);
            // 반환값 i:
            // - 실제로 읽힌 문자 수
            // - 0이면 "키가 없거나", "값이 비었거나", "읽기 실패"일 수 있음.
            int i = GetPrivateProfileString(Section, Key, "", temp, 255, iniPath);
            //버퍼에 담긴 설정 값을 반환
            return temp.ToString();
        }

        /// <summary>
        /// INI 파일에서 값을 읽어 int로 변환해서 반환하는 오버로드
        /// </summary>
        /// <param name="Section">설정 섹션</param>
        /// <param name="Key">해당 섹션의 키값</param>
        /// <param name="iniPath">설정 파일 (.ini) 경로</param>
        /// <returns></returns>
        private static int GetIntValue(String Section, String Key, String iniPath)
        {
            string value = GetValue(Section, Key, iniPath);
            return GetIntValue(value);
        }

        /// <summary>
        /// 문자열을 int로 변환하는 공통 헬퍼.
        /// - Convert.ToInt32를 시도하고,
        /// - 실패(빈 문자열/공백/숫자 아님 등)하면 0을 반환한다.
        /// </summary>
        /// <param name="value">변환하려는 값</param>
        /// <returns></returns>
        private static int GetIntValue(string value)
        {
            try
            {
                return Convert.ToInt32(value);
            }
            catch
            {
                return 0;
            }
        }

        //=== Mega Lock ===
        [DllImport("mega.8590.dll")]
        private static extern int lockinitusb(int op1);

        private class Constants
        {
            public const int MEGA_ID = 0x8590;
        }

        private static int Lock_Init_usb(int op1)
        {
            int en_val = 9;
            int ad_val = 20;
            int Result;

            op1 = (op1 + ad_val) * en_val;
            try
            {
                Result = lockinitusb(op1);
                return (Result / en_val - ad_val);
            }
            catch
            {
                return 0;
            }
        }
    }
}

