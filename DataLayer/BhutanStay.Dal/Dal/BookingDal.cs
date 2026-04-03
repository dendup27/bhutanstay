using System.Reflection;
using BhutanStay.Utility.Logging.Logger;
using BhutanStay.Db.Context;
using BhutanStay.Db.Entities;
using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.IDal.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BhutanStay.Dal.Dal;

[Serializable]
public class BookingDal(BhutanStayDbContext context) : IBookingDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(BookingDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newAllergyDisease = new Booking
        {
            BookingNo = data.BookingNo,
            BookingCode = data.BookingCode,
            UserId = data.UserId,
            RoomId = data.RoomId,
            CheckinDate = data.CheckinDate,
            CheckoutDate = data.CheckoutDate,
            TotalAmount = data.TotalAmount,
            AmountPaid = data.AmountPaid,
            PaymentStatusId = data.PaymentStatusId,
            JournalNo = data.JournalNo,
            StatusId = data.StatusId,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.Booking.Add(newAllergyDisease);
        _context.SaveChanges();

        data.Id = newAllergyDisease.Id;
        data.TransactedDate = newAllergyDisease.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(BookingDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Booking.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Booking data not found");

        result.BookingNo = data.BookingNo;
        result.BookingCode = data.BookingCode;
        result.UserId = data.UserId;
        result.RoomId = data.RoomId;
        result.CheckinDate = data.CheckinDate;
        result.CheckoutDate = data.CheckoutDate;
        result.TotalAmount = data.TotalAmount;
        result.AmountPaid = data.AmountPaid;
        result.PaymentStatusId = data.PaymentStatusId;
        result.JournalNo = data.JournalNo;
        result.StatusId = data.StatusId;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(BookingDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Booking.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Booking data not found");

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

    public BookingDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.Booking.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Booking data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public int FetchMaxBookingNo(bool isActive = true)
    {
        var result = _context.Booking.Where(a => a.IsActive == isActive).OrderByDescending(a => a.BookingNo).FirstOrDefault();

        return result == null ? 1 : result.BookingNo + 1;
    }

    public List<BookingDto> FetchList(bool isActive = true)
    {
        var result = _context.Booking.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<BookingDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.Booking.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static BookingDto ConvertEntityToDto(Booking data)
    {
        return new BookingDto
        {
            Id = data.Id,
            BookingNo = data.BookingNo,
            BookingCode = data.BookingCode,
            UserId = data.UserId,
            RoomId = data.RoomId,
            CheckinDate = data.CheckinDate,
            CheckoutDate = data.CheckoutDate,
            TotalAmount = data.TotalAmount,
            AmountPaid = data.AmountPaid,
            PaymentStatusId = data.PaymentStatusId,
            JournalNo = data.JournalNo,
            StatusId = data.StatusId,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}