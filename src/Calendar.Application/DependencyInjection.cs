using Calendar.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Calendar.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, Services.AuthService>();
        services.AddScoped<IJwtTokenGenerator, Services.JwtTokenGenerator>();
        services.AddScoped<IEventService, Services.EventService>();
        services.AddScoped<ITimeZoneService, Services.TimeZoneService>();
        return services;
    }
}