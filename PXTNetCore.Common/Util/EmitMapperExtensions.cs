using EmitMapper;
using EmitMapper.MappingConfiguration;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace PXTNetCore.Common
{

    public static class EmitMapperExtensions
    {
        /// <summary>
        /// 深拷贝
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T DeepClone<T>(this T obj) where T : class, new()
        {
            if (obj == null)
            {
                return default(T);
            }
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryFormatter formatter1 = new BinaryFormatter();
                formatter1.Serialize(stream, obj);
                stream.Position = 0L;
                return (T)formatter1.Deserialize(stream);
            }
        }

        /// <summary>
        /// 深拷贝ByEmit(性能好)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T DeepCloneByEmit<T>(this T obj) where T : class
        {
            if (obj == null)
            {
                return default(T);
            }
            try
            {
                return ObjectMapperManager.DefaultInstance.GetMapper<T, T>(new DefaultMapConfig().DeepMap()).Map(obj);
            }
            catch
            {
                return default(T);
            }
        }
        
       
        public static TResult MapTo<TSource, TResult>(this TSource source) where TSource : class, new() where TResult : class, new() =>
            ObjectMapperManager.DefaultInstance.GetMapper<TSource, TResult>().Map(source);

      
        public static TResult MapTo<TSource, TResult>(this TSource source, TResult result) where TSource : class, new() where TResult : class, new() =>
            ObjectMapperManager.DefaultInstance.GetMapper<TSource, TResult>().Map(source, result);

       
    }
}
