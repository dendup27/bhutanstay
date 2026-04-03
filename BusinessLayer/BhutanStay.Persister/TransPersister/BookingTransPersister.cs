using BhutanStay.Model.Basic.Model;
using BhutanStay.Persister.Persister;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Enums;

namespace BhutanStay.Persister.TransPersister;

/// <summary>
/// Class that saves the contents of the 'Booking' object to the database.
/// </summary>
[Serializable]
public class BookingTransPersister(BookingPersister bookingPersister, RoomPersister roomPersister) : BusinessPersister<Booking>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="booking">Instance of a 'Booking' object with properties containing values.</param>
    protected override void Insert(string accessToken, Booking booking)
    {
        if (booking.AmountPaid == (decimal)0.00)
        {
            booking.PaymentStatusId = (int)PaymentStatusEnum.NotPaid;
        }
        else if (booking.TotalAmount == booking.AmountPaid)
        {
            booking.PaymentStatusId = (int)PaymentStatusEnum.FullyPaid;
        }
        else if (booking.AmountPaid > (decimal)0.00 && booking.AmountPaid < booking.TotalAmount)
        {
            booking.PaymentStatusId = (int)PaymentStatusEnum.PartiallyPaid;
        }

        booking.StatusId = (int)BookingStatusEnum.Pending;

        bookingPersister.Save(accessToken, booking);
        if (booking.ErrorList.Count > 0)
        {
            return;
        }

        var room = roomPersister.GetById(booking.RoomId);

        room.StatusId = (int)RoomStatusEnum.Pending;
        room.TransactedBy = booking.TransactedBy;
        room.LogInfo = booking.LogInfo;

        roomPersister.Save(accessToken, room);
        if (booking.ErrorList.Count > 0)
        {
            booking.ErrorList.AddRange(room.ErrorList);
        }
    }

    /// <summary>
    /// Updates contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="booking">Instance of a 'Booking' object with properties containing values.</param>
    protected override void Update(string accessToken, Booking booking)
    {
        bookingPersister.Save(accessToken, booking);

        if (booking.ErrorList.Count > 0)
        {
            return;
        }

        var room = roomPersister.GetById(booking.RoomId);

        room.StatusId = (int)RoomStatusEnum.Booked;
        room.TransactedBy = booking.TransactedBy;
        room.LogInfo = booking.LogInfo;

        roomPersister.Save(accessToken, room);
        if (booking.ErrorList.Count > 0)
        {
            booking.ErrorList.AddRange(room.ErrorList);
        }
    }

    /// <summary>
    /// Deletes contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="booking">Instance of a 'Booking' object with properties containing values.</param>
    protected override void Delete(string accessToken, Booking booking)
    {
        booking.IsDeleted = true;

        bookingPersister.Save(accessToken, booking);
        if (booking.ErrorList.Count > 0)
        {
            return;
        }

        var room = roomPersister.GetById(booking.RoomId);

        room.StatusId = (int)RoomStatusEnum.Available;
        room.TransactedBy = booking.TransactedBy;
        room.LogInfo = booking.LogInfo;

        roomPersister.Save(accessToken, room);
        if (booking.ErrorList.Count > 0)
        {
            booking.ErrorList.AddRange(room.ErrorList);
        }
    }
    
    public void Approve(string accessToken, Booking booking)
    {
        bookingPersister.Approve(accessToken, booking);
        if (booking.ErrorList.Count > 0)
        {
            return;
        }

        var room = roomPersister.GetById(booking.RoomId);

        room.StatusId = (int)RoomStatusEnum.Booked;
        room.TransactedBy = booking.TransactedBy;
        room.LogInfo = booking.LogInfo;

        roomPersister.Save(accessToken, room);
        if (booking.ErrorList.Count > 0)
        {
            booking.ErrorList.AddRange(room.ErrorList);
        }
    }

    public void Checkout(string accessToken, Booking booking)
    {
        bookingPersister.Checkout(accessToken, booking);

        if (booking.ErrorList.Count > 0)
        {
            return;
        }

        var room = roomPersister.GetById(booking.RoomId);

        room.StatusId = (int)RoomStatusEnum.Available;
        room.TransactedBy = booking.TransactedBy;
        room.LogInfo = booking.LogInfo;

        roomPersister.Save(accessToken, room);
        if (booking.ErrorList.Count > 0)
        {
            booking.ErrorList.AddRange(room.ErrorList);
        }
    }

    public void Reject(string accessToken, Booking booking)
    {
        bookingPersister.Reject(accessToken, booking);
        if (booking.ErrorList.Count > 0)
        {
            return;
        }

        var room = roomPersister.GetById(booking.RoomId);

        room.StatusId = (int)RoomStatusEnum.Available;
        room.TransactedBy = booking.TransactedBy;
        room.LogInfo = booking.LogInfo;

        roomPersister.Save(accessToken, room);
        if (booking.ErrorList.Count > 0)
        {
            booking.ErrorList.AddRange(room.ErrorList);
        }
    }

    protected override string GenerateDocumentNumber(string accessToken, Booking businessObject) => string.Empty;

    #endregion
}