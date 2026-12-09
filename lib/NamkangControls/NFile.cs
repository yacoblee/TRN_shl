using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace NamkangControls {
  public class NFile {
    // 매개 변수:
    //   dir:
    //     file을 찾을 경로
    //   extension :
    //     확장자
    //   findAllDirectory
    //     하위폴더 포함 여부 true면 포함 false면 dir경로만
    public static string[] GetFiles(string dir, string extension, bool findAllDirectory) {
      return Directory.GetFiles(dir, "*" + extension, findAllDirectory ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
    }

    // 매개 변수:
    //   dir:
    //     file을 찾을 경로
    //   extension :
    //     확장자
    //   findAllDirectory
    //     하위폴더 포함 여부 true면 포함 false면 dir경로만
    //   list 
    //     추가될 List<string> 
    public static void AddNameWithoutExtensions(string dir, string extension, bool findAllDirectory, List<string> list) {
      string[] files = GetFiles(dir, extension, findAllDirectory);
      if (files != null && files.Length >= 0) {
        foreach (string name in files) {
          string filename = Path.GetFileNameWithoutExtension(name);
          list.Add(filename);
        }
      }
    }
  }
}
