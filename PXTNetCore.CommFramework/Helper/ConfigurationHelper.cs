using Microsoft.Extensions.Configuration;
using System;

namespace PXTNetCore.CommFramework
{
    public class ConfigurationHelper
    {
        public static IConfiguration Configuration;
        public static void Config(IConfiguration configuration)
        {
            Configuration = configuration;
        }
    }
}
