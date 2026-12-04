using FluentValidation;
namespace ProgramasFacpya.Api.Common;

public static class ValidationsExtensions
{
    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining <Program>();
        return services;
    }
}
