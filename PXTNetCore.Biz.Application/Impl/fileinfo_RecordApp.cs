
namespace PXTNetCore.Biz.Application.Impl;

/// <summary>
/// 文件服务
/// </summary>
public class fileinfo_RecordApp : Ifileinfo_RecordApp
{
    private IFileinfo_recordService _fileinfo_RecordService { get; }
    private readonly ILogger<fileinfo_RecordApp> _logger;
    public fileinfo_RecordApp(IFileinfo_recordService fileinfo_RecordService, ILogger<fileinfo_RecordApp> logger)
    {
        _fileinfo_RecordService = fileinfo_RecordService;
        _logger = logger;
    }
    /// <summary>
    /// 导出文件
    /// </summary>
    /// <param name="parm"></param>
    /// <returns></returns>
    public Stream ExportFileListBySearch(ExportFileListRequest parm, string fileName)
    {
        try
        {
            var request = parm.Map<ExportFileListRequest, Fileinfo_RecordRequest>();
            request.PageSize = 20000;
            var list = _fileinfo_RecordService.Search(request).Items;
            if (!list.Any())
                throw new Exception("没有数据！");
            // 列头
            var heads = new List<ExcelColumn>();
            heads.Add(new ExcelColumn { Name = "文件ID", Key = "ID", Width = 50 });
            heads.Add(new ExcelColumn { Name = "文件名称", Key = "file_name", Width = 120 });
            heads.Add(new ExcelColumn { Name = "相对路径", Key = "reletivePath", Width = 250 });
            heads.Add(new ExcelColumn { Name = "扩展名", Key = "extension_name", Width = 120 });
            heads.Add(new ExcelColumn { Name = "所属应用", Key = "app_name", Width = 120 });
            heads.Add(new ExcelColumn { Name = "所属模块", Key = "module_name", Width = 120 });
            heads.Add(new ExcelColumn { Name = "上传人", Key = "CreatedUserID", Width = 120 });
            heads.Add(new ExcelColumn { Name = "上传时间", Key = "CreatedTime", Width = 120 });
            // 导出数据
            return ExcelHelper.BuildExcel(new ExcelHeader { title = fileName, theads = heads, MergeRow = 1 }, list.ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError("Excel导出失败！", ex);
            throw new MessageException("Excel导出失败！");
        }
    }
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
    public async Task<(long fileID, string uri)> FileStorageByPath(Stream stream, string fileName, AppNameEnum AppName = AppNameEnum.cps, ModuleNameEnum ModuleName = ModuleNameEnum.UploadFile, string service_flag = "0")
    {
        var date = DateTime.Now;
        var dir = RuntimeDirectoryUtils.GetRuntimeDirectory($"{AppContext.BaseDirectory}UploadFiles\\{AppName}\\{ModuleName}\\{date.Year}-{date.Month}");
        if (OperatingSystem.IsWindows() && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        if (OperatingSystem.IsLinux())
            Directory.CreateDirectory(dir);

        var savePath = RuntimeDirectoryUtils.GetRuntimeDirectory($"{dir}\\{GetUniqueFileName(fileName)}");
        using (FileStream fs = System.IO.File.Create(savePath))
        {
            // 复制文件
            await stream.CopyToAsync(fs);
            // 清空缓冲区数据
            await stream.FlushAsync();
        }
        var FileModel = new Fileinfo_RecordSaveRequest()
        {
            file_name = fileName,
            reletivePath = savePath.Replace(AppContext.BaseDirectory, "").Replace("\\", "/"),
            extension_name = fileName.Substring(fileName.LastIndexOf(".")),
            app_name = AppName,
            module_name = ModuleName,
            service_flag = service_flag
        };
        var ret = await _fileinfo_RecordService.SaveFileInfo(FileModel);
        if (ret)
            return new(FileModel.id, FileModel.reletivePath);
        else
            throw new MessageException("文件信息写入数据库失败，parm;" + FileModel.ToJson());
    }
    /// <summary>
    /// 获取唯一名字
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    private string GetUniqueFileName(string fileName)
    {
        string name = Path.GetFileNameWithoutExtension(fileName.Replace(' ', '_'));
        // $"{name}-{Thread.CurrentThread.ManagedThreadId}-{DateTime.Now.Ticks}{Path.GetExtension(fileName)}";
        return $"{name}-{Thread.CurrentThread.ManagedThreadId}-{DateTime.Now.Ticks}{Path.GetExtension(fileName)}";
    }
}
