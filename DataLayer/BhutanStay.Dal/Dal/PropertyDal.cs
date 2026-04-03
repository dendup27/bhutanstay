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
public class PropertyDal(BhutanStayDbContext context) : IPropertyDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(PropertyDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newProperty = new Property
        {
            OwnerId = data.OwnerId,
            PropertyTypeId = data.PropertyTypeId,
            Name = data.Name,
            Description = data.Description,
            Address = data.Address,
            City = data.City,
            Country = data.Country,
            StatusId = data.StatusId,
            Icon = data.Icon,
            Rating = data.Rating,
            ReviewCount = data.ReviewCount,
            CommissionRate = data.CommissionRate,
            EmailAddress = data.EmailAddress,
            PhoneNo = data.PhoneNo,
            CheckinDate = data.CheckinDate,
            CheckoutDate = data.CheckoutDate,
            RejectionReason = data.RejectionReason,
            ApprovalDate = data.ApprovalDate,
            AccountName = data.AccountName,
            AccountNo = data.AccountNo,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.Property.Add(newProperty);
        _context.SaveChanges();

        data.Id = newProperty.Id;
        data.TransactedDate = newProperty.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(PropertyDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Property.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Property data not found");

        result.OwnerId = data.OwnerId;
        result.PropertyTypeId = data.PropertyTypeId;
        result.Name = data.Name;
        result.Description = data.Description;
        result.Address = data.Address;
        result.City = data.City;
        result.Country = data.Country;
        result.StatusId = data.StatusId;
        result.Icon = data.Icon;
        result.Rating = data.Rating;
        result.ReviewCount = data.ReviewCount;
        result.CommissionRate = data.CommissionRate;
        result.EmailAddress = data.EmailAddress;
        result.PhoneNo = data.PhoneNo;
        result.CheckinDate = data.CheckinDate;
        result.CheckoutDate = data.CheckoutDate;
        result.RejectionReason = data.RejectionReason;
        result.ApprovalDate = data.ApprovalDate;
        result.AccountName = data.AccountName;
        result.AccountNo = data.AccountNo;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(PropertyDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Property.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Property data not found");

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

    public PropertyDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.Property.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Property data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<PropertyDto> FetchList(bool isActive = true)
    {
        var result = _context.Property.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<PropertyDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.Property.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static PropertyDto ConvertEntityToDto(Property data)
    {
        return new PropertyDto
        {
            Id = data.Id,
            OwnerId = data.OwnerId,
            PropertyTypeId = data.PropertyTypeId,
            Name = data.Name,
            Description = data.Description,
            Address = data.Address,
            City = data.City,
            Country = data.Country,
            StatusId = data.StatusId,
            Icon = data.Icon,
            Rating = data.Rating,
            ReviewCount = data.ReviewCount,
            CommissionRate = data.CommissionRate,
            EmailAddress = data.EmailAddress,
            PhoneNo = data.PhoneNo,
            CheckinDate = data.CheckinDate,
            CheckoutDate = data.CheckoutDate,
            RejectionReason = data.RejectionReason,
            ApprovalDate = data.ApprovalDate,
            AccountName = data.AccountName,
            AccountNo = data.AccountNo,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}