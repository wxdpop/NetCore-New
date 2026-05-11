
namespace PXTNetCore.Kingdee.DataEntity;
public partial class ErpQuery
{
    /// <summary>
    /// 表单Id
    /// </summary>
    public string FormId { get; set; }

    /// <summary>
    /// 字段(多字段用,隔开)
    /// </summary>
    public string FieldKeys { get; set; }

    /// <summary>
    /// 筛选表达式
    /// </summary>
    public string FilterString { get; set; }

    /// <summary>
    /// 排序规则(asc或desc)
    /// </summary>
    public string OrderString { get; set; }

    /// <summary>
    /// 返回总行数，整型（非必录）
    /// </summary>
    public int TopRowCount { get; set; } = 0;

    /// <summary>
    /// 开始行索引，整型（非必录）
    /// </summary>
    public int StartRow { get; set; } = 0;

    /// <summary>
    /// 最大行数，整型，不能超过2000（非必录）
    /// </summary>
    public int Limit { get; set; } = 0;
}
