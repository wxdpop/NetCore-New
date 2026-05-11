using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Common.Enum
{
    public enum AppNameEnum
    {
        /// <summary>
        /// 公共应用
        /// </summary>
        All = 0,
        /// <summary>
        /// 关务 Customs Process System
        /// </summary>
        cps = 1,
        //Esass = 2
    }
    /// <summary>
    /// 功能用途
    /// </summary>
    public enum ModuleNameEnum
    {
        /// <summary>
        /// 未分类
        /// </summary>
        All = 0,
        /// <summary>
        /// Excel数据
        /// </summary>
        Excel = 1,
        /// <summary>
        /// 上传的文件
        /// </summary>
        UploadFile = 2,

    }
}
