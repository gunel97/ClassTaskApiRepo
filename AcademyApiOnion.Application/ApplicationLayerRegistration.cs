using AcademyApiOnion.Application.Dtos.AuthenticationDtos;
using AcademyApiOnion.Application.Mapping;
using AcademyApiOnion.Application.Services.Interfaces;
using AcademyApiOnion.Application.Services.Managers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Application
{
    public static class ApplicationLayerRegistration
    {
        public static IServiceCollection AddApplicationLayerDependencies
            (this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(x=>x.AddProfile<MappingProfile>());
            services.AddScoped(typeof(ICrudServiceAsync<,,,>), typeof(CrudManager<,,,>));
           
            services.AddScoped<IStudentService, StudentManager>();
            services.AddScoped<IImageService, ImageManager>();
            services.AddScoped<IAuthService, AuthManager>();
            services.AddScoped<ITeacherService, TeacherManager>();
            services.AddScoped<IGroupService, GroupManager>();
            
            services.Configure<JwtSettings>(options =>
            {
                options.Key = configuration.GetSection("JwtSettings").GetSection("Key").Value;
                options.Issuer = configuration.GetSection("JwtSettings").GetSection("Issuer").Value;
                options.Audience = configuration.GetSection("JwtSettings").GetSection("Audience").Value;
                if(int.TryParse(configuration.GetSection("JwtSettings").GetSection("DurationInMinutes").Value, out int duration))
                {
                    options.DurationInMinutes = duration;
                }
            });
           
            return services;
            
        }
    }
}
