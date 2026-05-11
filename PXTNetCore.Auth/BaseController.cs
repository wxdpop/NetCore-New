using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Auth
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected UserTicketDTO CurrentUser;
        public BaseController()
        {
            CurrentUser = SecurityHelper.CurrentUser;
        }
    }
}
