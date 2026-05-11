using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;
using System.Web;

namespace PXTNetCore.CommFramework
{
    /// <summary>
    /// Execl帮助类
    /// </summary>
    public class ExcelHelper
    {
        private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        /// <summary>
        /// 导出Excel(List T)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="heads"></param>
        /// <param name="data"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public static Stream CreateExcel<T>(Dictionary<string, string> heads, List<T> data, string title)
        {
            var tmp = new List<ExcelColumn>();
            foreach (var item in heads)
            {
                tmp.Add(new ExcelColumn() { Name = item.Key, Key = item.Value });
            }

            var aaa = new ExcelHeader() { title = title, theads = tmp };
            return BuildExcel<T>(aaa, data);
        }

        /// <summary>
        /// 导出Excel(List dynamic)
        /// </summary>
        /// <param name="heads"></param>
        /// <param name="data"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public static Stream CreateExcel(Dictionary<string, string> heads, List<dynamic> data, string title)
        {
            var tmp = new List<ExcelColumn>();
            foreach (var item in heads)
            {
                tmp.Add(new ExcelColumn() { Name = item.Key, Key = item.Value });
            }

            var aaa = new ExcelHeader() { title = title, theads = tmp };
            return BuildExcel(aaa, data);
        }

        /// <summary>
        /// 生成Execl
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="theads"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Stream BuildExcel<T>(ExcelHeader theads, List<T> data, bool is2003 = false)
        {
            int begin_row_index;
            List<ExcelColumn> dataColList;
            IWorkbook workbook = null;
            if(is2003)
            {
                workbook = new HSSFWorkbook();
            }
            else
            {
                workbook = new XSSFWorkbook();
            }

            ISheet sheet = workbook.CreateSheet();
            BuildHead(theads, workbook, sheet, out begin_row_index, out dataColList);

            var ETree = VisitProperties<T>();
            //填充数据列
            for (var i = 0; i < data.Count; i++)
            {
                var row = sheet.CreateRow(begin_row_index + 1 + i);
                for (var j = 0; j < dataColList.Count; j++)
                {
                    Func<T, object> GetVal;
                    if (ETree.TryGetValue(dataColList[j].Key, out GetVal))
                    {
                        var cell = row.CreateCell(dataColList[j].ColIndex);
                        if (GetVal != null && data[i] != null)
                        {
                            try
                            {
                                var o = GetVal(data[i]);
                                cell.SetCellValue(o != null ? o.ToString() : string.Empty);
                            }
                            catch (Exception ex)
                            {
                                //LogHelper.Elk.Log("类：ExcelHelper，方法BuildExcel出错：" + ex.Message + ex.StackTrace);
                            }
                        }
                    }
                }
            }

            return WriteToStream(workbook);
        }
        /// <summary>
        /// 生成Execl(双工作薄)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="theads"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Stream BuildExcelForSheet2<T1,T2>(ExcelHeader theads1, List<T1> data1,ExcelHeader theads2, List<T2> data2, bool is2003 = false)
        {
            int begin_row_index;
            IWorkbook workbook = null;
            if (is2003)
            {
                workbook = new HSSFWorkbook();
            }
            else
            {
                workbook = new XSSFWorkbook();
            }
            #region Sheet1
            List<ExcelColumn> dataColList;
            ISheet sheet = workbook.CreateSheet(string.IsNullOrWhiteSpace(theads1.SheetName)? "sheet0" : theads1.SheetName);
            BuildHead(theads1, workbook, sheet, out begin_row_index, out dataColList);
            var ETree = VisitProperties<T1>();
            //填充数据列
            for (var i = 0; i < data1.Count; i++)
            {
                var row = sheet.CreateRow(begin_row_index + 1 + i);
                for (var j = 0; j < dataColList.Count; j++)
                {
                    Func<T1, object> GetVal;
                    if (ETree.TryGetValue(dataColList[j].Key, out GetVal))
                    {
                        var cell = row.CreateCell(dataColList[j].ColIndex);
                        if (GetVal != null && data1[i] != null)
                        {
                            try
                            {
                                var o = GetVal(data1[i]);
                                cell.SetCellValue(o != null ? o.ToString() : string.Empty);
                            }
                            catch (Exception ex)
                            {
                                //LogHelper.Elk.Log("类：ExcelHelper，方法BuildExcel出错：" + ex.Message + ex.StackTrace);
                            }
                        }
                    }
                }
            }
            #endregion
            #region Sheet2
            List<ExcelColumn> dataColList2;
            ISheet sheet2 = workbook.CreateSheet(string.IsNullOrWhiteSpace(theads2.SheetName) ? "sheet1" : theads2.SheetName);
            BuildHead(theads2, workbook, sheet2, out begin_row_index, out dataColList2);
            var ETree2 = VisitProperties<T2>();
            //填充数据列
            for (var i = 0; i < data2.Count; i++)
            {
                var row = sheet2.CreateRow(begin_row_index + 1 + i);
                for (var j = 0; j < dataColList2.Count; j++)
                {
                    Func<T2, object> GetVal;
                    if (ETree2.TryGetValue(dataColList2[j].Key, out GetVal))
                    {
                        var cell = row.CreateCell(dataColList2[j].ColIndex);
                        if (GetVal != null && data2[i] != null)
                        {
                            try
                            {
                                var o = GetVal(data2[i]);
                                cell.SetCellValue(o != null ? o.ToString() : string.Empty);
                            }
                            catch (Exception ex)
                            {
                                //LogHelper.Elk.Log("类：ExcelHelper，方法BuildExcel出错：" + ex.Message + ex.StackTrace);
                            }
                        }
                    }
                }
            }
            #endregion
            return WriteToStream(workbook);
        }
        /// <summary>
        /// 生成Execl
        /// </summary>
        /// <param name="theads"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Stream BuildExcel(ExcelHeader theads, List<dynamic> data, bool is2003 = false)
        {
            int begin_row_index;
            List<ExcelColumn> dataColList;
            IWorkbook workbook = null;
            if (is2003)
            {
                workbook = new HSSFWorkbook();
            }
            else
            {
                workbook = new XSSFWorkbook();
            }
            ISheet sheet = workbook.CreateSheet();

            //单元格居中
            ICellStyle cellStyleCenter = GetICellStyle(workbook);
            //单元格居中及百分比设置
            ICellStyle cellStyleNum = GetICellStyle(workbook);
            IDataFormat formatNum = workbook.CreateDataFormat();
            cellStyleNum.DataFormat = formatNum.GetFormat("0.00%");

            BuildHead(theads, workbook, sheet, out begin_row_index, out dataColList);
            //填充数据列
            for (var i = 0; i < data.Count; i++)
            {
                var row = sheet.CreateRow(begin_row_index + 2 + i);
                var obj = data[i] as IDictionary<String, Object>;
                for (var j = 0; j < dataColList.Count; j++)
                {
                    object val;
                    if (obj.TryGetValue(dataColList[j].Key, out val))
                    {
                        var cell = row.CreateCell(dataColList[j].ColIndex);
                        try
                        {
                            if (val != null)
                            {
                                double d = 0.00;
                                if (double.TryParse(val.ToString(), out d))
                                {
                                    // 小数
                                    cell.SetCellValue(d);
                                    cell.CellStyle = cellStyleCenter;
                                }
                                else if (val.ToString().IndexOf("%") > -1)
                                {

                                    // 百分比
                                    cell.SetCellValue(Convert.ToDouble(val.ToString().Substring(0, val.ToString().Length - 1)) / 100);
                                    cell.CellStyle = cellStyleNum;
                                }
                                else
                                {
                                    // 字符串
                                    cell.SetCellValue(val.ToString());
                                    cell.CellStyle = cellStyleCenter;
                                }
                            }
                        }
                        catch
                        {
                            cell.SetCellValue(val.ToString());
                            cell.CellStyle = cellStyleCenter;
                        }
                    }
                }
            }

            return WriteToStream(workbook);
        }

