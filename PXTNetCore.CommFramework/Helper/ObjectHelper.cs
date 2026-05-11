using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace PXTNetCore.CommFramework
{
    public static class ObjectHelper
    {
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
        static T CopyValueFrom<T, S>(S source, T context)
        {
            Type sType = typeof(S);
            Type tType = typeof(T);
            if(context == null)
            {
                context = Activator.CreateInstance<T>();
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
        /// <summary>
        /// 从另一个对象拷贝值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="S"></typeparam>
        /// <param name="context"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public static T CopyValueFrom<T, S>(this T context, S source)
        {
            return CopyValueFrom<T, S>(source, context);
        }
        /// <summary>
        /// 从另一个对象复制新对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="S"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static T CopyTo<S, T>(this S source)
        {
            return CopyFrom<T, S>(source);
        }
    }
}
