using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PXTNetCore.CommFramework
{
    /// <summary>
    /// 存货类型
    /// </summary>
    public enum EnumCategory
    {
        /// <summary>
        /// 产成品
        /// </summary>
        [Description("P")]
        P,

        /// <summary>
        /// 原材料
        /// </summary>
        [Description("R")]
        R,

        /// <summary>
        /// 辅料
        /// </summary>
        [Description("S")]
        S,
    }
}
