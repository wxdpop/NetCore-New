using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PXTNetCore.DBUtility
{
    public class PagingRequest
    {
        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 当前页码
        /// </summary>
        public int Page { get; set; } = 1;
        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; } = 10;

    }
	public class Paged<T>
	{
		/// <summary>
		/// 当前页码
		/// </summary>
		public int CurrentPage { get; set; }
		/// <summary>
		/// 每页大小
		/// </summary>
		public int PageSize { get; set; }

		/// <summary>
		/// 总页数
		/// </summary>
		public int TotalPages { get; set; }

		/// <summary>
		/// 总记录数
		/// </summary>
		public long TotalItems { get; set; }

		/// <summary>
		/// 当前页记录列表
		/// </summary>
		public IEnumerable<T> Items { get; set; }
	}

	public struct PartedSql
	{
		public string Raw;
		/// <summary>
		/// select部分（包含top x或distinct等修饰语句），例如：distinct Id, name
		/// </summary>
		public string Select;

		/// <summary>
		/// body部分（包含from与orderBy之前的内容），例如：tabName where Id = 123
		/// </summary>
		public string Body;

		/// <summary>
		/// order by部分，例如：Id Asc
		/// </summary>
		public string OrderBy;
	}

	public class PagingHelper
	{
		private static readonly Regex _rexSelect = new Regex(@"^\s*SELECT\s+(.+?)\sFROM\s", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);
		private static readonly Regex _rexOrderBy = new Regex(@"\s+ORDER\s+BY\s+([^\s]+(?:\s+ASC|\s+DESC)?)\s*$", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

		/// <summary>
		/// 分割SQL
		/// </summary>
		public static PartedSql SplitSql(string sql)
		{
			var parts = new PartedSql { Raw = sql };

			// Extract the sql from "SELECT <whatever> FROM"
			var m = _rexSelect.Match(sql);
			if (!m.Success)
				throw new ArgumentException("Unable to parse SQL statement for select");
			parts.Select = m.Groups[1].Value;

			sql = sql.Substring(m.Length);
			m = _rexOrderBy.Match(sql);
			if (m.Success)
			{
				sql = sql.Substring(0, m.Index);
				parts.OrderBy = m.Groups[1].Value;
			}
			parts.Body = sql;

			return parts;
		}

		public static string GetCountSql(PartedSql sql)
		{
			return $"SELECT COUNT(*) FROM {sql.Body}";
		}

		public static string PagingBuild(PartedSql partedSql, object args, long skip, long take, DbType dbType= DbType.MySql)
		{
			var pageSql=string.Empty;
            if (dbType == DbType.MySql)
                pageSql = $"{partedSql.Raw} LIMIT {take} OFFSET {skip}";
            if (dbType == DbType.SqlServer)
                pageSql = $"{partedSql.Raw} OFFSET {skip} ROWS FETCH NEXT {take} ROWS ONLY";
            return pageSql;
		}
    }

}
