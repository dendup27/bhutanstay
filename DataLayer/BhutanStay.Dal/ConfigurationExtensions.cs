using BhutanStay.Dal.Dal;
using BhutanStay.IDal.Dal;
using Microsoft.Extensions.DependencyInjection;

namespace BhutanStay.Dal;

public static class ConfigurationExtensions
{
    public static void AddBhutanStayDal(this IServiceCollection services)
    {
        services.AddTransient<IGuestDal, GuestDal>();
        services.AddTransient<IBookingDal, BookingDal>();
        
        services.AddTransient<IOwnerDal, OwnerDal>();
        services.AddTransient<IPropertyAmenityDal, PropertyAmenityDal>();
        services.AddTransient<IPropertyDal, PropertyDal>();
        services.AddTransient<IPropertyTypeDal, PropertyTypeDal>();
        services.AddTransient<IRoomAmenityDal, RoomAmenityDal>();
        services.AddTransient<IRoomDal, RoomDal>();
        services.AddTransient<IRoomSeasonalPricingDal, RoomSeasonalPricingDal>();
        services.AddTransient<IRoomTypeDal, RoomTypeDal>();
        services.AddTransient<ISeasonalPricingDal, SeasonalPricingDal>();
        services.AddTransient<ISystemSettingDal, SystemSettingDal>();
        services.AddTransient<IUserDal, UserDal>();
        services.AddTransient<IUserRoleDal, UserRoleDal>();
        services.AddTransient<IRefreshTokenDal, RefreshTokenDal>();
    }
}