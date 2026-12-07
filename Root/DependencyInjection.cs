using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.DataBase;
using Data.IRepositories;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Root
{
    public static class DependencyInjection
    {
        public static void InjectDependencies(this IServiceCollection services, string connectionString) {

            #region // Databases injection

            services.AddDbContext<MyCarsDbContext>(opts => opts.UseSqlServer(connectionString, b => b.MigrationsAssembly("Data")));
            services.AddScoped<MyCarsDbContext>();

            #endregion


            // repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IVehiculeRepository, VehiculeRepository>();
            services.AddScoped<IInterventionRepository, InterventionRepository>();

            // services


        }
    }
}
