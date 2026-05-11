using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.DBUtility
{
    /// <summary>
    /// IEntityWithID
    /// </summary>
    public interface IEntityWithID
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        long id { get; set; }
    }
    /// <summary>
    /// IAuditEntity
    /// </summary>
    public interface IAuditEntity
    {
        /// <summary>
        /// 创建者ID
        /// </summary>
        string created_user_id { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        DateTime created_time { get; set; }
        /// <summary>
        /// 修改者ID
        /// </summary>
        string modified_user_id { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        DateTime modified_time { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        bool is_deleted { get; set; }
    }

    /// <summary>
    /// EntityWithIncreaseID
    /// </summary>
    public abstract class EntityWithID : IEntityWithID
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Key]
        public long id { get; set; }
    }
    public abstract class WithExplicitID : IEntityWithID
    {
        /// <summary>
        /// 
        /// </summary>
        [ExplicitKey]
        public long id { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public abstract class EntityWithExplicitID : WithExplicitID, IAuditEntity
    {
        /// <summary>
        /// 创建者ID
        /// </summary>
        public virtual string created_user_id { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public virtual DateTime created_time { get; set; }
        /// <summary>
        /// 修改者ID
        /// </summary>
        public virtual string modified_user_id { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public virtual DateTime modified_time { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        public virtual bool is_deleted { get; set; }
    }

    /// <summary>
    /// 主键ID自增
    /// </summary>
    public abstract class Entity : EntityWithID, IAuditEntity
    {
        /// <summary>
        /// 创建者ID
        /// </summary>
        public virtual string created_user_id { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public virtual DateTime created_time { get; set; }
        /// <summary>
        /// 修改者ID
        /// </summary>
        public virtual string modified_user_id { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public virtual DateTime modified_time { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        public virtual bool is_deleted { get; set; }
    }

}
