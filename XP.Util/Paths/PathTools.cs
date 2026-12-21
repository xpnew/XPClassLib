using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XP.Util.Paths
{
    public class PathTools
    {
        public static string GetRootPath()
        {
            string AppPath = "";
            AppPath = AppDomain.CurrentDomain.BaseDirectory;
            if (!AppPath.EndsWith("\\"))
            {
                AppPath += "\\";
            }
            return AppPath;
        }

        public static string GetRoot()
        {
            string AppPath = AppDomain.CurrentDomain.BaseDirectory;
            if (!AppPath.EndsWith("\\"))
            {
                AppPath += "\\";
            }

            return AppPath;
        }

        public static string GetFull(string path)
        {
            string Root = GetRoot();
            string NewPath = path;
            if (1 == NewPath.IndexOf(":\\"))
            {
                return NewPath;
            }


            if (CheckWebPathType(path))
            {
                if (NewPath.StartsWith("~/"))
                {
                    NewPath = NewPath.Substring(2);
                }
                if (NewPath.StartsWith("/"))
                {
                    NewPath = NewPath.Substring(1);
                }
                NewPath = NewPath.ReplaceAll("/", "\\");
            }
            else
            {
                if (NewPath.StartsWith("\\"))
                {
                    NewPath = NewPath.Substring(1);
                }
            }

            return Root + NewPath;


        }


        public static bool CheckWebPathType(string path)
        {
            int idx1 = path.IndexOf('/');
            int idx2 = path.IndexOf('\\');

            if (0 > idx2)
                return true;
            if (0 > idx2)
                return false;


            if (idx1 < idx2)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        #region 路径显示
        /// <summary>
        /// 生成用于显示的路径字符串，中间部分用省略号替代
        /// </summary>
        /// <param name="fullPath">完整文件路径</param>
        /// <param name="maxLength">最大显示长度（字符数）</param>
        /// 
        /// <remarks>
        /// 示例：
        /// 输入：C:\Program Files\Microsoft Visual Studio\2017\Community\Common7\IDE\devenv.exe
        /// 输出：C:\Program Files\...\devenv.exe
        /// // 真实路径（存在隐藏字段或不可见文本框里）
        /// string realPath = @"D:\Music\Classical\Beethoven\Symphony_No_9_In_D_Minor_Op_125_Final_Scherzo\01_Allegro_ma_non_Troppo_Un_Poco_Maestoso.wav";

        /// 结果：D:\Music\Classical\Beethoven\...\01_Allegro_ma_non_Troppo_Un_Poco_Maestoso.wav
        /// </remarks>
        /// <returns>处理后的显示字符串</returns>
        public static string GetDisplayPath(string fullPath, int maxLength = 40)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return string.Empty;

            // 路径本身不长，直接返回
            if (fullPath.Length <= maxLength)
                return fullPath;

            // 保留的文件名长度（至少保留文件名 + 扩展名）
            string fileName = System.IO.Path.GetFileName(fullPath);
            string directory = System.IO.Path.GetDirectoryName(fullPath);

            // 如果文件名本身就超长，直接截断文件名
            if (fileName.Length >= maxLength - 5)
            {
                return "..." + fileName.Substring(fileName.Length - (maxLength - 5));
            }

            // 计算目录部分可用长度
            int dirAvailable = maxLength - fileName.Length - 4; // 4 = "..." + 分隔符

            if (dirAvailable <= 0)
            {
                return "..." + fileName;
            }

            // 目录部分也做截断
            string displayDir = directory.Length > dirAvailable
                ? directory.Substring(0, dirAvailable) + "..."
                : directory;

            return System.IO.Path.Combine(displayDir, fileName);
        }


        /// <summary>
        /// 生成用于显示的路径字符串，保留盘符和最后一级目录
        /// </summary>
        public static string GetDisplayPathV2(string fullPath, int maxLength = 40)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return string.Empty;

            if (fullPath.Length <= maxLength)
                return fullPath;

            string fileName = System.IO.Path.GetFileName(fullPath);
            string directory = System.IO.Path.GetDirectoryName(fullPath);

            // 提取盘符（如 "D:\"）
            string root = System.IO.Path.GetPathRoot(directory); // "D:\"
            string remainingDir = directory.Substring(root.Length); // "Music\Classical\Beethoven"

            // 提取最后一级目录
            string lastDir = System.IO.Path.GetFileName(remainingDir); // "Beethoven"

            // 如果只有一级目录，直接省略中间
            if (string.IsNullOrEmpty(lastDir))
            {
                return root + "...\\" + fileName;
            }

            // 计算中间可省略的部分
            string prefix = root; // "D:\"
            string suffix = lastDir + "\\" + fileName; // "Beethoven\01_Allegro.wav"

            int available = maxLength - prefix.Length - suffix.Length - 4; // 4 = "...\\"

            if (available <= 0)
            {
                return prefix + "...\\" + fileName;
            }

            // 中间部分截断
            string middle = remainingDir.Substring(0, remainingDir.Length - lastDir.Length - 1); // "Music\Classical"
            if (middle.Length > available)
            {
                middle = middle.Substring(0, available) + "...";
            }

            return System.IO.Path.Combine(prefix, middle, suffix);
        }

        #endregion 路径显示


    }
}
