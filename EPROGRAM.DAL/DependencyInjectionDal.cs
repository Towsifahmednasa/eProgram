using EPROGRAM.DAL.Repositories.ErrorLog;
using Microsoft.Extensions.DependencyInjection;


namespace EPROGRAM.DAL
{
    public static class DependencyInjectionDal
    {
        public static IServiceCollection AddDalLayer(this IServiceCollection services)
        {
           
            services.AddScoped<ErrorLogRepository>();

            return services;
        }
    }
}
