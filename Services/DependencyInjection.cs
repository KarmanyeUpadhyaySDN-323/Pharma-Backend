using Microsoft.Extensions.DependencyInjection;
using Services.IServices;
using Services.Managers;
using WebApi.Configuration.Validators;
using FluentValidation;
using Common.Models.Dtos.Pharma_RM;

namespace Services
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServicesDI(this IServiceCollection services)
        {
            // Register your services here
            // Example: service.AddScoped<IYourService, YourService>();

            services.AddScoped<IServiceManager, ServiceManager>();

            #region Pharma RM Dependecies
            // Add dependecies here
            services.AddScoped<IValidator<AuditorForCreationDto>, AuditorForCreationDtoValidator>();
            services.AddScoped<IValidator<AuditorForUpdateDto>, AuditorForUpdateDtoValidator>();
            
            #endregion


            return services;
        }
    }
}
