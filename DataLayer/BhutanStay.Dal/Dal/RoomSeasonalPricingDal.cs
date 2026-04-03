using System.Reflection;
using BhutanStay.Db.Context;
using BhutanStay.Db.Entities;
using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.IDal.Exceptions;
using BhutanStay.Utility.Logging.Logger;
using Microsoft.EntityFrameworkCore;

namespace BhutanStay.Dal.Dal;

[Serializable]
public class RoomSeasonalPricingDal(BhutanStayDbContext context) : IRoomSeasonalPricingDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(RoomSeasonalPricingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newSeasonalPricing = new RoomSeasonalPricing
        {
            SeasonalPricingId = data.SeasonalPricingId,
            RoomId = data.RoomId,
            Price = data.Price,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.RoomSeasonalPricing.Add(newSeasonalPricing);
        _context.SaveChanges();

        data.Id = newSeasonalPricing.Id;
        data.TransactedDate = newSeasonalPricing.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(RoomSeasonalPricingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.RoomSeasonalPricing.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Room seasonal pricing data not found");

        result.SeasonalPricingId = data.SeasonalPricingId;
        result.RoomId = data.RoomId;
        result.Price = data.Price;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(RoomSeasonalPricingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.RoomSeasonalPricing.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Room seasonal pricing data not found");

        result.IsActive = data.IsActive;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;
        result.Version = data.Version;
        result.Remark = data.Remark;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    #endregion

    #region Fetch Lists and objects

    public RoomSeasonalPricingDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.RoomSeasonalPricing.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Room seasonal pricing data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<RoomSeasonalPricingDto> FetchList(bool isActive = true)
    {
        var result = _context.RoomSeasonalPricing.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<RoomSeasonalPricingDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.RoomSeasonalPricing.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static RoomSeasonalPricingDto ConvertEntityToDto(RoomSeasonalPricing data)
    {
        return new RoomSeasonalPricingDto
        {
            Id = data.Id,
            SeasonalPricingId = data.SeasonalPricingId,
            RoomId = data.RoomId,
            Price = data.Price,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}