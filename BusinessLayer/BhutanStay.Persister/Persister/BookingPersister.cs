using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Enums;
using BhutanStay.Utility.Helpers;
using BhutanStay.Utility.Utilities;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves the contents of the 'Booking' object to the database.
/// </summary>
[Serializable]
public class BookingPersister(IBookingDal bookingDal) : BusinessPersister<Booking>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="booking">Instance of a 'Booking' object with properties containing values.</param>
    protected override void Insert(string accessToken, Booking booking)
    {
        var bookingNo = bookingDal.FetchMaxBookingNo();

        var bookingDto = new BookingDto
        {
            BookingNo = bookingNo,
            BookingCode = $"BKG-{DateTime.Now.Year}-{bookingNo}",
            UserId = booking.UserId,
            RoomId = booking.RoomId,
            CheckinDate = booking.CheckinDate,
            CheckoutDate = booking.CheckoutDate,
            TotalAmount = booking.TotalAmount,
            AmountPaid = booking.AmountPaid,
            PaymentStatusId = booking.PaymentStatusId,
            JournalNo = booking.JournalNo,
            StatusId = booking.StatusId,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = booking.TransactedBy,
            Version = booking.Version,
            LogInfo = booking.LogInfo
        };

        bookingDal.Insert(bookingDto);
        booking.Id = bookingDto.Id;
        booking.BookingCode = bookingDto.BookingCode;
        booking.LastChanged = bookingDto.LastChanged;
    }

    /// <summary>
    /// Updates contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="booking">Instance of a 'Booking' object with properties containing values.</param>
    protected override void Update(string accessToken, Booking booking)
    {
        var bookingDto = new BookingDto
        {
            Id = booking.Id,
            BookingNo = booking.BookingNo,
            BookingCode = booking.BookingCode,
            UserId = booking.UserId,
            RoomId = booking.RoomId,
            CheckinDate = booking.CheckinDate,
            CheckoutDate = booking.CheckoutDate,
            TotalAmount = booking.TotalAmount,
            AmountPaid = booking.AmountPaid,
            PaymentStatusId = booking.PaymentStatusId,
            JournalNo = booking.JournalNo,
            StatusId = booking.StatusId,
            IsActive = true,
            TransactedBy = booking.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = booking.Version,
            LogInfo = booking.LogInfo
        };

        bookingDal.Update(bookingDto);
        booking.LastChanged = bookingDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="booking">Instance of a 'Booking' object with properties containing values.</param>
    protected override void Delete(string accessToken, Booking booking)
    {
        var bookingDto = new BookingDto
        {
            Id = booking.Id,
            IsActive = false,
            TransactedBy = booking.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = booking.Version,
            LogInfo = booking.LogInfo,
            Remark = booking.Remark
        };

        bookingDal.Delete(bookingDto);
        booking.RoomId = bookingDto.RoomId;
    }

    public void Approve(string accessToken, Booking booking)
    {
        var bookingDto = bookingDal.FetchById(booking.Id);

        bookingDto.StatusId = (int)BookingStatusEnum.Confirmed;
        bookingDto.TransactedBy = booking.TransactedBy;
        bookingDto.LastChanged = DateTimeHelper.CurrentDateTime;

        bookingDal.Update(bookingDto);
        booking.RoomId = bookingDto.RoomId;
    }

    public void Checkin(string accessToken, Booking booking)
    {
        var bookingDto = bookingDal.FetchById(booking.Id);

        bookingDto.StatusId = (int)BookingStatusEnum.Checkin;
        bookingDto.CheckinDate = DateTimeHelper.CurrentDateTime;
        bookingDto.TransactedBy = booking.TransactedBy;
        bookingDto.LastChanged = DateTimeHelper.CurrentDateTime;

        bookingDal.Update(bookingDto);
        booking.RoomId = bookingDto.RoomId;
    }

    public void Checkout(string accessToken, Booking booking)
    {
        var bookingDto = bookingDal.FetchById(booking.Id);

        bookingDto.StatusId = (int)BookingStatusEnum.Checkout;
        bookingDto.CheckoutDate = DateTimeHelper.CurrentDateTime;
        bookingDto.TransactedBy = booking.TransactedBy;
        bookingDto.LastChanged = DateTimeHelper.CurrentDateTime;

        bookingDal.Update(bookingDto);
        booking.RoomId = bookingDto.RoomId;
    }

    public void Reject(string accessToken, Booking booking)
    {
        var bookingDto = bookingDal.FetchById(booking.Id);

        bookingDto.StatusId = (int)BookingStatusEnum.Reject;
        bookingDto.Remark = booking.Remark;
        bookingDto.TransactedBy = booking.TransactedBy;
        bookingDto.LastChanged = DateTimeHelper.CurrentDateTime;

        bookingDal.Update(bookingDto);
        booking.RoomId = bookingDto.RoomId;
    }

    protected override string GenerateDocumentNumber(string accessToken, Booking booking) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, Booking booking) => base.Validate(accessToken, mode, booking);

    #endregion

    #region Get Calls

    public Booking GetById(Guid id)
    {
        var data = bookingDal.FetchById(id);

        return new Booking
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
            PaymentStatusLabel = EnumUtility.GetDisplayName((PaymentStatusEnum)data.PaymentStatusId),
            StatusLabel = EnumUtility.GetDisplayName((BookingStatusEnum)data.StatusId),
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public BookingList GetList()
    {
        var guestList = BookingList.NewBookingList();

        foreach (var data in bookingDal.FetchList())
        {
            guestList.Add(new Booking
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
                PaymentStatusLabel = EnumUtility.GetDisplayName((PaymentStatusEnum)data.PaymentStatusId),
                StatusLabel = EnumUtility.GetDisplayName((BookingStatusEnum)data.StatusId),
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return guestList;
    }

    public BookingList GetListById(Guid id)
    {
        var guestList = BookingList.NewBookingList();

        foreach (var data in bookingDal.FetchListById(id))
        {
            guestList.Add(new Booking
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
                PaymentStatusLabel = EnumUtility.GetDisplayName((PaymentStatusEnum)data.PaymentStatusId),
                StatusLabel = EnumUtility.GetDisplayName((BookingStatusEnum)data.StatusId),
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return guestList;
    }

    #endregion
}