using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

using TsmReference;

using IOFile = System.IO.File;

namespace TSM_Reflow._07_Data
{
    /// <summary>
    /// 알람별 가이드 이미지 파일을 관리한다.
    ///
    /// 이미지는 PREF2에 저장하지 않고 실행파일 하위 폴더에 저장한다.
    /// 알람 ID별로 최대 3장의 이미지를 사용할 수 있다.
    /// </summary>
    public static class AlarmGuideImageManager
    {
        /// <summary>
        /// 알람당 등록 가능한 최대 이미지 수
        /// </summary>
        public const int MaxImageCount = 3;

        /// <summary>
        /// 등록 가능한 이미지 한 장의 최대 크기
        /// </summary>
        public const long MaxImageFileSize = 5 * 1024 * 1024;

        /// <summary>
        /// 알람 가이드 이미지 저장 폴더
        /// </summary>
        private static readonly string ImageDirectory = Path.Combine(Application.StartupPath, "Settings", "AlarmGuideImages");

        /// <summary>
        /// 알람 ID와 이미지 순번에 해당하는 파일 경로를 반환한다.
        /// </summary>
        /// <param name="alarmId">실제 Alarm.ID</param>
        /// <param name="index">1부터 시작하는 이미지 순번</param>
        public static string GetImagePath(int alarmId, int index)
        {
            return Path.Combine(ImageDirectory, string.Format("Alarm_{0:D3}_{1:D2}.png", alarmId, index));
        }

        /// <summary>
        /// 알람 ID에 등록된 이미지 경로 목록을 반환한다.
        /// </summary>
        public static List<string> GetImagePaths(int alarmId)
        {
            List<string> paths = new List<string>();

            for (int i = 1; i <= MaxImageCount; i++)
            {
                string path = GetImagePath(alarmId, i);

                if (IOFile.Exists(path)) paths.Add(path);
            }

            return paths;
        }

        /// <summary>
        /// 알람 ID에 등록된 이미지 수를 반환한다.
        /// </summary>
        public static int GetImageCount(int alarmId)
        {
            return GetImagePaths(alarmId).Count;
        }

        /// <summary>
        /// PictureBox에 표시할 이미지 복사본을 생성한다.
        ///
        /// Image.FromFile을 그대로 반환하면 원본 파일이 잠길 수 있으므로
        /// Bitmap 복사본을 생성하여 반환한다.
        /// </summary>
        public static Image LoadImage(string path)
        {
            if (string.IsNullOrEmpty(path) || !IOFile.Exists(path)) return null;

            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image source = Image.FromStream(stream)) return new Bitmap(source);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// 사용자가 선택한 파일이 등록 가능한 이미지인지 검사한다.
        /// 
        /// 검사 실패 시 현재 설정 언어에 해당하는 오류 메시지를 반환한다.
        /// </summary>
        public static bool ValidateImage(string path, out string errorMessage)
        {
            errorMessage = "";

            if (string.IsNullOrEmpty(path) || !IOFile.Exists(path))
            {
                errorMessage = Langs.ALARM_GUIDE_IMAGE_FILE_NOT_FOUND;
                return false;
            }

            FileInfo fileInfo = new FileInfo(path);

            if (fileInfo.Length > MaxImageFileSize)
            {
                errorMessage = Langs.ALARM_GUIDE_IMAGE_SIZE_LIMIT;
                return false;
            }

            string extension = Path.GetExtension(path).ToLower();

            if (extension != ".png" &&
                extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".bmp")
            {
                errorMessage = Langs.ALARM_GUIDE_IMAGE_INVALID_FORMAT;
                return false;
            }

            try
            {
                using (Image image = Image.FromFile(path))
                {
                    if (image.Width <= 0 || image.Height <= 0)
                    {
                        errorMessage = Langs.ALARM_GUIDE_IMAGE_LOAD_FAILED;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                errorMessage = Langs.ALARM_GUIDE_IMAGE_LOAD_FAILED;
                return false;
            }

            return true;
        }

        /// <summary>
        /// 알람 ID의 전체 이미지 목록을 저장한다.
        ///
        /// 기존 이미지와 사용자가 새로 선택한 이미지를 먼저 메모리로 읽은 후
        /// 기존 파일을 삭제하고 1번부터 순서대로 다시 저장한다.
        /// </summary>
        public static bool SaveImages(int alarmId, List<string> sourcePaths)
        {
            List<Bitmap> images = new List<Bitmap>();

            try
            {
                if (sourcePaths != null)
                {
                    for (int i = 0; i < sourcePaths.Count && i < MaxImageCount; i++)
                    {
                        Image image = LoadImage(sourcePaths[i]);

                        if (image == null)
                        {
                            for (int j = 0; j < images.Count; j++) images[j]?.Dispose();

                            images.Clear();

                            return false;
                        }

                        images.Add(new Bitmap(image));
                        image.Dispose();
                    }
                }

                if (!Directory.Exists(ImageDirectory)) Directory.CreateDirectory(ImageDirectory);

                DeleteImages(alarmId);

                for (int i = 0; i < images.Count; i++) images[i].Save(GetImagePath(alarmId, i + 1), ImageFormat.Png);

                return true;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return false;
            }
            finally
            {
                for (int i = 0; i < images.Count; i++) images[i]?.Dispose();
            }
        }

        /// <summary>
        /// 알람 ID에 등록된 모든 이미지를 삭제한다.
        /// </summary>
        public static void DeleteImages(int alarmId)
        {
            for (int i = 1; i <= MaxImageCount; i++)
            {
                string path = GetImagePath(alarmId, i);

                if (IOFile.Exists(path)) IOFile.Delete(path);
            }
        }
    }
}
