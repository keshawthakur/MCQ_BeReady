using Application.Data.Interfaces;
using Application.Data.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DI
{
    public static class ContainerExtensionRepository
    {
        public static void RegisterRepositories(this IServiceCollection services, IConfiguration config)
        {
            var dbConnectionString = config.GetConnectionString("DefaultConnection");
            if(string.IsNullOrWhiteSpace(dbConnectionString)) throw new Exception("Database connection string is not available.");

            services.AddTransient(typeof(IRepositoryConfiguration),option=>new RepositoryConfiguration(dbConnectionString));
        }
    }
}
