using Hospital_Managment.Application;
using Hospital_Managment.Infrastructure;
namespace Hospital_Managment.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services)
        {
            services.AddApplicationDI();
                //.AddInfrastructureDI();
             
            return services;
        }
    }
}
