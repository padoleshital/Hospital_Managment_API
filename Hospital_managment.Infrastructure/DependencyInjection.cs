using Hospital_Managment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Managment.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Server=LAPTOP-INKR4433\\SQLEXPRESS;Database=Hospital_Managment;Trusted_Connection=True;TrustServerCertificate=true;MultiActiveResultSets=true");
            });
           return services;
        }
    }
}
