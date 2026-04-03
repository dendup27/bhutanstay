using BhutanStay.Persister.Persister;
using BhutanStay.Persister.TransPersister;
using Microsoft.Extensions.DependencyInjection;

namespace BhutanStay.Persister;

public static class ConfigurationExtensions
{
    /// <summary>
    /// Add the services for BhutanStay.Persister that use SQL Client
    /// </summary>
    /// <param name="services"></param>
    public static void AddBhutanStayBusinessPersister(this IServiceCollection services)
    {
        #region Persister

        services.AddTransient<GuestPersister, GuestPersister>();
        services.AddTransient<BookingPersister, BookingPersister>();
        services.AddTransient<BookingTransPersister, BookingTransPersister>();
        
        services.AddTransient<OwnerPersister, OwnerPersister>();
        services.AddTransient<PropertyAmenityPersister, PropertyAmenityPersister>();
        services.AddTransient<PropertyPersister, PropertyPersister>();
        services.AddTransient<PropertyTypePersister, PropertyTypePersister>();
        services.AddTransient<RoomAmenityPersister, RoomAmenityPersister>();
        services.AddTransient<RoomPersister, RoomPersister>();
        services.AddTransient<RoomSeasonalPricingPersister, RoomSeasonalPricingPersister>();
        services.AddTransient<RoomTypePersister, RoomTypePersister>();
        services.AddTransient<SeasonalPricingPersister, SeasonalPricingPersister>();
        services.AddTransient<SystemSettingPersister, SystemSettingPersister>();
        services.AddTransient<UserPersister, UserPersister>();
        services.AddTransient<UserTransPersister, UserTransPersister>();
        services.AddTransient<UserRolePersister, UserRolePersister>();
        services.AddTransient<RefreshTokenPersister, RefreshTokenPersister>();

        #endregion
    }
}