        /// <summary>
        /// 生成Execl
        /// </summary>
        /// <param name="theads"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Stream BuildExcel(ExcelHeader theads, List<Dictionary<string, string>> data, bool is2003 = false)
        {
            int begin_row_index;
            List<ExcelColumn> dataColList;
            IWorkbook workbook = null;
            if (is2003)
            {
                workbook = new HSSFWorkbook();
            }
            else
            {
                workbook = new XSSFWorkbook();
            }
            ISheet sheet = workbook.CreateSheet();

            //单元格居中
            ICellStyle cellStyleCenter = GetICellStyle(workbook);
            //单元格居中及百分比设置
            ICellStyle cellStyleNum = GetICellStyle(workbook);
            IDataFormat formatNum = workbook.CreateDataFormat();
            cellStyleNum.DataFormat = formatNum.GetFormat("0.00%");

            BuildHead(theads, workbook, sheet, out begin_row_index, out dataColList);
            //填充数据列
            for (var i = 0; i < data.Count; i++)
            {
                var row = sheet.CreateRow(begin_row_index + 2 + i);
                var obj = data[i];
                for (var j = 0; j < dataColList.Count; j++)
                {
                    string val;
                    if (obj.TryGetValue(dataColList[j].Key, out val))
                    {
                        var cell = row.CreateCell(dataColList[j].ColIndex);
                        try
                        {
                            if (val != null)
                            {
                                double d = 0.00;
                                if (double.TryParse(val.ToString(), out d))
                                {
                                    // 小数
                                    cell.SetCellValue(d);
                                    cell.CellStyle = cellStyleCenter;
                                }
                                else if (val.ToString().IndexOf("%") > -1)
                                {

                                    // 百分比
                                    cell.SetCellValue(Convert.ToDouble(val.ToString().Substring(0, val.ToString().Length - 1)) / 100);
                                    cell.CellStyle = cellStyleNum;
                                }
                                else
                                {
                                    // 字符串
                                    cell.SetCellValue(val.ToString());
                                    cell.CellStyle = cellStyleCenter;
                                }
                            }
                        }
                        catch
                        {
                            cell.SetCellValue(val.ToString());
                            cell.CellStyle = cellStyleCenter;
                        }
                    }
                }
            }

            return WriteToStream(workbook);
        }

