using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;

namespace XP.Util.Paths
{


    /// <summary>
    /// 路径显示工具类
    /// </summary>
    public static class PathDisplayHelper
    {
        /// <summary>
        /// 生成用于显示的路径字符串（简单截断版）
        /// 目录部分：保留开头，中间用...省略
        /// 文件名部分：保留开头和结尾，中间用...省略
        /// </summary>
        /// <param name="fullPath">完整文件路径</param>
        /// <param name="maxLength">整体最大显示长度（字符数）</param>
        /// <param name="filenameMax">文件名部分最大显示长度（字符数）</param>
        /// <returns>处理后的显示字符串</returns>
        public static string GetDisplayPath(string fullPath, int maxLength = 40, int filenameMax = 20)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return string.Empty;

            // 路径本身不长，直接返回
            if (fullPath.Length <= maxLength)
                return fullPath;

            // 拆分路径
            string directory = Path.GetDirectoryName(fullPath);
            string fileName = Path.GetFileName(fullPath);
            string extension = Path.GetExtension(fullPath);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fullPath);

            // 处理文件名显示
            string displayFileName = TruncateFileName(fileNameWithoutExt, extension, filenameMax);

            // 计算目录部分可用长度
            int dirAvailable = maxLength - displayFileName.Length - 1; // -1 是最后的 \

            if (dirAvailable <= 3) // 至少留 "D:\" 的空间
            {
                return "...\\" + displayFileName;
            }

            // 目录部分截断：保留开头
            string displayDir;
            if (directory.Length > dirAvailable)
            {
                displayDir = directory.Substring(0, dirAvailable) + "...";
            }
            else
            {
                displayDir = directory;
            }

            return Path.Combine(displayDir, displayFileName);
        }

        /// <summary>
        /// 生成用于显示的路径字符串（保留盘符+末级目录版）
        /// 目录部分：保留盘符 + 第一级目录 + ... + 最后一级目录
        /// 文件名部分：保留开头和结尾，中间用...省略
        /// </summary>
        /// <param name="fullPath">完整文件路径</param>
        /// <param name="maxLength">整体最大显示长度（字符数）</param>
        /// <param name="filenameMax">文件名部分最大显示长度（字符数）</param>
        /// <returns>处理后的显示字符串</returns>
        public static string GetDisplayPathV2(string fullPath, int maxLength = 40, int filenameMax = 20)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return string.Empty;

            if (fullPath.Length <= maxLength)
                return fullPath;

            // 拆分路径
            string directory = Path.GetDirectoryName(fullPath);
            string fileName = Path.GetFileName(fullPath);
            string extension = Path.GetExtension(fullPath);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fullPath);

            // 处理文件名显示
            string displayFileName = TruncateFileName(fileNameWithoutExt, extension, filenameMax);

            // 提取盘符和目录层级
            string root = Path.GetPathRoot(directory);  // "D:\"
            string remainingDir = directory.Substring(root.Length);
            string[] dirParts = remainingDir.Split(new[] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);

            // 计算目录部分可用长度
            int dirAvailable = maxLength - displayFileName.Length - 1;

            if (dirAvailable <= root.Length + 3)
            {
                return root + "...\\" + displayFileName;
            }

            // 构建目录显示
            string displayDir;
            if (dirParts.Length <= 2)
            {
                // 目录层级少，直接显示全部
                displayDir = root + string.Join("\\", dirParts);
            }
            else
            {
                // 保留第一级和最后一级
                string firstDir = dirParts[0];
                string lastDir = dirParts[dirParts.Length - 1];

                int dirContentAvailable = dirAvailable - root.Length - firstDir.Length - lastDir.Length - 4; // -4 是 "\\...\\"

                if (dirContentAvailable <= 0)
                {
                    displayDir = root + firstDir + "\\...\\" + lastDir;
                }
                else
                {
                    // 尝试保留更多中间目录
                    int keptLen = 0;
                    int keptCount = 1;
                    for (int i = 1; i < dirParts.Length - 1; i++)
                    {
                        int addLen = dirParts[i].Length + 1;
                        if (keptLen + addLen > dirContentAvailable)
                            break;
                        keptLen += addLen;
                        keptCount++;
                    }

                    if (keptCount >= dirParts.Length - 1)
                    {
                        displayDir = root + string.Join("\\", dirParts);
                    }
                    else
                    {
                        string keptDirs = string.Join("\\", dirParts, 0, keptCount);
                        displayDir = root + keptDirs + "\\...\\" + lastDir;
                    }
                }
            }

            return Path.Combine(displayDir, displayFileName);
        }

        /// <summary>
        /// 截断文件名，保留开头和结尾
        /// </summary>
        private static string TruncateFileName(string fileNameWithoutExt, string extension, int filenameMax)
        {
            string fullFileName = fileNameWithoutExt + extension;

            // 文件名不长，直接返回
            if (fullFileName.Length <= filenameMax)
                return fullFileName;

            // 文件名需要截断
            // 保留扩展名，计算文件名主体可用长度
            int nameAvailable = filenameMax - extension.Length - 3; // -3 是 "..."

            if (nameAvailable <= 0)
            {
                // 空间太小，只保留扩展名
                return "..." + extension;
            }

            // 文件名主体：保留开头和结尾
            int headLen = nameAvailable / 2;
            int tailLen = nameAvailable - headLen;

            string head = fileNameWithoutExt.Substring(0, headLen);
            string tail = fileNameWithoutExt.Substring(fileNameWithoutExt.Length - tailLen);

            return head + "..." + tail + extension;
        }
    }
}
