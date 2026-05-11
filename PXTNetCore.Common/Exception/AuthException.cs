using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Common
{
    public class AuthException : Exception
    {
        public AuthException(string message) : base(message)
        {

        }
    }

    public class AuthSupplantException : Exception
    {
        public AuthSupplantException(string message) : base(message)
        {

        }
    }

}
