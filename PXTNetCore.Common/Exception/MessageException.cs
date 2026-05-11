using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Common
{
    public class MessageException : Exception
    {
        public MessageException(string message, Exception ex = null) : base(message, ex)
        {
        }
    }
}
