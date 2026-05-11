using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Common
{
    /// <summary>
    /// 通用枚举
    /// </summary>
    public enum YesNo
    {
        Yes = 1,
        No = 0
    }


    public enum FunWayEnum
    {
        /// <summary>
        /// 不加密
        /// </summary>
        None = 0,

        /// <summary>
        /// 加密
        /// </summary>
        Encrypt = 1

    }

    public enum OperateTypeEnum
    {
        /// <summary>
        /// 添加
        /// </summary>
        Add = 1,
        /// <summary>
        /// 修改
        /// </summary>
        Update = 2,
        /// <summary>
        /// 删除
        /// </summary>
        Delete = 3,
        /// <summary>
        /// 登录
        /// </summary>
        Login = 4,
        /// <summary>
        /// 登出
        /// </summary>
        Logout = 5
    }

    public enum LevelEnum
    {
        /// <summary>
        /// 1级  省
        /// </summary>
        OneLevel = 1,

        /// <summary>
        /// 2级 市
        /// </summary>
        TwoLevel = 2,

        /// <summary>
        /// 3级 区
        /// </summary>
        ThreeLevel = 3

    }


}
