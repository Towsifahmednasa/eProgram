using EPROGRAM.BLL.Interfaces.ErrorLog;
using EPROGRAM.BLL.Services.ErrorLog;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL
{
    public static class DependencyInjectionBll
    {
        public static IServiceCollection AddBllLayer(this IServiceCollection services)
        {
            services.AddScoped<IErrorLogService, ErrorLogService>();

            return services;
        }
    }
}
