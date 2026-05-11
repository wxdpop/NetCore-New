using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using Yitter.IdGenerator;

namespace PXTNetCore.DBUtility
{
	public enum DbType
	{
		SqlServer,
		MySql
	}

	class DBInfo
	{
		public DBInfo(DbType dbType, string connectionString)
		{
			this.DbType = dbType;
			this.ConnectionString = connectionString;
		}

		public DbType DbType { get; private set; }
		public string ConnectionString { get; private set; }
	}

	public class DBFactory
	{
		private static Dictionary<string, DBInfo> DatabaseList { get; set; } = new Dictionary<string, DBInfo>();

		public static void AddDataBase(string dbName, DbType dbType, string connectionString)
		{
            //var options = new IdGeneratorOptions(1);
            // options.WorkerIdBitLength = 10; // 默认值6，限定 WorkerId 最大值为2^6-1，即默认最多支持64个节点。
            // options.SeqBitLength = 6; // 默认值6，限制每毫秒生成的ID个数。若生成速度超过5万个/秒，建议加大 SeqBitLength 到 10。
            // options.BaseTime = Your_Base_Time; // 如果要兼容老系统的雪花算法，此处应设置为老系统的BaseTime。
            YitIdHelper.SetIdGenerator(new IdGeneratorOptions(1));
            if (DatabaseList.ContainsKey(dbName))
				DatabaseList.Remove(dbName);
			DatabaseList.Add(dbName, new DBInfo(dbType, connectionString));
		}

		public static DapperDB CreateDapperDB(string dbName)
		{
			if (DatabaseList.ContainsKey(dbName))
				return new DapperDB(dbName, DatabaseList[dbName]);
			return null;
		}

		internal static DbConnection CreateDbConnection(DbType dbType, string connectionString)
		{
            DbConnection connection = null;
			if (dbType == DbType.MySql)
				connection = new MySqlConnection(connectionString);
            if (dbType == DbType.SqlServer)
                connection = new SqlConnection(connectionString);
            connection.Open();
			return connection;
		}
	}
}
