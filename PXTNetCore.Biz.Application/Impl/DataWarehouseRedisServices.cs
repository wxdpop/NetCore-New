using PXTNetCore.Cache;
using rongshu.DataWarehouse.DTO;
using rongshu.DataWarehouse.Interface;

namespace PXTNetCore.Biz.Application.Impl;

/// <summary>
/// 数仓接口服务缓存服务
/// </summary>
public class DataWarehouseRedisServices : IDataWarehouseRedisServices
{
    /// <summary>
    /// 数据仓库DBApi接口
    /// </summary>
    private IScopedProcessingService _scopedProcessingService { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="scopedProcessingService"></param>
    public DataWarehouseRedisServices(
        IScopedProcessingService scopedProcessingService)
    {
        _scopedProcessingService = scopedProcessingService;
    }

    /// <summary>
    /// 物料信息
    /// </summary>
    /// <returns></returns>
    public async Task<bool> ErpMaterialByCps()
    {
        //获取已分配物料组织
        var orglist = await _scopedProcessingService.DataWarehouseAllOrg();
        //存货类型
        foreach (EnumCategory category in Enum.GetValues(typeof(EnumCategory)))
        {
            //组织分组
            foreach (long org in orglist)
            {
                //缓存Key值
                var redisKey = $"{JobRedisKey.Verify_Material_Key}_{category.GetEnumDescription()}_{org}";
                //根据Key值获取缓存
                var _redis = await RedisCacheManager.GetStringAsync<List<MaterialDto>>(redisKey);
                if (_redis is null || _redis.Count.Equals(0))
                {
                    //根据存货类别，组织Id
                    var list = await _scopedProcessingService.DataWarehouseMaterialByType(category, org);
                    if (list is null || list.Count.Equals(0)) continue;
                    //Set Redis缓存
                    await RedisCacheManager.SetStringAsync(redisKey, list, RedisExpireConst.OneDay);
                }
            }
        }
        return true;
    }

    /// <summary>
    /// 获取物料缓存,根据存货类别、组织Id
    /// </summary>
    /// <param name="category">存货类型</param>
    /// <param name="orgId">组织Id</param>
    /// <returns></returns>
    public async Task<List<MaterialDto>> CpsMaterialByKey(EnumCategory category, long orgId)
    {
        //Cache缓存Key值
        var redisKey = $"{JobRedisKey.Verify_Material_Key}_{category.GetEnumDescription()}_{orgId}";
        //根据Key值获取缓存
        var _redis = await RedisCacheManager.GetStringAsync<List<MaterialDto>>(redisKey);
        if (_redis is null || _redis.Count.Equals(0))
        {
            //根据存货类别，组织Id
            var list = await _scopedProcessingService.DataWarehouseMaterialByType(category, orgId);
            if (list is null || list.Count.Equals(0)) return new List<MaterialDto>();
            //Set Redis缓存
            await RedisCacheManager.SetStringAsync(redisKey, list, RedisExpireConst.OneDay);
            return list;
        }
        else return _redis;//根据Key值获取缓存
    }
}
