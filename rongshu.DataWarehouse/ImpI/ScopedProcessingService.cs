using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using PXTNetCore.Common;
using PXTNetCore.Cache;
using Newtonsoft.Json;
using PXTNetCore.CommFramework;
using System.Collections.Generic;
using System;
using rongshu.DataWarehouse.Interface;
using rongshu.DataWarehouse.DTO;
using System.Threading.Tasks;
using PXTNetCore.DBUtility;
using PXTNetCore.Common.Enum;
using NPOI.SS.Formula.Functions;
using System.Linq;
using MySqlX.XDevAPI.Relational;

namespace rongshu.DataWarehouse.ImpI
{
    /// <summary>
    /// 数据仓库接口服务
    /// </summary>
    public class ScopedProcessingService : IScopedProcessingService
    {
        /// <summary>
        /// 数仓DBApi接口地址
        /// </summary>
        //private static readonly string serverHost = ConfigurationHelper.Configuration["DataWarehouse:ServerHost"];
        private static string serverHost = string.Empty;
        /// <summary>
        /// 数仓DBApi接口Token
        /// </summary>
        //private static readonly string token = ConfigurationHelper.Configuration["DataWarehouse:Token"];
        private static string token = string.Empty;

        /// <summary>
        /// 日志
        /// </summary>
        private static NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();

        public ScopedProcessingService(string _serverHost,string _token)
        {
            serverHost = _serverHost;
            token = _token;
        }
        /// <summary>
        /// 数仓DBApi接口获取物料信息
        /// </summary>
        /// <param name="category">存货类型</param>
        /// <param name="orgId">组织Id</param>
        /// <returns></returns>
        public Task<List<MaterialDto>> DataWarehouseMaterialByType(EnumCategory category, long orgId)
        {
            //物料存货类型分组
            List<KeyValuePair<EnumCategory, int[]>> typePairs = new List<KeyValuePair<EnumCategory, int[]>>() {
                new KeyValuePair<EnumCategory, int[]>(EnumCategory.R,new int[] {237}),//原材料
                new KeyValuePair<EnumCategory, int[]>(EnumCategory.S,new int[] {238}),//辅料
                new KeyValuePair<EnumCategory, int[]>(EnumCategory.P,new int[] {239,240,241}),//产成品
            };
            var pairs = typePairs.Find(p => p.Key.Equals(category));
            List<MaterialDto> children = new List<MaterialDto>();
            //数仓DbApi接口Token
            Dictionary<string, string> header = new Dictionary<string, string> { { "Authorization", token } };
            //获取总条数
            var verdata = new
            {
                org_id = orgId,
                type = pairs.Value
            };
            var verify = Request(serverHost + "/api/cps_materials_count", header, JsonConvert.SerializeObject(verdata), "application/json");
            if (verify is null) return Task.FromResult(new List<MaterialDto>());
            //页数
            var page = Convert.ToInt32(verify["data"][0]["count"].ToString());
            for (int i = 0; i <= page / 10000; i++)
            {
                var data = new
                {
                    count = i * 10000,
                    org_id = orgId,
                    type = pairs.Value
                };
                //获取对应组织下的物料信息
                var rows = Request(serverHost + "/api/cps_materials", header, JsonConvert.SerializeObject(data), "application/json");
                if (rows is null) continue;
                children.AddRange(FromJson<List<MaterialDto>>(rows["data"].ToString()));
            }

            return Task.FromResult(children);
        }

        /// <summary>
        /// 组织
        /// </summary>
        /// <returns></returns>
        public  Task<List<long>> DataWarehouseAllOrg()
        {
            //数仓DbApi接口Token
            Dictionary<string, string> header = new Dictionary<string, string> { { "Authorization", token } };
            var verify = Request(serverHost + "/api/Cps_Org", header, "", "application/x-www-form-urlencoded");
            if (verify is null) Task.FromResult(new List<long>());
            //组织
            List<OrganizationDto> org = FromJson<List<OrganizationDto>>(verify["data"].ToString());
            if (org is null || !org.Any()) Task.FromResult(new List<long>());
            return Task.FromResult(org.Select(p => p.fuseorgid).ToList());
        }

        /// <summary>
        /// POST接口提交
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="headers">Request Header</param>
        /// <param name="body">请求Json内容</param>
        /// <param name="contentType">Response内容类型</param>
        /// <returns></returns>
        public static JObject Request(string url, Dictionary<string, string> headers, string body, string contentType)
        {
            try
            {
                var json = HttpHelper.Post(url, headers, body, contentType);
                return JObject.Parse(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// string格式化T对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="json"></param>
        /// <returns></returns>
        public static T FromJson<T>(string json)
        {
            if (!string.IsNullOrWhiteSpace(json))
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            return default;
        }
    }
}
