using FluentValidation;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Model.Basic.Validator;
using BhutanStay.Model.Trans.Model;
using Microsoft.Extensions.DependencyInjection;

namespace BhutanStay.Model;

public static class ModelExtensions
{
    public static void AddBhutanStayModel(this IServiceCollection services)
    {
        // Model
        services.AddTransient<Guest>();
        services.AddTransient<Owner>();
        services.AddTransient<Property>();
        services.AddTransient<PropertyAmenity>();
        services.AddTransient<PropertyType>();
        services.AddTransient<Room>();
        services.AddTransient<RoomAmenity>();
        services.AddTransient<RoomSeasonalPricing>();
        services.AddTransient<RoomType>();
        services.AddTransient<SeasonalPricing>();
        services.AddTransient<SystemSetting>();
        services.AddTransient<TokenData>();
        services.AddTransient<User>();
        services.AddTransient<UserTrans>();
        services.AddTransient<UserLogin>();
        services.AddTransient<UserRole>();

        // Validator
        services.AddTransient<IValidator<User>, UserValidator>();
        services.AddTransient<IValidator<PropertyType>, PropertyTypeValidator>();
    }
}