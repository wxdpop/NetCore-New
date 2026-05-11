using PXTNetCore.Biz.DateModel;
using PXTNetCore.DBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PXTNetCore.Biz.Services.Interface
{
    public interface IFileinfo_recordService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Task<Fileinfo_Record> GetByFileID(long FileID);
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Paged<Fileinfo_RecordResponse> Search(Fileinfo_RecordRequest request);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="trans"></param>
        Task<bool> SaveFileInfo(Fileinfo_RecordSaveRequest dto, IDbTransaction trans = null);
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="persongId"></param>
        /// <param name="trans"></param>
        /// <returns></returns>
        Task<bool> DeleteByFileID(long FileID, IDbTransaction trans = null);
    }
}
