using System;
using System.Collections.Generic;
using System.Text;
using System.IO;



namespace TSM_Reflow.GEM
{
    class LogProcess
    {
        private static string m_szFolder = "\\SystemLog";
        private static string m_szFileName = "";
        private static string m_szFullFolder = "";

        //private static int m_nLogRetentionDate = 30;

        public static void log(string logMsg)
        {

            checkRetention();


            try
            {
                string currentdirectory = Directory.GetCurrentDirectory();
                string s_LogFilePath = currentdirectory + m_szFolder;

                m_szFullFolder = s_LogFilePath;

                if (!Directory.Exists(s_LogFilePath))
                {
                    Directory.CreateDirectory(s_LogFilePath);
                }

                /////현재의 시간으로 파일명 생성 ////////
                string sFile = getCurrentTimeFileName();
                m_szFileName = sFile;

                // This text is added only once to the file.
                bool bFileExist = true;
                bFileExist = blogFileExist( sFile );


                 using (StreamWriter sw = System.IO.File.AppendText(sFile))
                {
                    // Add some text to the file.
                    sw.Write(System.DateTime.Now.ToString("hh:mm:ss : "));
                    sw.WriteLine(logMsg);
                    sw.Close();
                }
            }

            finally
            {

            }

        } //End Print_Log Method

        // file이 존재하면 true, 존재하지 않으면 생성후 false
        public static bool blogFileExist(string sFile)
        {
          if (!System.IO.File.Exists(sFile))
            {
              using (StreamWriter sw = System.IO.File.CreateText(sFile))
                { }
                return false;
            }
            return true;
        }

        // 현재의 시간으로 생성한 파일이름 return
        public static string getCurrentTimeFileName()
        {
            string sTime = "";
            sTime = m_szFullFolder + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + ".log";

            return sTime;
        }

        // 현재의 File이름과 시간으로 생성한 파일이름이 다른 경우 false, 같은 경우 true
        public static bool CheckChangeday(string sFile)
        {
            string sFileName = "";
            sFileName = m_szFolder + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + ".log";

            if (sFile != sFileName)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        public static void GetFileList()
        {
            string currentdirectory = Directory.GetCurrentDirectory();
            string s_LogFilePath = currentdirectory + m_szFolder;

            m_szFullFolder = s_LogFilePath;

            string[] fileEntries = Directory.GetFiles(m_szFullFolder );

 
            foreach (string fileName in fileEntries)
            {
                //log(fileName);
            }

        }
        
        public static void checkRetention()
        {
               /// retention date를 지난 로그 파일을 삭제

        }

    }
}
