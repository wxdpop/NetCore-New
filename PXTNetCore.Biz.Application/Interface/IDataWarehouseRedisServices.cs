
using rongshu.DataWarehouse.DTO;

namespace PXTNetCore.Biz.Application.Interface;

/// <summary>
/// 数仓接口服务缓存服务
/// </summary>
public interface IDataWarehouseRedisServices
{
    /// <summary>
    /// 物料信息
    /// </summary>
    /// <returns></returns>
    Task<bool> ErpMaterialByCps();

    /// <summary>
    /// 获取物料缓存,根据存货类别、组织Id
    /// </summary>
    /// <param name="category">存货类型</param>
    /// <param name="orgId">组织Id</param>
    /// <returns></returns>
    Task<List<MaterialDto>> CpsMaterialByKey(EnumCategory category, long orgId);
}
