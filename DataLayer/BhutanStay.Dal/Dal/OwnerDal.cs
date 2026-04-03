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
public class OwnerDal(BhutanStayDbContext context) : IOwnerDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(OwnerDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newOwner = new Owner
        {
            Name = data.Name,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            Address = data.Address,
            AvatarUrl = data.AvatarUrl,
            StatusId = data.StatusId,
            DocumentUrl = data.DocumentUrl,
            RejectionReason = data.RejectionReason,
            VerificationDate = data.VerificationDate,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.Owner.Add(newOwner);
        _context.SaveChanges();

        data.Id = newOwner.Id;
        data.TransactedDate = newOwner.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(OwnerDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Owner.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Owner data not found");

        result.Name = data.Name;
        result.Email = data.Email;
        result.PhoneNo = data.PhoneNo;
        result.Address = data.Address;
        result.AvatarUrl = data.AvatarUrl;
        result.StatusId = data.StatusId;
        result.DocumentUrl = data.DocumentUrl;
        result.RejectionReason = data.RejectionReason;
        result.VerificationDate = data.VerificationDate;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(OwnerDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Owner.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Owner data not found");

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

    public OwnerDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.Owner.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Owner data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<OwnerDto> FetchList(bool isActive = true)
    {
        var result = _context.Owner.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<OwnerDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.Owner.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static OwnerDto ConvertEntityToDto(Owner data)
    {
        return new OwnerDto
        {
            Id = data.Id,
            Name = data.Name,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            Address = data.Address,
            AvatarUrl = data.AvatarUrl,
            StatusId = data.StatusId,
            DocumentUrl = data.DocumentUrl,
            RejectionReason = data.RejectionReason,
            VerificationDate = data.VerificationDate,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}