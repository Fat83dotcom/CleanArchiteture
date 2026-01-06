using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Application.Shared.Behavior;
using FluentValidation;
using MediatR;

namespace Application.Services;
 
public static class ServiceExtensions
{
    public static void ConfigurationApp(this IServiceCollection services)
    {
        services.AddAutoMapper(
            cfg => { }, Assembly.GetExecutingAssembly()
        );
        services.AddMediatR(
            cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly())
        );
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UpperResponse<,>));
    }
}