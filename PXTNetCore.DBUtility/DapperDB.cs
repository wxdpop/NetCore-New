using Dapper;
using Dapper.Contrib.Extensions;
using PXTNetCore.CommFramework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PXTNetCore.DBUtility
{
    public class DapperDB
    {
        static Func<string> FunGetUserID = null;
        public static void Config(Func<string> funGetUserID)
        {
            FunGetUserID = funGetUserID;
        }
        string UserID
        {
            get
            {
                return FunGetUserID == null ? "" : FunGetUserID();
            }
        }
        #region Dapper 构造函数
        public string DataBaseName { get; private set; }
        private DBInfo DatabaseInfo { get; set; }
        //public DapperDB() { }
        internal DapperDB(string dbName, DBInfo dbInfo)
        {
            DataBaseName = dbName;
            DatabaseInfo = dbInfo;
        }

        private DbConnection Connection { get { return DBFactory.CreateDbConnection(DatabaseInfo.DbType, DatabaseInfo.ConnectionString); } }

        #endregion

        #region Dapper 执行事务

        public bool ExecuteWithTransaction(Func<IDbTransaction, int> func)
        {
            var r = 0;
            using (DbConnection conn = Connection)
            {
                IDbTransaction trans = conn.BeginTransaction();
                try
                {
                    r = func(trans);
                    trans.Commit();
                }
                catch (Exception e)
                {
                    trans.Rollback();
                    throw e;
                }
                finally
                {
                    trans.Dispose();
                }
            };
            return r > 0;
        }

        public async Task<bool> ExecuteWithTransactionAsync(Func<IDbTransaction, Task<int>> func)
        {
            var r = 0;

            using (DbConnection conn = Connection)
            {
                IDbTransaction trans = conn.BeginTransaction();
                try
                {
                    r = await func(trans);
                    trans.Commit();
                }
                catch (Exception e)
                {
                    trans.Rollback();
                    throw (e);
                }
                finally
                {
                    trans.Dispose();
                }
            };
            return r > 0;
        }

        #endregion

        #region Dapper 执行命令

        public int Execute(string sql, object param = null, IDbTransaction trans = null)
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return conn.Execute(sql, param);
                }
            else
                return trans.Connection.Execute(sql, param, trans);
        }

        public async Task<int> ExecuteAsync(string sql, object param = null, IDbTransaction trans = null)
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return await conn.ExecuteAsync(sql, param);
                }
            else
                return await trans.Connection.ExecuteAsync(sql, param, trans);
        }

        public TReturn ExecuteScalar<TReturn>(string sql, object param = null, IDbTransaction trans = null)
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return conn.ExecuteScalar<TReturn>(sql, param, trans);
                }
            else
                return trans.Connection.ExecuteScalar<TReturn>(sql, param, trans);
        }
        public async Task<TReturn> ExecuteScalarAsync<TReturn>(string sql, object param = null, IDbTransaction trans = null)
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return await conn.ExecuteScalarAsync<TReturn>(sql, param);
                }
            else
                return await trans.Connection.ExecuteScalarAsync<TReturn>(sql, param, trans);
        }

        #endregion

        #region Dapper 保存数据
        public async Task<bool> SaveAsync<TEntity, TSource>(TSource source, IDbTransaction trans = null) where TEntity : class, IEntityWithID where TSource : class, IEntityWithID
        {
            bool ret = false;
            TEntity entity;
            if (source.id > 0)
            {
                entity = this.QueryID<TEntity>(source.id, trans);
                entity = CopyValueFrom<TEntity, TSource>(source, entity);
                ret = await this.UpdateAsync(entity, trans);
            }
            else
            {
                entity = CopyFrom<TEntity, TSource>(source);
                long ID = IdGenerater.GetNextId();
                entity.id = ID;
                ret = await this.AddAsync(entity, trans);
                source.id = ID;
            }
            return ret;
        }

        public bool Save<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (entity.id > 0)
            {
                return this.Update(entity, trans);
            }
            else
            {
                return this.Add(entity, trans);
            }
        }

        public async Task<bool> SaveAsync<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (entity.id > 0)
            {
                return await this.UpdateAsync(entity, trans);
            }
            else
            {
                return await this.AddAsync(entity, trans);
            }
        }
        #endregion

        #region Dapper 新增数据

        public async Task<bool> AddAsync<TEntity, TSource>(TSource source, IDbTransaction trans = null) where TEntity : class, IEntityWithID where TSource : class, IEntityWithID
        {
            TEntity entity;
            entity = CopyFrom<TEntity, TSource>(source);
            return await this.AddAsync(entity, trans);
        }

        public bool Add<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).created_time = ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).created_user_id = ((IAuditEntity)entity).modified_user_id = this.UserID;
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    entity.id = conn.Insert(entity, trans);
                }
            else
                entity.id = trans.Connection.Insert(entity, trans);

            return true;
        }

        public async Task<bool> AddAsync<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).created_time = ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).created_user_id = ((IAuditEntity)entity).modified_user_id = this.UserID;
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    entity.id = await conn.InsertAsync(entity, trans);
                }
            else
                entity.id = await trans.Connection.InsertAsync(entity, trans);
            return true;
        }

        public long Add<TEntity>(IEnumerable<TEntity> entitys, IDbTransaction trans = null) where TEntity : IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                entitys.ToList().ForEach(entity =>
                {
                    ((IAuditEntity)entity).created_time = ((IAuditEntity)entity).modified_time = DateTime.Now;
                    ((IAuditEntity)entity).created_user_id = ((IAuditEntity)entity).modified_user_id = this.UserID;
                });
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return conn.Insert(entitys, trans);
                }
            else
                return trans.Connection.Insert(entitys, trans);
        }

        public async Task<long> AddAsync<TEntity>(IEnumerable<TEntity> entitys, IDbTransaction trans = null) where TEntity : IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                entitys.ToList().ForEach(entity =>
                {
                    ((IAuditEntity)entity).created_time = ((IAuditEntity)entity).modified_time = DateTime.Now;
                    ((IAuditEntity)entity).created_user_id = ((IAuditEntity)entity).modified_user_id = this.UserID;
                });
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return await conn.InsertAsync(entitys, trans);
                }
            else
                return await trans.Connection.InsertAsync(entitys, trans);
        }


        #endregion

        #region Dapper 更新数据

        public async Task<bool> UpdateAsync<TEntity, TSource>(TSource source, IDbTransaction trans = null) where TEntity : class, IEntityWithID where TSource : class, IEntityWithID
        {
            TEntity entity;
            entity = this.QueryID<TEntity>(source.id, trans);
            entity = CopyValueFrom<TEntity, TSource>(source, entity);
            return await this.UpdateAsync(entity, trans);
        }

        public bool Update<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).modified_user_id = this.UserID;
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return conn.Update(entity, trans);
                }
            else
                return trans.Connection.Update(entity, trans);
        }
        public async Task<bool> UpdateAsync<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).modified_user_id = this.UserID;
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return await conn.UpdateAsync(entity, trans);
                }
            else
                return await trans.Connection.UpdateAsync(entity, trans);
        }

        public bool Update<TEntity>(IEnumerable<TEntity> entitys, IDbTransaction trans = null) where TEntity : IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                entitys.ToList().ForEach(entity =>
                {
                    ((IAuditEntity)entity).modified_time = DateTime.Now;
                    ((IAuditEntity)entity).modified_user_id = this.UserID;
                });
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return conn.Update(entitys, trans);
                }
            else
                return trans.Connection.Update(entitys, trans);
        }
        public async Task<bool> UpdateAsync<TEntity>(IEnumerable<TEntity> entitys, IDbTransaction trans = null) where TEntity : IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                entitys.ToList().ForEach(entity =>
                {
                    ((IAuditEntity)entity).modified_time = DateTime.Now;
                    ((IAuditEntity)entity).modified_user_id = this.UserID;
                });
            }
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return await conn.UpdateAsync(entitys, trans);
                }
            else
                return await trans.Connection.UpdateAsync(entitys, trans);
        }

        #endregion

        #region Dapper 删除数据

        public bool Delete<TEntity>(long id, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            var entity = this.QueryID<TEntity>(id, trans);
            if (entity == null)
            {
                return false;
            }
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).is_deleted = true;
                ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).modified_user_id = this.UserID;
                return this.Update<TEntity>(entity, trans);
            }
            else
            {
                if (trans == null)
                    using (DbConnection conn = Connection)
                    {
                        return conn.Delete(entity, trans);
                    }
                else
                    return trans.Connection.Delete(entity, trans);
            }
        }
        public async Task<bool> DeleteAsync<TEntity>(long id, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            var entity = await this.QueryIDAsync<TEntity>(id, trans);
            if (entity == null)
            {
                return false;
            }
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).is_deleted = true;
                ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).modified_user_id = this.UserID;
                return await this.UpdateAsync<TEntity>(entity, trans);
            }
            else
            {
                if (trans == null)
                    using (DbConnection conn = Connection)
                    {
                        return await conn.DeleteAsync(entity, trans);
                    }
                else
                    return await trans.Connection.DeleteAsync(entity, trans);
            }
        }

        public bool Delete<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).is_deleted = true;
                ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).modified_user_id = this.UserID;
                return this.Update<TEntity>(entity, trans);
            }
            else
            {
                if (trans == null)
                    using (DbConnection conn = Connection)
                    {
                        return conn.Delete(entity, trans);
                    }
                else
                    return trans.Connection.Delete(entity, trans);
            }
        }
        public async Task<bool> DeleteAsync<TEntity>(TEntity entity, IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                ((IAuditEntity)entity).is_deleted = true;
                ((IAuditEntity)entity).modified_time = DateTime.Now;
                ((IAuditEntity)entity).modified_user_id = this.UserID;
                return await this.UpdateAsync<TEntity>(entity, trans);
            }
            else
            {
                if (trans == null)
                    using (DbConnection conn = Connection)
                    {
                        return await conn.DeleteAsync(entity, trans);
                    }
                else
                    return await trans.Connection.DeleteAsync(entity, trans);
            }
        }

        public bool Delete<TEntity>(IEnumerable<TEntity> entitys, IDbTransaction trans = null) where TEntity : IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                entitys.ToList().ForEach(entity =>
                {
                    ((IAuditEntity)entity).is_deleted = true;
                    ((IAuditEntity)entity).modified_time = DateTime.Now;
                    ((IAuditEntity)entity).modified_user_id = this.UserID;
                });
                return this.Update<TEntity>(entitys, trans);
            }
            else
            {
                if (trans == null)
                    using (DbConnection conn = Connection)
                    {
                        return conn.Delete(entitys, trans);
                    }
                else
                    return trans.Connection.Delete(entitys, trans);
            }
        }
        public async Task<bool> DeleteAsync<TEntity>(IEnumerable<TEntity> entitys, IDbTransaction trans = null) where TEntity : IEntityWithID
        {
            if (typeof(IAuditEntity).IsAssignableFrom(typeof(TEntity)))
            {
                entitys.ToList().ForEach(entity =>
                {
                    ((IAuditEntity)entity).is_deleted = true;
                    ((IAuditEntity)entity).modified_time = DateTime.Now;
                    ((IAuditEntity)entity).modified_user_id = this.UserID;
                });
                return await this.UpdateAsync<TEntity>(entitys, trans);
            }
            else
            {
                if (trans == null)
                    using (DbConnection conn = Connection)
                    {
                        return await conn.DeleteAsync(entitys, trans);
                    }
                else
                    return await trans.Connection.DeleteAsync(entitys, trans);
            }
        }
        public bool DeleteAll<TEntity>(IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return conn.DeleteAll<TEntity>(trans);
                }
            else
                return trans.Connection.DeleteAll<TEntity>(trans);
        }

        public async Task<bool> DeleteAllAsync<TEntity>(IDbTransaction trans = null) where TEntity : class, IEntityWithID
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return await conn.DeleteAllAsync<TEntity>(trans);
                }
            else
                return await trans.Connection.DeleteAllAsync<TEntity>(trans);
        }

        #endregion

        #region Dapper 查询数据

        public TReturn QueryID<TReturn>(object id, IDbTransaction trans = null) where TReturn : class, IEntityWithID
        {
            using (DbConnection conn = Connection)
            {
                return conn.Get<TReturn>(id, trans);
            }
        }

        public async Task<TReturn> QueryIDAsync<TReturn>(object id, IDbTransaction trans = null) where TReturn : class, IEntityWithID
        {
            using (DbConnection conn = Connection)
            {
                return await conn.GetAsync<TReturn>(id, trans);
            }
        }


        public IEnumerable<TReturn> QueryAll<TReturn>(IDbTransaction trans = null) where TReturn : class, IEntityWithID
        {
            using (DbConnection conn = Connection)
            {
                return conn.GetAll<TReturn>(trans);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAllAsync<TReturn>(IDbTransaction trans = null) where TReturn : class, IEntityWithID
        {
            using (DbConnection conn = Connection)
            {
                return await conn.GetAllAsync<TReturn>(trans);
            }
        }

        public TReturn QueryFirstOrDefault<TReturn>(string sql, object param = null)
        {
            using (DbConnection conn = Connection)
            {
                return conn.QueryFirstOrDefault<TReturn>(sql, param);
            }
        }

        public async Task<TReturn> QueryFirstOrDefaultAsync<TReturn>(string sql, object param = null)
        {
            using (DbConnection conn = Connection)
            {
                return await conn.QueryFirstOrDefaultAsync<TReturn>(sql, param);
            }
        }

        public TReturn QuerySingle<TReturn>(string sql, object param = null)
        {
            using (DbConnection conn = Connection)
            {
                return conn.QuerySingle<TReturn>(sql, param);
            }
        }

        public async Task<TReturn> QuerySingleAsync<TReturn>(string sql, object param = null)
        {
            using (DbConnection conn = Connection)
            {
                return await conn.QuerySingleAsync<TReturn>(sql, param);
            }
        }

        public IEnumerable<TReturn> Query<TReturn>(string sql, object param = null, IDbTransaction trans = null, CommandType? commandType = null)
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {

                    return conn.Query<TReturn>(sql, param, null, true, null, commandType);
                }
            else
                return trans.Connection.Query<TReturn>(sql, param, trans, true, null, commandType);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TReturn>(string sql, object param = null, IDbTransaction trans = null, CommandType? commandType = null)
        {
            if (trans == null)
                using (DbConnection conn = Connection)
                {
                    return await conn.QueryAsync<TReturn>(sql, param, null, null, commandType);
                }
            else
                return await trans.Connection.QueryAsync<TReturn>(sql, param, trans, null, commandType);
        }

        public Paged<TReturn> QueryLimit<TReturn>(string sql, int page, int pageSize, object param = null)
        {
            var partedSql = PagingHelper.SplitSql(sql);
            var rtv = new Paged<TReturn>();

            using (DbConnection conn = Connection)
            {
                if (pageSize == 0) pageSize = 10;
                if (page < 1) page = 1;
                sql = PagingHelper.PagingBuild(partedSql, sql, (page - 1) * pageSize, pageSize, DatabaseInfo.DbType);
                rtv.CurrentPage = page;
                rtv.PageSize = pageSize;
                rtv.TotalItems = -1;
                rtv.TotalPages = -1;
                rtv.Items = conn.Query<TReturn>(sql, param);
            }
            return rtv;
        }

        public async Task<Paged<TReturn>> QueryLimitAsync<TReturn>(string sql, int page, int pageSize, object param = null)
        {
            if (pageSize <= 0) pageSize = 10;
            var partedSql = PagingHelper.SplitSql(sql);
            var rtv = new Paged<TReturn>();
            using (DbConnection conn = Connection)
            {
                if (page < 1) page = 1;
                sql = PagingHelper.PagingBuild(partedSql, sql, (page - 1) * pageSize, pageSize, DatabaseInfo.DbType);
                rtv.CurrentPage = page;
                rtv.PageSize = pageSize;
                rtv.TotalItems = -1;
                rtv.TotalPages = -1;
                rtv.Items = await conn.QueryAsync<TReturn>(sql, param);
            }
            return rtv;
        }

        public Paged<TReturn> QueryPaged<TReturn>(string sql, int page, int pageSize, object param = null)
        {
            var partedSql = PagingHelper.SplitSql(sql);
            string countSql = PagingHelper.GetCountSql(partedSql);
            var rtv = new Paged<TReturn>();

            using (DbConnection conn = Connection)
            {
                var totalCount = conn.ExecuteScalar<long>(countSql, param);
                if (pageSize == 0) pageSize = 10;
                if (page > totalCount / pageSize)
                    page = (int)Math.Ceiling((double)totalCount / pageSize);
                if (page < 1) page = 1;

                sql = PagingHelper.PagingBuild(partedSql, sql, (page - 1) * pageSize, pageSize, DatabaseInfo.DbType);
                rtv.CurrentPage = page;
                rtv.PageSize = pageSize;
                rtv.TotalItems = totalCount;
                rtv.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
                rtv.Items = conn.Query<TReturn>(sql, param);
            }
            return rtv;
        }

        public async Task<Paged<TReturn>> QueryPagedAsync<TReturn>(string sql, int page, int pageSize, object param = null)
        {
            if (pageSize <= 0) pageSize = 10;
            var partedSql = PagingHelper.SplitSql(sql);
            string countSql = PagingHelper.GetCountSql(partedSql);
            var rtv = new Paged<TReturn>();
            using (DbConnection conn = Connection)
            {
                var totalCount = await conn.ExecuteScalarAsync<long>(countSql, param);
                if (page <= 1 || totalCount <= pageSize)
                {
                    page = 1;
                }
                else
                {
                    var maxPage = (int)Math.Ceiling((double)totalCount / pageSize);
                    if (page > maxPage)
                    {
                        page = maxPage;
                    }
                }

                sql = PagingHelper.PagingBuild(partedSql, sql, (page - 1) * pageSize, pageSize, DatabaseInfo.DbType);
                rtv.CurrentPage = page;
                rtv.PageSize = pageSize;
                rtv.TotalItems = totalCount;
                rtv.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
                rtv.Items = await conn.QueryAsync<TReturn>(sql, param);
            }
            return rtv;
        }

        #endregion


        /// <summary>
        /// 传入类型B的对象b，将b与a相同名称的值进行赋值给创建的a中
        /// </summary>
        /// <param name="source">类型为B的参数b</param>
        /// <returns>拷贝b中相同属性的值的a</returns>
        static T CopyFrom<T, S>(S source)
        {
            T t = Activator.CreateInstance<T>();
            Type sType = typeof(S);
            Type tType = typeof(T);
            foreach (PropertyInfo sp in sType.GetProperties())//获得类型的属性字段  
            {
                foreach (PropertyInfo ap in tType.GetProperties())
                {
                    if (ap.Name == sp.Name)//判断属性名是否相同  
                    {
                        ap.SetValue(t, sp.GetValue(source, null), null);//获得b对象属性的值复制给a对象的属性  
                    }
                }
            }
            return t;
        }
        /// <summary>
        /// 传入类型A的对象a,类型B的对象b，将b和a相同名称的值进行赋值给a
        /// </summary>
        /// <param name="context"></param>
        /// <param name="source"></param>
        static T CopyValueFrom<T, S>(S source, T context) where T : class where S : class
        {
            Type sType = typeof(S);
            Type tType = typeof(T);
            if (sType == tType)
            {
                return source as T;
            }
            foreach (PropertyInfo sp in sType.GetProperties())//获得类型的属性字段  
            {
                foreach (PropertyInfo ap in tType.GetProperties())
                {
                    if (ap.Name == sp.Name)//判断属性名是否相同  
                    {
                        var val = sp.GetValue(source, null);
                        if (val != null)
                        {
                            ap.SetValue(context, val, null);//获得b对象属性的值复制给a对象的属性  
                        }
                    }
                }
            }
            return context;
        }
    }

}
