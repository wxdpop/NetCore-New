using EmitMapper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PXTNetCore.Common
{
    public static class EmitMapperCoreExtension
    {
        public static List<TDest> MapEnum<TFrom, TDest>(this IEnumerable<TFrom> objs)
        {
            if (objs == null) throw new ArgumentNullException(nameof(objs));
            var mapper = CreateMapper<TFrom, TDest>();

            return mapper.MapEnum(objs)
                .ToList();
        }

        private static ObjectsMapper<TFrom, TDest> CreateMapper<TFrom, TDest>()
        {
            return ObjectMapperManager.DefaultInstance.GetMapper<TFrom, TDest>();
        }
        public static TDest Map<TFrom, TDest>(this TFrom obj)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            var mapper = CreateMapper<TFrom, TDest>();

            return mapper.Map(obj);
        }
    }
}
