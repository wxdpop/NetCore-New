using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Common
{
    public class DbException : Exception
    {
        public DbException(string message) : base(message)
        {
        }
    }
}
