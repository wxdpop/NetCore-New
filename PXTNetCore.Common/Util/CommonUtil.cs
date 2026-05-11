using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Diagnostics;

namespace PXTNetCore.Common
{
    /// <summary>
    /// Description of CommonUtil.
    /// </summary>
    public static class CommonUtil
    {
        public static object _lock = new object();

        #region Stopwatch计时器
        /// <summary>
        /// 计时器开始
        /// </summary>
        /// <returns></returns>
        public static Stopwatch TimerStart()
        {
            Stopwatch watch = new Stopwatch();
            watch.Reset();
            watch.Start();
            return watch;
        }
        /// <summary>
        /// 计时器结束
        /// </summary>
        /// <param name="watch">Stopwatch</param>
        /// <returns></returns>
        public static string TimerEnd(Stopwatch watch)
        {
            watch.Stop();
            double costtime = watch.ElapsedMilliseconds;
            return costtime.ToString();
        }
        #endregion

        #region 删除数组中的重复项
        /// <summary>
        /// 删除数组中的重复项
        /// </summary>
        /// <param name="values">重复值</param>
        /// <returns></returns>
        public static string[] RemoveDup(string[] values)
        {
            List<string> list = new List<string>();
            for (int i = 0; i < values.Length; i++)//遍历数组成员
            {
                if (!list.Contains(values[i]))
                {
                    list.Add(values[i]);
                };
            }
            return list.ToArray();
        }
        #endregion

        #region 自动生成日期编号
        /// <summary>
        /// 自动生成编号  201008251145409865
        /// </summary>
        /// <returns></returns>
        public static string CreateNo()
        {
            Random random = new Random();
            string strRandom = random.Next(1000, 10000).ToString(); //生成编号 
            string code = DateTime.Now.ToString("yyyyMMddHHmmss") + strRandom;//形如
            return code;
        }
        #endregion

        #region 生成0-9随机数
        /// <summary>
        /// 生成0-9随机数
        /// </summary>
        /// <param name="codeNum">生成长度</param>
        /// <returns></returns>
        public static string RndNum(int codeNum)
        {
            StringBuilder sb = new StringBuilder(codeNum);
            Random rand = new Random();
            for (int i = 1; i < codeNum + 1; i++)
            {
                int t = rand.Next(9);
                sb.AppendFormat("{0}", t);
            }
            return sb.ToString();

        }
        #endregion

