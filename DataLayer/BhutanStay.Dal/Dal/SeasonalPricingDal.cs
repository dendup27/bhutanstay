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
public class SeasonalPricingDal(BhutanStayDbContext context) : ISeasonalPricingDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(SeasonalPricingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newSeasonalPricing = new SeasonalPricing
        {
            Name = data.Name,
            StartDate = data.StartDate,
            EndDate = data.EndDate,
            PriceMultiplier = data.PriceMultiplier,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.SeasonalPricing.Add(newSeasonalPricing);
        _context.SaveChanges();

        data.Id = newSeasonalPricing.Id;
        data.TransactedDate = newSeasonalPricing.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(SeasonalPricingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.SeasonalPricing.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Seasonal pricing data not found");

        result.Name = data.Name;
        result.StartDate = data.StartDate;
        result.EndDate = data.EndDate;
        result.PriceMultiplier = data.PriceMultiplier;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(SeasonalPricingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.SeasonalPricing.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Seasonal pricing data not found");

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

    public SeasonalPricingDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.SeasonalPricing.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Seasonal pricing data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<SeasonalPricingDto> FetchList(bool isActive = true)
    {
        var result = _context.SeasonalPricing.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<SeasonalPricingDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.SeasonalPricing.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static SeasonalPricingDto ConvertEntityToDto(SeasonalPricing data)
    {
        return new SeasonalPricingDto
        {
            Id = data.Id,
            Name = data.Name,
            StartDate = data.StartDate,
            EndDate = data.EndDate,
            PriceMultiplier = data.PriceMultiplier,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}