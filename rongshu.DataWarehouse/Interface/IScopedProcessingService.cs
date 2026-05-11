using PXTNetCore.CommFramework;
using rongshu.DataWarehouse.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rongshu.DataWarehouse.Interface
{
    /// <summary>
    /// 数据仓库DBApi接口服务
    /// </summary>
    public interface IScopedProcessingService
    {
        /// <summary>
        /// 获取组织架构Id
        /// </summary>
        /// <returns></returns>
        Task<List<long>> DataWarehouseAllOrg();

        /// <summary>
        /// 获取物料信息，根据存货类型、使用组织Id
        /// </summary>
        /// <param name="category">存货类型</param>
        /// <param name="orgId">组织Id</param>
        /// <returns></returns>
        Task<List<MaterialDto>> DataWarehouseMaterialByType(EnumCategory category, long orgId);
    }
}