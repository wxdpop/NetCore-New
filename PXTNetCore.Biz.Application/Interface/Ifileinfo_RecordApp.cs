
namespace PXTNetCore.Biz.Application.Interface;

/// <summary>
/// 文件操作接口
/// </summary>
public interface Ifileinfo_RecordApp
{
    /// <summary>
    /// 导出文件
    /// </summary>
    /// <param name="parm"></param>
    /// <returns></returns>
    Stream ExportFileListBySearch(ExportFileListRequest parm, string fileName);

    /// <summary>
    /// 保存文件到本地
    /// </summary>
    /// <param name="stream">文件流</param>
    /// <param name="fileName">文件名称</param>
    /// <param name="AppName">应用名称</param>
    /// <param name="ModuleName">功能用途</param>
    /// <param name="service_flag">服务器标识(预留字段) 0：本地 1.OSS</param>
    /// <returns></returns>
    /// <exception cref="MessageException"></exception>
    Task<(long fileID, string uri)> FileStorageByPath(Stream stream, string fileName, AppNameEnum AppName = AppNameEnum.cps, ModuleNameEnum ModuleName = ModuleNameEnum.UploadFile, string service_flag = "0");
}
