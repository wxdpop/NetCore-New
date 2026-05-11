
namespace PXTNetCore.Biz.Services.ImpI;

public class Fileinfo_recordService : BaseService<Fileinfo_Record>, IFileinfo_recordService
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<Fileinfo_Record?> GetByFileID(long FileID)
    {
        if (FileID > 0)
            return await GetByID(FileID);
        else

            return null;
    }
    /// <summary>
    /// 获取列表
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public Paged<Fileinfo_RecordResponse> Search(Fileinfo_RecordRequest request)
    {
        var conditions = new List<string>();
        conditions.Add(" A.is_deleted = 0 ");
        if (request.id.HasValue && (request.id.Value > 0))
        {
            conditions.Add(" A.id = @id ");
        }
        if (request.StartTime.HasValue)
        {
            conditions.Add($" A.created_time >= @StartTime ");
        }
        if (request.EndTime.HasValue)
        {
            conditions.Add($" A.created_time <= @EndTime ");
        }
        if (!string.IsNullOrEmpty(request.file_name))
        {
            conditions.Add(" A.file_name LIKE @file_name ");
            request.Keyword = $"%{request.file_name}%";
        }
        if (request.app_name.HasValue)
        {
            conditions.Add(" A.app_name = @app_name ");
        }
        if (request.module_name.HasValue)
        {
            conditions.Add(" A.module_name = @module_name ");
        }
        var sql = @"SELECT
	                    A.id, 
	                    A.file_name, 
	                    A.reletivePath, 
	                    A.extension_name, 
	                    A.service_flag, 
	                    A.app_name, 
	                    A.module_name, 
	                    A.created_time
                        FROM
	                    t_sys_fileinfo_record AS A WHERE " + string.Join(" AND ", conditions) + " ORDER BY A.created_time DESC";
        return this.DB.QueryPaged<Fileinfo_RecordResponse>(sql, request.Page, request.PageSize, request);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="trans"></param>
    public async Task<bool> SaveFileInfo(Fileinfo_RecordSaveRequest dto, IDbTransaction trans = null)
    {
        return await Save(dto);
    }
    /// <summary>
    /// 删除
    /// </summary>
    /// <param name="persongId"></param>
    /// <param name="trans"></param>
    /// <returns></returns>
    public async Task<bool> DeleteByFileID(long FileID, IDbTransaction trans = null)
    {
        if (FileID > 0)
            return await Delete(FileID, trans);
        else
            return false;
    }

}
