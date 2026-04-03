using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves the contents of the 'Guest' object to the database.
/// </summary>
[Serializable]
public class GuestPersister(IGuestDal guestDal) : BusinessPersister<Guest>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'Guest' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="guest">Instance of a 'Guest' object with properties containing values.</param>
    protected override void Insert(string accessToken, Guest guest)
    {
        var guestDto = new GuestDto
        {
            FirstName= guest.FirstName,
            MiddleName = guest.MiddleName,
            LastName = guest.LastName,
            GenderId = guest.GenderId,
            BirthDate = guest.BirthDate,
            Email = guest.Email,
            PhoneNo = guest.PhoneNo,
            Nationality = guest.Nationality,
            IdType = guest.IdType,
            IdNumber = guest.IdNumber,
            Address = guest.Address,
            Note = guest.Note,
            TotalBooking = guest.TotalBooking,
            TotalSpent = guest.TotalSpent,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = guest.TransactedBy,
            Version = guest.Version,
            LogInfo = guest.LogInfo
        };

        guestDal.Insert(guestDto);
        guest.Id = guestDto.Id;
        guest.LastChanged = guestDto.LastChanged;
    }

    /// <summary>
    /// Updates contents of a 'Guest' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="guest">Instance of a 'Guest' object with properties containing values.</param>
    protected override void Update(string accessToken, Guest guest)
    {
        var guestDto = new GuestDto
        {
            Id = guest.Id,
            FirstName= guest.FirstName,
            MiddleName = guest.MiddleName,
            LastName = guest.LastName,
            GenderId = guest.GenderId,
            BirthDate = guest.BirthDate,
            Email = guest.Email,
            PhoneNo = guest.PhoneNo,
            Nationality = guest.Nationality,
            IdType = guest.IdType,
            IdNumber = guest.IdNumber,
            Address = guest.Address,
            Note = guest.Note,
            TotalBooking = guest.TotalBooking,
            TotalSpent = guest.TotalSpent,
            IsActive = true,
            TransactedBy = guest.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = guest.Version,
            LogInfo = guest.LogInfo
        };

        guestDal.Update(guestDto);
        guest.LastChanged = guestDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'Guest' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="guest">Instance of a 'Guest' object with properties containing values.</param>
    protected override void Delete(string accessToken, Guest guest)
    {
        var guestDto = new GuestDto
        {
            Id = guest.Id,
            IsActive = false,
            TransactedBy = guest.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = guest.Version,
            LogInfo = guest.LogInfo,
            Remark = guest.Remark
        };

        guestDal.Delete(guestDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, Guest guest) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, Guest guest) => base.Validate(accessToken, mode, guest);

    #endregion

    #region Get Calls

    public Guest GetById(Guid id)
    {
        var data = guestDal.FetchById(id);

        return new Guest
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
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public GuestList GetList()
    {
        var guestList = GuestList.NewGuestList();

        foreach (var data in guestDal.FetchList())
        {
            guestList.Add(new Guest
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
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return guestList;
    }
    
    public GuestList GetListById(Guid id)
    {
        var guestList = GuestList.NewGuestList();

        foreach (var data in guestDal.FetchListById(id))
        {
            guestList.Add(new Guest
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