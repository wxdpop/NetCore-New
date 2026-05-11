using Dapper.Contrib.Extensions;
using Newtonsoft.Json;
using PXTNetCore.Common.Enum;
using PXTNetCore.DBUtility;
using System;
using System.ComponentModel;

namespace PXTNetCore.Biz.DateModel
{
    /// <summary>
    /// 文件上传信息表
    /// </summary>
    [Table("t_sys_fileinfo_record")]
    public class Fileinfo_Record : EntityWithExplicitID
    {
        /// <summary>
        /// 原文件名包括扩展名
        /// </summary>
        public string file_name { get; set; }
        /// <summary>
        /// 相对路径
        /// </summary>
        public string reletivePath { get; set; }
        /// <summary>
        /// 扩展名
        /// </summary>
        public string extension_name { get; set; }
        /// <summary>
        /// 服务器标识(预留字段)
        /// </summary>
        public string service_flag { get; set; }
        /// <summary>
        /// 归属应用
        /// </summary>
        public AppNameEnum app_name { get; set; }
        /// <summary>
        /// 归属模块
        /// </summary>
        public ModuleNameEnum module_name { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class Fileinfo_RecordRequest : PagingRequest
    {
        public long? id { get; set; }
        /// <summary>
        /// 开始时间 
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        public string file_name { get; set; }
        /// <summary>
        /// 服务器标识(预留字段)
        /// </summary>
        public string service_flag { get; set; }
        /// <summary>
        /// 归属应用
        /// </summary>
        public AppNameEnum? app_name { get; set; }
        /// <summary>
        /// 归属模块
        /// </summary>
        public ModuleNameEnum? module_name { get; set; }

    }
    public class Fileinfo_RecordResponse : Fileinfo_Record
    {

        /// <summary>
        /// 创建者ID
        /// </summary>
        //[JsonIgnore]
        public override string created_user_id { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        //[JsonIgnore]
        public override DateTime created_time { get; set; }
        /// <summary>
        /// 修改者ID
        /// </summary>
        [JsonIgnore]
        public override string modified_user_id { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [JsonIgnore]
        public override DateTime modified_time { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        [JsonIgnore]
        public override bool is_deleted { get; set; }
    }
    public class Fileinfo_RecordSaveRequest : WithExplicitID
    {
        /// <summary>
        /// 原文件名包括扩展名
        /// </summary>
        public string file_name { get; set; }
        /// <summary>
        /// 相对路径
        /// </summary>
        public string reletivePath { get; set; }
        /// <summary>
        /// 扩展名
        /// </summary>
        public string extension_name { get; set; }
        /// <summary>
        /// 服务器标识(预留字段) 0：本地 1.OSS
        /// </summary>
        public string service_flag { get; set; } = "0";
        /// <summary>
        /// 归属应用
        /// </summary>
        public AppNameEnum? app_name { get; set; }
        /// <summary>
        /// 归属模块
        /// </summary>
        public ModuleNameEnum? module_name { get; set; }
    }

    public class ExportFileListRequest
    {
        /// <summary>
        /// 开始时间 
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 服务器标识(预留字段)
        /// </summary>
        public string service_flag { get; set; }
        /// <summary>
        /// 归属应用
        /// </summary>
        public AppNameEnum? app_name { get; set; }
        /// <summary>
        /// 归属模块
        /// </summary>
        public ModuleNameEnum? module_name { get; set; }
    }
}