        /// <summary>
        /// 转成stream
        /// </summary>
        /// <param name="workbook"></param>
        /// <returns></returns>
        private static Stream WriteToStream(IWorkbook workbook)
        {
            var ms = new NpoiMemoryStream();
            ms.AllowClose = false;
            workbook.Write(ms);
            ms.Seek(0, SeekOrigin.Begin);
            ms.AllowClose = true;
            return ms;
        }

        /// <summary>
        /// 创建有边框，居左对齐的单元格样式
        /// </summary>
        /// <param name="hssfworkbook"></param>
        /// <returns></returns>
        public static ICellStyle GetICellStyle(IWorkbook hssfworkbook)
        {
            ICellStyle cellstyle = hssfworkbook.CreateCellStyle();
            IFont font = hssfworkbook.CreateFont();
            font.FontHeightInPoints = 10;
            cellstyle.SetFont(font);
            cellstyle.Alignment = HorizontalAlignment.Center;
            cellstyle.VerticalAlignment = VerticalAlignment.Center;
            return cellstyle;
        }

        /// <summary>
        /// 创建表头
        /// </summary>
        /// <param name="heads"></param>
        /// <param name="workbook"></param>
        /// <param name="sheet"></param>
        /// <param name="begin_row_index"></param>
        /// <param name="dataColList"></param>
        public static void BuildHead(ExcelHeader heads, IWorkbook workbook, ISheet sheet, out int begin_row_index, out List<ExcelColumn> dataColList)
        {

            IRow row = sheet.CreateRow(0);
            //ICell cell = row.CreateCell(0);
            //cell.SetCellValue(heads.title);//首行插入标题

            //ICellStyle style = workbook.CreateCellStyle();
            //style.Alignment = HorizontalAlignment.Center;
            //style.VerticalAlignment = VerticalAlignment.Center;

            //IFont font = workbook.CreateFont();
            //font.Boldweight = short.MaxValue;
            //font.FontHeightInPoints = 15;
            //style.SetFont(font);
            //cell.CellStyle = style;

            //row.Height = 30 * 20;

            IFont fontcolorblue = workbook.CreateFont();
            fontcolorblue.Color = HSSFColor.Black.Index;
            fontcolorblue.FontName = "微软雅黑";
            fontcolorblue.FontHeightInPoints = 10;

            ICellStyle celStyle = workbook.CreateCellStyle();
            celStyle.VerticalAlignment = VerticalAlignment.Center;
            celStyle.Alignment = HorizontalAlignment.Center;

            //celStyle.FillForegroundColor = HSSFColor.BlueGrey.Index;//背景色
            //celStyle.FillPattern = FillPattern.SolidForeground;//全填充
            //celStyle.BorderDiagonalColor = 800;
            celStyle.SetFont(fontcolorblue);

            //celStyle.BorderBottom = BorderStyle.Thin;
            //celStyle.BorderLeft = BorderStyle.Thin;
            //celStyle.BorderRight = BorderStyle.Thin;
            //celStyle.BorderTop = BorderStyle.Thin;
            //边框颜色
            //celStyle.BottomBorderColor = HSSFColor.SeaGreen.Index;
            //celStyle.TopBorderColor = HSSFColor.SeaGreen.Index;
            //celStyle.LeftBorderColor = HSSFColor.SeaGreen.Index;
            //celStyle.RightBorderColor = HSSFColor.SeaGreen.Index;

            begin_row_index = 0;
            //if (!string.IsNullOrEmpty(heads.subTitle))
            //{
            //    ICellStyle sub_style = workbook.CreateCellStyle();
            //    sub_style.Alignment = HorizontalAlignment.Center;
            //    sub_style.VerticalAlignment = VerticalAlignment.Center;

            //    IFont sub_font = workbook.CreateFont();
            //    sub_font.FontHeightInPoints = 10;
            //    sub_style.SetFont(sub_font);

            //    begin_row_index = 2;
            //    row = sheet.CreateRow(1);
            //    cell = row.CreateCell(0);
            //    cell.SetCellValue(heads.subTitle);
            //    cell.CellStyle = sub_style;
            //    row.Height = 20 * 20;

            //}

            //row = sheet.CreateRow(begin_row_index);
            //IRow row_sub = sheet.CreateRow(begin_row_index + 1);


            dataColList = new List<ExcelColumn>();
            //填充表头
            int index = 0;
            foreach (var item in heads.theads)
            {
                item.ColIndex = index;
                if (item.MergeCol != null && item.MergeCol.Count > 0)
                {
                    //CreateHeadCol(row, item, celStyle, sheet);
                    //foreach (var sub in item.MergeCol)
                    //{
                    //    sub.ColIndex = index;
                    //    CreateHeadCol(row_sub, sub, celStyle, sheet);
                    //    index++;
                    //    dataColList.Add(sub);
                    //}
                    //var reg = new CellRangeAddress(begin_row_index, begin_row_index, item.ColIndex, item.ColIndex + item.MergeCol.Count - 1);
                    //sheet.AddMergedRegion(reg);
                }
                else
                {
                    CreateHeadCol(row, item, celStyle, sheet);
                    //if (heads.MergeRow > 0)
                    //{
                    //    var reg = new CellRangeAddress(begin_row_index, begin_row_index + heads.MergeRow, item.ColIndex, item.ColIndex);
                    //    sheet.AddMergedRegion(reg);
                    //}
                    dataColList.Add(item);
                    index++;
                }
            }


            //if (!string.IsNullOrEmpty(heads.subTitle))
            //{
            //    //合同副标题
            //    sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, dataColList.Count - 1));
            //}
            //合同主标题
            //sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dataColList.Count - 1));

        }

