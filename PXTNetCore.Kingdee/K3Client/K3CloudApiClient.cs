using PXTNetCore.Kingdee.DataEntity;
using PXTNetCore.Kingdee.DataEntity.PresetEntity;
using Newtonsoft.Json;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;

namespace PXTNetCore.Kingdee.K3Client
{
    public class K3CloudApiClient
    {
        /// <summary>
        /// 缓存最近一次登录信息
        /// </summary>
        internal LoginResult LastLoginInfo;
        public K3Config CurrentConfig { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public K3CloudApiClient(K3Config config)
        {
            this.CurrentConfig = config;
        }
        /// <summary>
        /// 切换用户
        /// </summary>
        public K3CloudApiClient User(string userName, string password = null)
        {
            if (string.IsNullOrEmpty(userName)) return this;
            CurrentConfig.UserName = userName;
            CurrentConfig.Password = password;
            return this;
        }
        public K3CloudApiClient Configure(K3Config config)
        {
            this.CurrentConfig = config;
            return this;
        }
        public async Task<bool> ValidateUserAsync(CancellationToken cancellation = default)
        {
            if (!string.IsNullOrEmpty(CurrentConfig.Password)) { return await ValidateUserAsync(CurrentConfig.UserName, CurrentConfig.Password, cancellation); }
            object[] Parameters = { CurrentConfig.AcctId, CurrentConfig.UserName, CurrentConfig.AppID, CurrentConfig.AppSecret, CurrentConfig.LCID };
            var httpClient = new K3CloudHttpClient
            {
                BaseUrl = CurrentConfig.ServerHost,
                Path = "/Kingdee.BOS.WebApi.ServicesStub.AuthService.LoginByAppSecret.common.kdsvc",
                Content = JsonConvert.SerializeObject(Parameters)
            };
            var htmlContent = await httpClient.PostAsync(cancellation);
            var result = JsonConvert.DeserializeObject<LoginResult>(htmlContent);
            return result.LoginResultType == LoginResultType.Success;
        }

        public async Task<bool> ValidateUserAsync(string user, string pass, CancellationToken cancellation = default)
        {
            object[] Parameters = { CurrentConfig.AcctId, user, pass, CurrentConfig.LCID };
            var httpClient = new K3CloudHttpClient
            {
                BaseUrl = CurrentConfig.ServerHost,
                Path = "/Kingdee.BOS.WebApi.ServicesStub.AuthService.ValidateUser.common.kdsvc",
                Content = JsonConvert.SerializeObject(Parameters)
            };
            var htmlContent = await httpClient.PostAsync(cancellation);
            var result = JsonConvert.DeserializeObject<LoginResult>(htmlContent);
            return result.LoginResultType == LoginResultType.Success;
        }

        /// <summary>
        /// 查询表单
        /// </summary>
        /// <param name="formId">表单Id</param>
        /// <param name="field">字段(多字段用,隔开)</param>
        /// <param name="filter">筛选表达式</param>
        /// <param name="order">排序规则(asc或desc)</param>
        /// <param name="topRowCount">返回总行数，整型（非必录）</param>
        /// <param name="startRow">开始行索引，整型（非必录）</param>
        /// <param name="limit">最大行数，整型，不能超过2000（非必录）</param>
        public async Task<string> NativeExecuteBillQueryAsync(string formId, string field, string filter = "", string order = "", int topRowCount = 0, int startRow = 0, int limit = 0)
        {
            var obj = new
            {
                FormId = formId,
                FieldKeys = field,
                FilterString = filter,
                OrderString = order,
                TopRowCount = topRowCount,
                StartRow = startRow,
                Limit = limit
            };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.ExecuteBillQuery", obj);
            if (rest == "[]") { return null; }
            if (rest.Contains("MsgCode") || rest.Contains("_Bracket")) { throw new Exception(rest); }
            return rest;
        }

        /// <summary>
        /// 即时库存查询
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> GetInventoryDataAsync(InventoryParamModel paramData)
        {
            var rest = await ExecuteAsync("Kingdee.K3.SCM.WebApi.ServicesStub.InventoryQueryService.GetInventoryData", JsonConvert.SerializeObject(new[] { paramData }), true);
            return JsonConvert.DeserializeObject<ResponseModel>(rest);
        }

        #region 表单保存
        /// <summary>
        /// 表单保存
        /// </summary>
        /// <param name="bill">表单</param>
        /// <param name="IsAutoSubmitAndAudit">自动提交审核</param>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> SaveAsync(K3SaveParam bill)
        {
            var FormId = bill.FromId;
            var response = await SaveAsync(FormId, bill);
            var saveResult = JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(response);
            if (bill.IsAutoSubmitAndAudit)
            {
                if (saveResult.Result.ResponseStatus.IsSuccess)
                {
                    var pkId = saveResult.Result.ResponseStatus.SuccessEntitys[0].Id;
                    var submitResult = await SubmitAsync(FormId, pkId);
                    if (submitResult.Result.ResponseStatus.IsSuccess)
                    {
                        var auditResult = await AuditAsync(FormId, pkId);
                        return auditResult;
                    }
                    return submitResult;
                }
            }
            return saveResult;
        }
        public async Task<string> SaveAsync(string formid, object obj)
        {
            return await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.Save", formid, obj);
        }

        /// <summary>
        /// 批量保存
        /// </summary>
        /// <param name="formid"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public async Task<string> BatchSaveAsync(string formid, object obj)
        {
            return await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.BatchSave", formid, obj);
        }

        #endregion

        /// <summary>
        /// 表单提交
        /// </summary>
        /// <param name="FormId"></param>
        /// <param name="FId"></param>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> SubmitAsync(string FormId, object FId)
        {
            var bill = new
            {
                CreateOrgId = 0,
                Numbers = Array.Empty<string>(),
                Ids = $"{FId}",
                SelectedPostId = 0,
                NetworkCtrl = "",
                IgnoreInterationFlag = ""
            };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.Submit", FormId, bill);
            return JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);
        }

