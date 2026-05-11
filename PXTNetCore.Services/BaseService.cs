using PXTNetCore.DBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace PXTNetCore.Biz.Services
{
    public class BaseService<T> where T : EntityWithExplicitID
    {
        public DapperDB DB;
        public BaseService()
        {
            DB = DBFactory.CreateDapperDB("cps_management");
        }
        /// <summary>
        /// 保存，修改共用方法 （保存时主键Id置空不用赋值，修改时主键Id不能为空）
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="dto"></param>
        /// <param name="trans"></param>
        /// <returns></returns>
        public virtual async Task<bool> Save<TSource>(TSource dto, IDbTransaction trans = null) where TSource : class, IEntityWithID
        {
            return await DB.SaveAsync<T, TSource>(dto, trans);
        }
        /// <summary>
        /// 假删除 IsDeleted = true
        /// </summary>
        /// <param name="id"></param>
        /// <param name="trans"></param>
        /// <returns></returns>
        public virtual async Task<bool> Delete(long id, IDbTransaction trans = null)
        {
            return await DB.DeleteAsync<T>(id, trans);
        }

        public virtual async Task<T> GetByID(long id, IDbTransaction trans = null)
        {

            return await DB.QueryIDAsync<T>(id, trans);
        }
    }
}
