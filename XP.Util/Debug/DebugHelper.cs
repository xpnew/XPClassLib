using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XP.Util.Debug
{
    /// <summary>
    /// DebugHelper 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/26 3:47:15	
    /// 
    /// </remarks>
    public static class DebugHelper
    {

        public  static bool IsDebugMode
        {
            get
            {

                return x.EnableDebug;
            }
        }

        public static void Say(string msg)
        {

            x.Say(msg);
            XP.Loger.Debug(msg);
        }
        public static void Error(string msg,Exception ex=null)
        {

            x.Say(msg);
            XP.Loger.Error(msg,ex);
        }

        public static void SayBitmap(Bitmap bmp, string fileName, string rootPath = null)
        {
            string Extension = Path.GetExtension(fileName);
            string FrontHalf  = Path.GetFileNameWithoutExtension(fileName);

            string GoodName = $"{FrontHalf}_{DateTime.Now.ToString("yyyyyMMddHHmmssffff")}{Extension}";

            string FullPath = Path.Combine(GetTempRootPath(rootPath), GoodName);
            bmp.Save(FullPath);
        }


        public static string DefaultTempRootPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\tmp\\";
        private static string _tempRootPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\tmp\\";
        public static void SetTempRootPath(string path)
        {
           _tempRootPath = path;
        }
        public static string GetTempRootPath(string root = null)
        {
            string Result = root ?? GetTempRootPath();
            if (String.IsNullOrEmpty(_tempRootPath))
            {
                Result = DefaultTempRootPath;
            }

            if (!Directory.Exists(Result))
            {
                Directory.CreateDirectory(Result);
            }

            return Result;
        }
    }
}