        /// <summary>
        /// 表单审核
        /// </summary>
        /// <param name="FormId"></param>
        /// <param name="FId"></param>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> AuditAsync(string FormId, object FId)
        {
            var bill = new
            {
                CreateOrgId = 0,
                Numbers = Array.Empty<string>(),
                Ids = $"{FId}",
                InterationFlags = "",
                NetworkCtrl = "",
                IsVerifyProcInst = "",
                IgnoreInterationFlag = ""
            };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.Audit", FormId, bill);
            return JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);
        }

        /// <summary>
        /// 撤销服务接口
        /// </summary>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> CancelAssign(string FormId, int FId)
        {
            var bill = new
            {
                CreateOrgId = 0,
                Numbers = Array.Empty<string>(),
                Ids = $"{FId}",
                NetworkCtrl = ""
            };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.CancelAssign", FormId, bill);
            return JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);

        }

        /// <summary>
        /// 表单撤销提交或者反审核
        /// </summary>
        /// <param name="FormId"></param>
        /// <param name="FId"></param>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> UnAuditAsync(string FormId, int FId)
        {
            var bill = new
            {
                CreateOrgId = 0,
                Numbers = Array.Empty<string>(),
                Ids = $"{FId}",
                InterationFlags = "",
                NetworkCtrl = "",
                IsVerifyProcInst = ""
            };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.UnAudit", FormId, bill);
            return JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);

        }

        /// <summary>
        /// 表单删除
        /// </summary>
        /// <param name="FormId"></param>
        /// <param name="FId"></param>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> DeleteAsync(string FormId, int FId)
        {
            var bill = new
            {
                CreateOrgId = 0,
                Numbers = Array.Empty<string>(),
                Ids = $"{FId}",
                NetworkCtrl = ""
            };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.Delete", FormId, bill);
            return JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);
        }

        /// <summary>
        /// 下推单据
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="entryIds">分录内码,多条分录用逗号分隔</param>
        /// <param name="ruleId">单据转换内码</param>
        /// <param name="user"></param>
        /// <param name="pass"></param>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> PushAsync(string FormId, string entryIds, string ruleId)
        {
            var data = new
            {
                Ids = "",
                Numbers = Array.Empty<string>(),
                EntryIds = entryIds,
                RuleId = ruleId,
                TargetBillTypeId = "",
                TargetOrgId = 0,
                TargetFormId = "",
                IsEnableDefaultRule = "false",
                IsDraftWhenSaveFail = "false",
                CustomParams = new { }
            };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.Push", FormId, data);
            var obj = JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);
            return obj;
        }

        /// <summary>
        /// 操作接口
        /// </summary>
        /// <returns></returns>
        public async Task<K3ApiResult<K3SaveResult>> ExcuteOperationAsync(string formid, string opNumber, object data)
        {
            var obj = new object[3] { formid, opNumber, data };
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.ExcuteOperation", JsonConvert.SerializeObject(obj));
            return JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);
        }

        public async Task<K3ApiResult<K3SaveResult>> SendMessage(List<K3MessageModel> models)
        {
            var data = new K3CloudMessage(models);
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.SendMsg", data);
            var obj = JsonConvert.DeserializeObject<K3ApiResult<K3SaveResult>>(rest);
            return obj;
        }

        /// <summary>
        /// 元数据查询
        /// </summary>
        /// <param name="FormId">业务对象表单Id（必录）</param>
        /// <returns></returns>
        public async Task<K3ApiResult<K3BusinessInfoResult>> QueryBusinessInfoAsync(string FormId)
        {
            if (string.IsNullOrEmpty(FormId)) return null;
            var rest = await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.QueryBusinessInfo", new { FormId });
            var obj = JsonConvert.DeserializeObject<K3ApiResult<K3BusinessInfoResult>>(rest);
            return obj;
        }

        /// <summary>
        /// 元数据查询
        /// </summary>
        public async Task<K3ApiResult<K3BusinessInfoResult>> QueryBusinessInfoAsync<T>(string FormId)
        {
            if (string.IsNullOrEmpty(FormId)) return null;
            return await QueryBusinessInfoAsync(FormId);
        }
        public async Task<List<DataCenter>> GetDataCentersAsync()
        {
            var httpContent = new K3CloudHttpClient
            {
                BaseUrl = CurrentConfig.ServerHost,
                Path = "/Kingdee.BOS.ServiceFacade.ServicesStub.Account.AccountService.GetDataCenterList.common.kdsvc"
            };
            return JsonConvert.DeserializeObject<List<DataCenter>>(await httpContent.GetAsync());
        }

        /// <summary>
        /// 请求自定义接口
        /// 如：获取汇率体系元数据
        /// var pram =  new { FormId = "BD_Rate" };
        /// var ret = await K3Scoped.Client.QueryCustomAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.QueryBusinessInfo", pram);
        /// </summary>
        /// <param name="servicename">服务名</param>
        /// <param name="data">参数</param>
        /// <returns></returns>
        public async Task<string> ExecuteAsync(string servicename, object data = null)
        {
            return await ExecuteAsync(servicename, JsonConvert.SerializeObject(new object[1] { data }));
        }
        public async Task<string> ExecuteAsync(string servicename, string formid, object data = null)
        {
            return await ExecuteAsync(servicename, JsonConvert.SerializeObject(new object[2] { formid, data }));
        }

        public async Task<string> ExecuteAsync(string servicename, string parameters = null)
        {
            bool validate;
            if (this.CurrentConfig.UserName != null && this.CurrentConfig.Password != null)
            {
                validate = await ValidateUserAsync(this.CurrentConfig.UserName, this.CurrentConfig.Password);
            }
            else
            {
                validate = await ValidateUserAsync();
            }
            if (validate)
            {
                K3CloudHttpClient client = new()
                {
                    BaseUrl = CurrentConfig.ServerHost,
                    Path = $"/{servicename}.common.kdsvc",
                    Content = parameters
                };
                return await client.PostAsync();
            }
            return null;
        }

        /// <summary>
        /// 下载文件服务器附件
        /// </summary>
        public async Task<string> Download(string _fileId)
        {
            var data = new
            {
                FileId = _fileId,
                StartIndex = 0
            };
            return await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.AttachmentDownLoad", data);
        }

        public async Task<string> UploadToBill(string FileName, string FormId, bool IsLast, string InterId, string BillNO, string SendByte, string AliasFileName = null)
        {
            var data = new
            {
                FileName,
                FormId,
                IsLast,
                InterId,
                BillNO,
                AliasFileName,
                SendByte
            };
            return await ExecuteAsync("Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.AttachmentUpLoad", data);
        }

        /// <summary>
        /// 转换可空类型值
        /// </summary>
        /// <returns></returns>
        [DebuggerStepThrough]
        private static object ConvertNullableType(object value, Type conversionType)
        {
            if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                if (value != null)
                {
                    NullableConverter nullableConverter = new(conversionType);
                    conversionType = nullableConverter.UnderlyingType;
                }
                else
                {
                    return null;
                }
            }
            try
            {
                return Convert.ChangeType(value, conversionType);
            }
            catch
            {
                return Activator.CreateInstance(conversionType);
            }
        }

        /// <summary>
        /// 给属性赋值
        /// </summary>
        /// <param name="objectValue">this</param>
        /// <param name="propertyName">属性名</param>
        /// <param name="value">属性值</param>
        private void SetPropertyValue(object objectValue, string propertyName, object value)
        {
            var propertyInfo = objectValue.GetType().GetProperty(propertyName);
            if (typeof(IList).IsAssignableFrom(propertyInfo.PropertyType))
            {
                var newList = Activator.CreateInstance(typeof(List<>).MakeGenericType(propertyInfo.PropertyType.GenericTypeArguments));
                propertyInfo.SetValue(objectValue, newList, null);
                var addMethod = newList.GetType().GetMethod("Add");
                foreach (var item in (IEnumerable)value)
                {
                    addMethod.Invoke(newList, new object[] { item });
                }
            }
            else
            {
                propertyInfo.SetValue(objectValue, value, null);
            }
        }
    }
}
