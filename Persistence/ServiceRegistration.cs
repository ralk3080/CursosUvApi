using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddPersistenceServices(
    this IServiceCollection services,
    IConfiguration configuration
    )
        {

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")
            ));


            services.AddScoped<IUnitOfWork, UnitOfWork>();

            //services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            //services.AddScoped<ICategoryRepository, CategoriaRepository>();
            //services.AddScoped<IInstructorRepository, InstructorRepository>();

            return services;
        }
    }
}
