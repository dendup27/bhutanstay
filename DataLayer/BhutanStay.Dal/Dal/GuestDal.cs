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
public class GuestDal(BhutanStayDbContext context) : IGuestDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(GuestDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newAllergyDisease = new Guest
        {
            FirstName= data.FirstName,
            MiddleName = data.MiddleName,
            LastName = data.LastName,
            GenderId = data.GenderId,
            BirthDate = data.BirthDate,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            Nationality = data.Nationality,
            IdType = data.IdType,
            IdNumber = data.IdNumber,
            Address = data.Address,
            Note = data.Note,
            TotalBooking = data.TotalBooking,
            TotalSpent = data.TotalSpent,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.Guest.Add(newAllergyDisease);
        _context.SaveChanges();

        data.Id = newAllergyDisease.Id;
        data.TransactedDate = newAllergyDisease.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(GuestDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Guest.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Guest type data not found");

        result.FirstName= data.FirstName;
        result.MiddleName = data.MiddleName;
        result.LastName = data.LastName;
        result.GenderId = data.GenderId;
        result.BirthDate = data.BirthDate;
        result.Email = data.Email;
        result.PhoneNo = data.PhoneNo;
        result.Nationality = data.Nationality;
        result.IdType = data.IdType;
        result.IdNumber = data.IdNumber;
        result.Address = data.Address;
        result.Note = data.Note;
        result.TotalBooking = data.TotalBooking;
        result.TotalSpent = data.TotalSpent;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(GuestDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Guest.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Guest type data not found");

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

    public GuestDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.Guest.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Guest data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<GuestDto> FetchList(bool isActive = true)
    {
        var result = _context.Guest.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<GuestDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.Guest.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static GuestDto ConvertEntityToDto(Guest data)
    {
        return new GuestDto
        {
            Id = data.Id,
            FirstName= data.FirstName,
            MiddleName = data.MiddleName,
            LastName = data.LastName,
            GenderId = data.GenderId,
            BirthDate = data.BirthDate,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            Nationality = data.Nationality,
            IdType = data.IdType,
            IdNumber = data.IdNumber,
            Address = data.Address,
            Note = data.Note,
            TotalBooking = data.TotalBooking,
            TotalSpent = data.TotalSpent,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}