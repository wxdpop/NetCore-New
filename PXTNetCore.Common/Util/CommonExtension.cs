using Newtonsoft.Json;
using PXTNetCore.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace PXTNetCore.Common
{
    public static class CommonExtension
    {
        /// <summary>
        /// 对象转换为字典
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static Dictionary<string, string> ToDictionary<T>(this T t)
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();

            Type type = t.GetType();
            PropertyInfo[] pinfos = type.GetProperties();
            foreach (PropertyInfo p in pinfos)
            {
                var value = p.GetValue(t, null);
                dic.Add(p.Name, value != null ? value.ToString() : string.Empty);
            }

            return dic;
        }

        public static List<long> ArrayToList(this string[] array)
        {
            List<long> list = new List<long>();
            foreach (var str in array)
            {
                list.Add(CommonUtil.ToInt(str, 0));
            }
            return list;
        }


        public static bool IsNull(this object @this)
        {
            return @this == null;
        }

        /// <summary>
        /// 自定义列去重
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <typeparam name="TKey"></typeparam>
        /// <param name="source"></param>
        /// <param name="keySelector"></param>
        /// <returns></returns>
        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }

        /// <summary>
        /// 判断当前传入参数贴了标签的属性是否为空
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model"></param>
        /// <returns>返回True 则表示验证不通过</returns>
        public static bool CheckNoneProperties(this object model)
        {
            Type type = model.GetType(); // 获取对象对应的类， 对应的类型
            PropertyInfo[] prop = type.GetProperties(BindingFlags.Public | BindingFlags.Instance); // 获取当前type公共属性
            foreach (PropertyInfo p in prop)
            {
                var attr = p.GetCustomAttributes();
                if (attr.Any(c => c is CheckNoneAttribute))
                {
                    MethodInfo m = p.GetGetMethod();
                    //判断当前值是否等于default 
                    if (m.Invoke(model, new object[] { }) == null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 序列化对象 按照CamelCase规则
        /// </summary>
        public static string Serialize(this object @this)
        {
            if (@this == null)
                return string.Empty;

            return JsonConvert.SerializeObject(@this, new JsonSerializerSettings()
            {
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
                DateFormatString = "yyyy-MM-dd HH:mm:ss.fffff"
            });
        }

    }
}
