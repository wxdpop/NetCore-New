using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PXTNetCore.Auth;
using PXTNetCore.Biz.Application.Impl;
using PXTNetCore.Biz.Application.Interface;
using PXTNetCore.Biz.DateModel;
using PXTNetCore.Biz.Services.Interface;
using PXTNetCore.CommFramework;
using PXTNetCore.Common;
using PXTNetCore.Common.Enum;
using PXTNetCore.DBUtility;
using PXTNetCore.Extensions;

namespace PXTNetCore.FileApi.Controllers
{
    /// <summary>
    /// 文件管理
    /// </summary> 
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : BaseController
    {
        private static string MaxImageLength = (1024 * 10).ToString();//单位 kb
        private readonly string[] _image_types = { ".gif", ".png", ".jpg", ".jpeg", ".bmp", ".ico" };
        private IFileinfo_recordService _fileinfo_RecordService { get; }
        private readonly ILogger<FilesController> _logger;
        private Ifileinfo_RecordApp _ifileinfo_RecordApp { get; }
        public FilesController(IFileinfo_recordService fileinfo_RecordService, ILogger<FilesController> logger
            , Ifileinfo_RecordApp ifileinfo_RecordApp)
        {
            _fileinfo_RecordService = fileinfo_RecordService;
            _logger = logger;
            _ifileinfo_RecordApp = ifileinfo_RecordApp;
        }
        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="file"></param>
        /// <param name="AppName"></param>
        /// <param name="ModuleName"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        [HttpPost("Upload")]
        //[DisableRequestSizeLimit]
        public async Task<(long fileID, string uri)> Upload(IFormFile file, [FromQuery] AppNameEnum AppName = AppNameEnum.All, [FromQuery] ModuleNameEnum ModuleName = ModuleNameEnum.All)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));
            //var ext = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();
            //if (!_image_types.Contains(ext)) throw new MessageException("文件格式不在支持范围内!");
            string name = file.FileName;
            var date = DateTime.Now;
            var dir = $"{AppName}\\{ModuleName}\\{date.Year}-{date.Month}";

            var FileInfo = _ifileinfo_RecordApp.FileStorageByPath(file.OpenReadStream(), name, dir, AppName, ModuleName);
            return await FileInfo;

        }
        /// <summary>
        /// 上传图片
        /// </summary>
        /// <returns></returns>
        [HttpPost("UploadImage")]
        public async Task<(long fileID, string uri)> UploadFaces(IFormFile file, [FromQuery] AppNameEnum AppName = AppNameEnum.All, [FromQuery] ModuleNameEnum ModuleName = ModuleNameEnum.All)
        {
            if (file == null) throw new MessageException("文件数据为空！");
            string name = file.FileName;
            var ext = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_image_types.Contains(ext)) throw new MessageException("文件格式错误，只能上传图片!");
            var length = file.Length;//1kb=1024B
            if (length > int.Parse(MaxImageLength ?? "2048") * 1024)//上传图片不能>2048kb
            {
                throw new Exception($"上传图片不能>{MaxImageLength}kb");
            }
            var date = DateTime.Now;
            var dir = $"\\{AppName}\\{ModuleName}\\{date.Year}-{date.Month}";

            var FileInfo = _ifileinfo_RecordApp.FileStorageByPath(file.OpenReadStream(), dir, name, AppName, ModuleName);
            return await FileInfo;

        }

        /// <summary>
        /// 获取文件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet("Search")]
        public async Task<Paged<Fileinfo_RecordResponse>> Search([FromQuery] Fileinfo_RecordRequest request)
        {

            return _fileinfo_RecordService.Search(request);
        }
        /// <summary>
        /// 根据FileID获取文件信息
        /// </summary>
        /// <param name="FileID">FileID</param>
        /// <returns></returns>
        [HttpGet("{FileID}/ByID")]
        public async Task<Fileinfo_Record> ByID(long FileID)
        {
            //var ret = await _fileinfo_RecordService.GetByFileID(FileID);
            //Data.Status = EnumApiStatus.BizOK;
            //Data.Msg = "成功！";
            //Data.Data = ret;
            return await _fileinfo_RecordService.GetByFileID(FileID);
        }
        /// <summary>
        /// 根据FileID删除文件信息
        /// </summary>
        /// <param name="FileID">FileID</param>
        /// <returns></returns>
        [HttpDelete("{FileID}")]
        public async Task<bool> Delete(long FileID)
        {
            return await _fileinfo_RecordService.DeleteByFileID(FileID);
        }
        /// <summary>
        /// 根据条件导出文件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet("ExportFileListBySearch")]
        [IgnoreApiResultWrap]
        [AllowAnonymous]
        public FileResult ExportFileListBySearch([FromQuery] ExportFileListRequest request)
        {
            if (!request.app_name.HasValue) throw new MessageException("app_name不能空！");
            string fileName = $"FileList{DateTime.Now.ToString("yyyy-MM-dd")}";
            var ms = _ifileinfo_RecordApp.ExportFileListBySearch(request, fileName);
            return File(ms, "application/octet-stream", System.Web.HttpUtility.UrlEncode(fileName + ".xlsx"));
        }
    }
}