        #region 删除最后一个字符之后的字符
        /// <summary>
        /// 删除最后结尾的一个逗号
        /// </summary>
        /// <param name="str">字串</param>
        /// <returns></returns>
        public static string DelLastComma(string str)
        {
            return str.Substring(0, str.LastIndexOf(","));
        }
        /// <summary>
        /// 删除最后结尾的指定字符后的字符
        /// </summary>
        /// <param name="str">字串</param>
        /// <param name="strchar">指定的字符</param>
        /// <returns></returns>
        public static string DelLastChar(string str, string strchar)
        {
            return str.Substring(0, str.LastIndexOf(strchar));
        }
        /// <summary>
        /// 删除最后结尾的长度
        /// </summary>
        /// <param name="str">字串</param>
        /// <param name="Length">删除长度</param>
        /// <returns></returns>
        public static string DelLastLength(string str, int Length)
        {
            if (string.IsNullOrEmpty(str))
                return "";
            str = str.Substring(0, str.Length - Length);
            return str;
        }
        #endregion
        /// <summary>
        /// base64
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static string EncryptBase64(string source)
        {
            byte[] bytes = Encoding.Default.GetBytes(source);
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// 取DataRow列值
        /// </summary>
        /// <param name="values">行</param>
        /// <param name="key">字段</param>
        /// <returns>值</returns>
        public static object GetValue(DataRow values, string key)
        {
            if (!values.IsNull(key))
            {
                return values[key];
            }

            return null;
        }

        /// <summary>
        /// 把父类转为子类
        /// Create by long.j
        /// </summary>
        /// <typeparam name="P">需要复制的对象类型</typeparam>
        /// <typeparam name="T">需要赋值的对象类型</typeparam>
        /// <param name="c">需要复制的对象</param>
        /// <returns>需要赋值的对象</returns>
        public static T PClassToExt<P, T>(P c)
            where P : new()
            where T : new()
        {
            return PClassToExt(c, new T());
        }

        /// <summary>
        /// 把父类转为子类
        /// Create by long.j
        /// </summary>
        /// <typeparam name="P">需要复制的对象类型</typeparam>
        /// <typeparam name="T">需要赋值的对象类型</typeparam>
        /// <param name="c">需要复制的对象</param>
        /// <param name="result">需要赋值的对象（需要复制的对象中不存在的属性不会被覆盖）</param>
        /// <returns>需要赋值的对象</returns>
        public static T PClassToExt<P, T>(P c, T result)
            where P : new()
            where T : new()
        {
            if (c == null)
                return default(T);

            Type retP = typeof(P);
            Type retT = typeof(T);

            //retT所有公共属性名用于后面判断是否存在
            List<string> dicC = retT.GetProperties().Select(t => t.Name).ToList();

            var ps = retP.GetProperties();
            foreach (PropertyInfo p in ps)
            {
                if (dicC.Exists(o => o == p.Name))
                {
                    var newp = retT.GetProperty(p.Name);
                    if (newp.CanWrite)
                        newp.SetValue(result, p.GetValue(c, null), null);
                }
            }

            return result;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static uint ToUInt(object o)
        {
            return ToUInt(o, 0u);
        }

        /// <summary>
        /// 转换为sbyte类型
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static sbyte ToSByte(object o)
        {
            return ToSByte(o, 0);
        }

        /// <summary>
        /// 转换为sbyte类型，出错后返回默认值
        /// </summary>
        /// <param name="o"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static sbyte ToSByte(object o, uint defaultValue)
        {
            if (o == null || o == DBNull.Value)
            {
                return (sbyte)defaultValue;
            }
            sbyte result;
            if (!sbyte.TryParse(o.ToString(), out result))
            {
                result = (sbyte)defaultValue;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="o"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static uint ToUInt(object o, uint defaultValue)
        {
            if (o == null || o == DBNull.Value)
            {
                return defaultValue;
            }
            uint result;
            if (!uint.TryParse(o.ToString(), out result))
            {
                result = defaultValue;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="o"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static long ToLong(object o, long defaultValue)
        {
            if (o == null || o == DBNull.Value)
            {
                return defaultValue;
            }
            long result;
            if (!long.TryParse(o.ToString(), out result))
            {
                result = defaultValue;
            }
            return result;
        }

        /// <summary>
        /// 获取中文字符串的首字母
        /// </summary>
        /// <param name="strText"></param>
        /// <returns></returns>
        public static string GetChineseSpell(string strText)
        {
            int len = strText.Length;
            string myStr = "";
            for (int i = 0; i < len; i++)
            {
                myStr += GetSpell(strText.Substring(i, 1));
            }
            return myStr;
        }

        /// <summary>
        /// 获取单个中文的首字母
        /// </summary>
        /// <param name="cnChar"></param>
        /// <returns></returns>
        private static string GetSpell(string cnChar)
        {
            byte[] arrCn = Encoding.Default.GetBytes(cnChar);
            if (arrCn.Length > 1)
            {
                int area = arrCn[0];
                int pos = arrCn[1];
                int code = (area << 8) + pos;
                int[] areacode = { 45217, 45253, 45761, 46318, 46826, 47010, 47297, 47614, 48119, 48119, 49062, 49324, 49896, 50371, 50614, 50622, 50906, 51387, 51446, 52218, 52698, 52698, 52698, 52980, 53689, 54481 };

                for (int i = 0; i < 26; i++)
                {
                    int max = 55290;
                    if (i != 25)
                    {
                        max = areacode[i + 1];
                    }
                    if (areacode[i] <= code && code < max)
                    {
                        return Encoding.Default.GetString(new[] { (byte)(65 + i) });
                    }
                }
                return string.Empty;
            }
            if (arrCn[0] >= 97 && arrCn[0] <= 122)
            {
                return Encoding.Default.GetString(new[] { (byte)(arrCn[0] - 32) });
            }
            return cnChar;
        }

        /// <summary>  
        /// 根据GUID获取19位的唯一数字序列  
        /// </summary>  
        /// <returns></returns>  
        public static long GuidToLongID()
        {
            byte[] buffer = Guid.NewGuid().ToByteArray();
            return BitConverter.ToInt64(buffer, 0);
        }

        /// <summary>
        /// 转换成DateTime
        /// </summary>
        /// <param name="value">待转换对象</param>
        /// <param name="defValue">失败后默认值</param>
        /// <returns>DateTime类型值</returns>
        public static DateTime ToDateTime(object value, DateTime defValue)
        {
            if (value == null || Convert.IsDBNull(value))
            {
                return defValue;
            }

            if (value is Dictionary<string, object>)
            {
                Dictionary<string, object> temp = value as Dictionary<string, object>;
                return new DateTime((int)temp["Year"], (int)temp["Month"], (int)temp["Day"],
                    (int)temp["Hour"], (int)temp["Minute"], (int)temp["Second"], (int)temp["Millisecond"]);
            }

            DateTime def = DateTime.MinValue;
            return DateTime.TryParse(value.ToString(), out def) ? def : defValue;
        }

        /// <summary>
        /// 转换成int类型
        /// </summary>
        /// <param name="obj">待转换对象</param>
        /// <returns>int类型值</returns>
        public static int ToInt(object obj)
        {
            return ToInt(obj, int.MinValue);
        }

        /// <summary>
        /// 转换成int类型
        /// </summary>
        /// <param name="value">待转换对象</param>
        /// <param name="defValue">默认值</param>
        /// <returns>int类型值</returns>
        public static int ToInt(object value, int defValue)
        {
            if (value == null || Convert.IsDBNull(value))
            {
                return defValue;
            }

            int def = 0;
            if (value is decimal)
            {
                return (int)((decimal)value);
            }
            if (value is float)
            {
                return (int)((float)value);
            }
            return int.TryParse(value.ToString(), out def) ? def : defValue;
        }

        /// <summary>
        /// 转换成decimal
        /// </summary>
        /// <param name="value">待转换对象</param>
        /// <returns>返回decimal，失败返回0</returns>
        public static decimal ToDecimal(object value)
        {
            return ToDecimal(value, 0.00m);
        }
        /// <summary>
        /// 转换成decimal
        /// </summary>
        /// <param name="value">待转换对象</param>
        /// <param name="defValue">失败后默认值</param>
        /// <returns>decimal类型值</returns>
        public static decimal ToDecimal(object value, decimal defValue)
        {
            if (value == null || Convert.IsDBNull(value))
            {
                return defValue;
            }

            decimal def = 0.00m;
            return decimal.TryParse(value.ToString(), out def) ? def : defValue;
        }


        /// <summary>
        /// 四舍五入
        /// </summary>
        /// <param name="d"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public static decimal Round(decimal d, int s = 2)
        {
            return Math.Round(d, s, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 格式化字符串给前端
        /// </summary>
        /// <param name="sourceStr"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static String FormatMobileStr(string sourceStr, String separator = "*")
        {
            if (String.IsNullOrWhiteSpace(sourceStr)) return String.Empty;

            if (sourceStr.Length != 11)
            {
                return sourceStr;
            }

            var charList = sourceStr.ToArray();
            var result = String.Empty;
            var nIdnex = 0;
            foreach (var c in charList)
            {
                if (nIdnex > 3 && nIdnex < 9)
                {
                    result += separator;
                }
                else
                {
                    result += c;
                }
                nIdnex++;
            }

            return result;
        }

        /// <summary>  
        /// 获取时间戳  
        /// </summary>  
        /// <returns></returns>  
        public static string GetTimeStamp()
        {
            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }


        /// <summary>
        /// 时间戳转换日期类型(默认秒级别)，false为 毫秒
        /// </summary>
        /// <param name="ts"></param>
        /// <param name="isSecond"></param>
        /// <returns></returns>
        public static DateTime GetDateByTimeStamp(long ts, bool isSecond = true)
        {
            var start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            if (isSecond)
            {
                return start.AddSeconds(ts).AddHours(8);
            }
            else
            {
                return start.AddMilliseconds(ts).AddHours(8);
            }

        }


        /// <summary>
        /// 输出金额格式
        /// </summary>
        /// <param name="src"></param>
        /// <returns></returns>
        public static string DecimalFormat(decimal src)
        {
            return string.Format("{0:F2}", src);
        }

        /// <summary>
        /// 输出数量格式(小数后面的零自动舍去)
        /// </summary>
        /// <param name="src"></param>
        /// <returns></returns>
        public static string NumFormat(decimal src)
        {
            var temp = src.ToString();
            if (temp.Contains("."))
            {
                return src.ToString().TrimEnd('0').TrimEnd('.');
            }
            else
            {
                return temp;
            }
        }

        /// <summary>
        /// 隐藏手机号中间四位
        /// </summary>
        /// <param name="phone"></param>
        /// <returns></returns>
        public static string HideMoblie(string phone)
        {
            if (phone.Length >= 7)
            {
                return phone.Substring(0, 3) + "****" + phone.Substring(7);
            }
            else
            {
                return phone;
            }
        }


        /// <summary>
        /// 输出金额格式
        /// </summary>
        /// <param name="src"></param>
        /// <returns></returns>
        public static string AccountFormat(decimal src, int len = 2)
        {
            if (len == 2)
            {
                return string.Format("{0:N2}", src);
            }

            return string.Format("{0:N4}", src);
        }

        /// <summary>
        /// 输出金额格式
        /// </summary>
        /// <param name="src"></param>
        /// <returns></returns>
        public static string DecimalFormatCutDot(decimal src)
        {
            if (src == Math.Truncate(src))
            {
                return string.Format("{0:F0}", src);
            }
            else if (src * 10 == Math.Truncate(src * 10))
            {
                return string.Format("{0:F1}", src);
            }
            return string.Format("{0:F2}", src);
        }


        /// <summary>
        /// 补零
        /// </summary>
        /// <param name="str">要补零的字符串</param>
        /// <param name="zeroLength">零的长度</param>
        /// <param name="lr">1：左补零，2：右补零</param>
        /// <returns>补零后的字符串</returns>
        public static string ToFixedZero(this string str, int zeroLength, int lr = 1)
        {
            if (lr == 1)
            {
                return str.PadLeft(zeroLength, '0');
            }
            else
            {
                return str.PadRight(zeroLength, '0');
            }
        }


        /// <summary>
        /// 判断是否为数字
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool IsNumber(string s)
        {
            if (!string.IsNullOrWhiteSpace(s))
            {
                foreach (var str in s.ToArray())
                {
                    if (!Char.IsNumber(str))
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }



        /// <summary>
        /// 过滤特殊字符
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string FilterSpecialChar(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (Char c in s.ToCharArray())
            {
                if ((c >= '0' && c <= '9')
                    || (c >= 'a' && c <= 'z')
                    || (c >= 'A' && c <= 'Z')
                    )
                {
                    sb.Append(c.ToString());
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// 获取随机数
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public static string GetRandom(string prefix, string id)
        {
            lock (_lock)
            {
                Random ran = new Random();
                return DateTime.Now.ToString("yyyyMMddHHmmssfff") +
                    ran.Next(1000, 9999).ToString().PadLeft(4, '0') + prefix + id;
            }
        }


        public static SortedDictionary<string, string> GetClassProperty<T>(T t) where T : new()
        {
            Type type = t.GetType();
            PropertyInfo[] pinfos = type.GetProperties();

            SortedDictionary<string, string> attrSD = new SortedDictionary<string, string>();
            foreach (PropertyInfo p in pinfos)
            {
                object vobj = p.GetValue(t, null);
                string v = vobj == null ? string.Empty : vobj.ToString();
                attrSD.Add(p.Name, v);
            }
            return attrSD;
        }
         

    }

}
