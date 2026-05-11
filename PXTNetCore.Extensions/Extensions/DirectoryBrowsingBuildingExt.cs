using System;
using System.Collections.Generic;
using Hangfire;
using Hangfire.Annotations;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Dashboard;
using Hangfire.Server;
using Hangfire.States;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace PXTNetCore.Extensions
{
    public static class DirectoryBrowsingBuildingExt
    {
        public static IApplicationBuilder UseDirectoryBrowsingBuilding(this IApplicationBuilder app, string pathMatch , DashboardOptions options = null, JobStorage storage = null)
        {
            if (app == null)
            {
                throw new ArgumentNullException("app");
            }

            if (pathMatch == null)
            {
                throw new ArgumentNullException("pathMatch");
            }

            //HangfireServiceCollectionExtensions.ThrowIfNotConfigured(app.ApplicationServices);
            IServiceProvider applicationServices = app.ApplicationServices;
            storage = storage ?? applicationServices.GetRequiredService<JobStorage>();
            options = options ?? applicationServices.GetService<DashboardOptions>() ?? new DashboardOptions();
            options.TimeZoneResolver = options.TimeZoneResolver ?? applicationServices.GetService<ITimeZoneResolver>();
            RouteCollection routes = app.ApplicationServices.GetRequiredService<RouteCollection>();
            app.Map(new PathString(pathMatch), delegate (IApplicationBuilder x)
            {
                x.UseMiddleware<AspNetCoreDashboardMiddleware>(new object[3] { storage, options, routes });
            });
            return app;
        }
    }
}
