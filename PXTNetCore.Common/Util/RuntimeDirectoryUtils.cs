using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace PXTNetCore.Common
{
   public class RuntimeDirectoryUtils
    {
        /// <summary>
        /// 根据当前运行环境获取转换后的路径
        /// </summary>
        /// <param name="path"> 待转换路径</param>
        /// <returns></returns>
        public static string GetRuntimeDirectory(string path)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return Path.Combine(path).Replace("\\", "/");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return Path.Combine(path).Replace("/", "\\");
            return path;
        }
        static string GetLinuxDirectory(string path)
        {
            string pathTemp = Path.Combine(path);
            return pathTemp.Replace("\\", "/");
        }
        static string GetWindowDirectory(string path)
        {
            string pathTemp = Path.Combine(path);
            return pathTemp.Replace("/", "\\");
        }
    }
}
