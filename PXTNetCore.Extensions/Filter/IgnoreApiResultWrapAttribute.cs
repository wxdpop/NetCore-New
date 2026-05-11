using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Extensions
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class IgnoreApiResultWrapAttribute : Attribute
    {
    }
}