        /// <summary>
        /// 创建列头
        /// </summary>
        /// <param name="row"></param>
        /// <param name="item"></param>
        /// <param name="celStyle"></param>
        /// <param name="sheet"></param>
        public static void CreateHeadCol(IRow row, ExcelColumn item, ICellStyle celStyle, ISheet sheet)
        {
            var cell = row.CreateCell(item.ColIndex);
            cell.SetCellValue(item.Name);
            cell.CellStyle = celStyle;
            item.Width = item.Width > 0 ? item.Width : 60;
            sheet.SetColumnWidth(item.ColIndex, item.Width * 40);
        }

        /// <summary>
        /// 对未知类型的对象的属性进行递归访问  
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        static Dictionary<string, Func<T, object>> VisitProperties<T>()
        {
            var result = new Dictionary<string, Func<T, object>>();
            var type = typeof(T);
            foreach (var property in type.GetProperties())
            {
                var target = Expression.Parameter(typeof(object));
                var castTarget = Expression.Convert(target, typeof(T));
                var getPropertyValue = Expression.Property(castTarget, property);
                var castPropertyvalue = Expression.Convert(getPropertyValue, typeof(object));

                result[property.Name] = Expression.Lambda<Func<T, object>>(castPropertyvalue, target).Compile();
            }
            return result;
        }

