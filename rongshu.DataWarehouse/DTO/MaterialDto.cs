using System;
using System.Collections.Generic;
using System.Text;

namespace rongshu.DataWarehouse.DTO
{
    /// <summary>
    /// 数仓物料信息
    /// </summary>
    public partial class MaterialDto
    {
        /// <summary>
        /// 物料Id
        /// </summary>
        public long material_id { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string material_name { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string material_number { get; set; }

        /// <summary>
        /// 规格型号
        /// </summary>
        public string specification { get; set; }

        /// <summary>
        /// 使用组织Id
        /// </summary>
        public long org_id { get; set; }

        /// <summary>
        /// 物料组织名称
        /// </summary>
        public string use_org_name { get; set; }

        /// <summary>
        /// 物料存货类别Id
        /// </summary>
        public int? category_id { get; set; }

        /// <summary>
        /// 物料存货类别
        /// </summary>
        public string category_name { get; set; }
    }
}