        /// <summary>
        /// Excel某sheet中内容导入到DataTable中
        /// 区分xsl和xslx分别处理
        /// </summary>
        /// <param name="filePath">Excel文件路径,含文件全名</param>
        /// <param name="sheetName">此Excel中sheet名</param>
        /// <returns></returns>
        public static DataTable ExcelSheetImportToDataTable(string filePath, string sheetName)
        {
            DataTable dt = new DataTable();

            if (Path.GetExtension(filePath).ToLower() == ".xls".ToLower())
            {
                //.xls
                #region .xls文件处理:HSSFWorkbook
                var hssfworkbook = new HSSFWorkbook();
                try
                {
                    using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {

                        hssfworkbook = new HSSFWorkbook(file);
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("ExcelSheetImportToDataTable", e);
                }
                ISheet sheet = string.IsNullOrEmpty(sheetName) ? hssfworkbook.GetSheetAt(0) : hssfworkbook.GetSheet(sheetName);
                System.Collections.IEnumerator rows = sheet.GetRowEnumerator();
                HSSFRow headerRow = (HSSFRow)sheet.GetRow(0);

                //一行最后一个方格的编号 即总的列数 
                for (int j = 0; j < (sheet.GetRow(0).LastCellNum); j++)
                {
                    //SET EVERY COLUMN NAME
                    HSSFCell cell = (HSSFCell)headerRow.GetCell(j);

                    dt.Columns.Add(cell.ToString());
                }

                while (rows.MoveNext())
                {
                    IRow row = (HSSFRow)rows.Current;
                    DataRow dr = dt.NewRow();

                    if (row.RowNum == 0) continue;//The firt row is title,no need import

                    for (int i = 0; i < row.LastCellNum; i++)
                    {
                        if (i >= dt.Columns.Count)//cell count>column count,then break //每条记录的单元格数量不能大于表格栏位数量 20140213
                        {
                            break;
                        }

                        ICell cell = row.GetCell(i);

                        if ((i == 0) && (string.IsNullOrEmpty(cell.ToString()) == true))//每行第一个cell为空,break
                        {
                            break;
                        }

                        if (cell == null)
                        {
                            dr[i] = null;
                        }
                        else
                        {
                            if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                                dr[i] = cell.DateCellValue.ToString("yyyy/MM/dd");
                            else
                            {
                                dr[i] = cell.ToString();
                            }
                        }
                    }

                    dt.Rows.Add(dr);
                }
                #endregion
            }
            else
            {
                //.xlsx
                #region .xlsx文件处理:XSSFWorkbook
                var hssfworkbook = new XSSFWorkbook();
                try
                {
                    using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {

                        hssfworkbook = new XSSFWorkbook(file);
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("ExcelSheetImportToDataTable", e);
                }

                ISheet sheet = string.IsNullOrEmpty(sheetName) ? hssfworkbook.GetSheetAt(0) : hssfworkbook.GetSheet(sheetName);
                System.Collections.IEnumerator rows = sheet.GetRowEnumerator();
                XSSFRow headerRow = (XSSFRow)sheet.GetRow(0);
                
                //一行最后一个方格的编号 即总的列数 
                for (int j = 0; j < (sheet.GetRow(0).LastCellNum); j++)
                {
                    //SET EVERY COLUMN NAME
                    XSSFCell cell = (XSSFCell)headerRow.GetCell(j);
                    dt.Columns.Add(cell.ToString());
                }

                while (rows.MoveNext())
                {
                    IRow row = (XSSFRow)rows.Current;
                    DataRow dr = dt.NewRow();

                    if (row.RowNum == 0) continue;//The firt row is title,no need import

                    for (int i = 0; i < row.LastCellNum; i++)
                    {
                        if (i >= dt.Columns.Count)//cell count>column count,then break //每条记录的单元格数量不能大于表格栏位数量 20140213
                        {
                            break;
                        }

                        ICell cell = row.GetCell(i);
                        
                        if ((i == 0) && (string.IsNullOrEmpty(cell.ToString()) == true))//每行第一个cell为空,break
                        {
                            break;
                        }

                        if (cell == null)
                        {
                            dr[i] = null;
                        }
                        else
                        {
                            if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                                dr[i] = cell.DateCellValue.ToString("yyyy/MM/dd");
                            else
                            {
                                dr[i] = cell.ToString();
                            }
                        }
                        
                    }
                    dt.Rows.Add(dr);
                }
                #endregion
            }
            return dt;
        }

        /// <summary>
        /// 获取单元格值
        /// </summary>
        /// <param name="cell">单元格</param>
        /// <returns>object</returns>
        public static TType GetCellValue<TType>(ICell cell)
        {
            object value = default(TType);

            if (cell == null) return (TType)value;

            switch (cell.CellType)
            {
                case CellType.Formula:
                    try
                    {
                        value = cell.NumericCellValue;
                    }
                    catch
                    {
                        try
                        {
                            value = cell.StringCellValue;
                        }
                        catch (Exception)
                        {
                            value = string.Empty;
                        }
                    }
                    break;
                case CellType.String:
                    value = cell.StringCellValue;
                    break;
                case CellType.Numeric:
                    if (DateUtil.IsCellDateFormatted(cell))
                    {
                        value = cell.DateCellValue.ToShortDateString();
                    }
                    else
                    {
                        value = cell.NumericCellValue;
                    }
                    break;
                case CellType.Boolean:
                    value = cell.BooleanCellValue;
                    break;
                case CellType.Blank:
                    value = null;
                    break;
                default:
                    value = cell.ToString();
                    break;
            }

            try
            {
                if (typeof(TType) == typeof(string))
                {
                    if (value != null)
                        return (TType)((object)(string)(value));
                    else
                        return default(TType);
                }
                else
                {
                    return (TType)value;
                }
            }
            catch (Exception ex)
            {
                logger.Error("类出错：" + ex.Message + ex.StackTrace);
                return default(TType);
            }
        }

        /// <summary>
        /// 创建Cell
        /// </summary>
        /// <param name="row">Excel Row</param>
        /// <param name="cellIndex">Cell Index</param>
        /// <param name="cellValue">Cell Value</param>
        /// <param name="cellStyle">Cell Style</param>
        /// <param name="cellType">Cell value type</param>
        /// <returns>ICell</returns>
        public static ICell CreateCell(IRow row, int cellIndex, string cellValue, ICellStyle cellStyle,
            string cellType = null)
        {
            var cellValueType = "System.String";

            if (!string.IsNullOrEmpty(cellType))
            {
                cellValueType = cellType;
            }

            var cell = row.CreateCell(cellIndex);
            cell.CellStyle = cellStyle;
            SetCellValue(cell, cellValueType, cellValue);
            return cell;
        }

        /// <summary>
        /// 设置Cell的值
        /// </summary>
        /// <param name="cell">单元格</param>
        /// <param name="cellType">单元格类型</param>
        /// <param name="cellValue">值</param>
        public static void SetCellValue(ICell cell, string cellType, string cellValue)
        {
            switch (cellType)
            {
                case "System.String": //字符串类型
                    double result;
                    if (double.TryParse(cellValue, out result))
                        cell.SetCellValue(result);
                    else
                        cell.SetCellValue(cellValue);
                    break;
                case "System.DateTime": //日期类型
                    DateTime dateValue;
                    DateTime.TryParse(cellValue, out dateValue);
                    cell.SetCellValue(dateValue);
                    break;
                case "System.Boolean": //布尔型
                    var boolValue = false;
                    bool.TryParse(cellValue, out boolValue);
                    cell.SetCellValue(boolValue);
                    break;
                case "System.Int16": //整型
                case "System.Int32":
                case "System.Int64":
                case "System.Byte":
                    var intValue = 0;
                    int.TryParse(cellValue, out intValue);
                    cell.SetCellValue(intValue);
                    break;
                case "System.Decimal": //浮点型
                case "System.Double":
                    double doubleValue = 0;
                    double.TryParse(cellValue, out doubleValue);
                    cell.SetCellValue(doubleValue);
                    break;
                case "System.DBNull": //空值处理
                    cell.SetCellValue("");
                    break;
                default:
                    cell.SetCellValue("");
                    break;
            }
        }

        /// <summary>
        /// 设置字体样式
        /// </summary>
        /// <param name="workbook">电子表格</param>
        /// <param name="fontName">字体名称</param>
        /// <param name="fontSize">字体大小</param>
        /// <param name="bold">是否粗体</param>
        /// <returns></returns>
        public static IFont GetFont(HSSFWorkbook workbook, string fontName = "微软雅黑", short fontSize = 10, bool bold = false)
        {
            var font = workbook.CreateFont();
            font.FontName = fontName;
            font.FontHeightInPoints = fontSize;

            if (bold)
            {
                font.Boldweight = short.MaxValue;
            }

            return font;
        }

        /// <summary>
        /// 设置sheet标题样式
        /// </summary>
        /// <param name="workbook">电子表格</param>
        /// <returns></returns>
        public static ICellStyle GetSheetTitleStyle(HSSFWorkbook workbook)
        {
            var sheetTitleStyle = workbook.CreateCellStyle();
            var font = GetFont(workbook, "微软雅黑", 16, true);
            sheetTitleStyle.SetFont(font);
            sheetTitleStyle.Alignment = HorizontalAlignment.Center;
            sheetTitleStyle.VerticalAlignment = VerticalAlignment.Center;
            return sheetTitleStyle;
        }

        /// <summary>
        /// 设置标题单元格样式
        /// </summary>
        /// <param name="workbook">电子表格</param>
        /// <returns></returns>
        public static ICellStyle GetTitleCellStyle(HSSFWorkbook workbook)
        {
            var titleCellStyle = workbook.CreateCellStyle();
            titleCellStyle.VerticalAlignment = VerticalAlignment.Center;
            titleCellStyle.Alignment = HorizontalAlignment.Center;
            titleCellStyle.FillPattern = FillPattern.SolidForeground;
            titleCellStyle.FillForegroundColor = HSSFColor.LightYellow.Index;
            titleCellStyle.BorderBottom = BorderStyle.Thin;
            titleCellStyle.BorderLeft = BorderStyle.Thin;
            titleCellStyle.BorderRight = BorderStyle.Thin;
            titleCellStyle.BorderTop = BorderStyle.Thin;
            var font = GetFont(workbook, "微软雅黑", 11, true);
            titleCellStyle.SetFont(font);
            return titleCellStyle;
        }

        /// <summary>
        /// 设置数据单元格样式
        /// </summary>
        /// <param name="workbook">电子表格</param>
        /// <returns></returns>
        public static ICellStyle GetDataCellStyle(HSSFWorkbook workbook)
        {
            var dataCellStyle = workbook.CreateCellStyle();
            dataCellStyle.VerticalAlignment = VerticalAlignment.Center;
            dataCellStyle.Alignment = HorizontalAlignment.Left;
            dataCellStyle.BorderBottom = BorderStyle.Thin;
            dataCellStyle.BorderLeft = BorderStyle.Thin;
            dataCellStyle.BorderRight = BorderStyle.Thin;
            dataCellStyle.BorderTop = BorderStyle.Thin;
            dataCellStyle.WrapText = true;
            var font = ExcelHelper.GetFont(workbook);
            dataCellStyle.SetFont(font);
            return dataCellStyle;
        }
        #region Excel导出

        /// <summary>
        /// Excel导出
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="theads"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static HttpResponseMessage ExportExcel(string fileName, List<ExcelColumn> theads, List<dynamic> result)
        {
            try
            {
                var ms = ExcelHelper.BuildExcel(new ExcelHeader { title = fileName, theads = theads, MergeRow = 1 }, result);
                return ExportDown(fileName, ms);
            }
            catch (Exception ex)
            {
                //LogHelper.Elk.Log("ExportExcel：" + ex.Message + ex.StackTrace);
                return new HttpResponseMessage { StatusCode = HttpStatusCode.ExpectationFailed };
            }
        }

        /// <summary>
        /// Excel导出
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="theads"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static HttpResponseMessage ExportExcel<T>(string fileName, List<ExcelColumn> theads, List<T> result)
        {
            try
            {
                var ms = ExcelHelper.BuildExcel(new ExcelHeader { title = fileName, theads = theads, MergeRow = 1 }, result);
                return ExportDown(fileName, ms);
            }
            catch (Exception ex)
            {
                //LogHelper.Elk.Log("ExportExcel：" + ex.Message + ex.StackTrace);
                return new HttpResponseMessage { StatusCode = HttpStatusCode.ExpectationFailed };
            }
        }

        /// <summary>
        /// Excel导出
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="theads"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static HttpResponseMessage ExportExcel(string fileName, List<ExcelColumn> theads, List<Dictionary<string, string>> result)
        {
            try
            {
                var ms = ExcelHelper.BuildExcel(new ExcelHeader { title = fileName, theads = theads, MergeRow = 1 }, result);
                return ExportDown(fileName, ms);
            }
            catch (Exception ex)
            {
                //LogHelper.Elk.Log("ExportExcelDic：" + ex.Message + ex.StackTrace);
                return null;
            }
        }





        /// <summary>
        /// 导出下载
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="ms"></param>
        /// <returns></returns>
        private static HttpResponseMessage ExportDown(string fileName, Stream ms)
        {
            ms.Seek(0, SeekOrigin.Begin);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(ms) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = HttpUtility.UrlEncode(fileName + ".xlsx")
            };
            return response;
        }

        #endregion
    }

    /// <summary>
    /// Execl配置
    /// </summary>
    public class ExcelColumn
    {
        /// <summary>
        /// 列名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 列标识
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 第几列
        /// </summary>
        public int ColIndex { get; set; }

        /// <summary>
        /// 合并列
        /// </summary>
        public List<ExcelColumn> MergeCol { get; set; }


        /// <summary>
        /// 宽度
        /// </summary>
        public int Width { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ExcelHeader
    {
        /// <summary>
        /// 
        /// </summary>
        public List<ExcelColumn> theads { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int MergeRow { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string subTitle { get; set; }
        public string SheetName { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class NpoiMemoryStream : MemoryStream
    {
        /// <summary>
        /// 
        /// </summary>
        public NpoiMemoryStream()
        {
            AllowClose = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool AllowClose { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public override void Close()
        {
            if (AllowClose)
            {
                base.Close();
            }
        }
    }
}

