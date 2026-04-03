using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves the contents of the 'RoomAmenity' object to the database.
/// </summary>
[Serializable]
public class RoomAmenityPersister(IRoomAmenityDal roomAmenityDal) : BusinessPersister<RoomAmenity>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'RoomAmenity' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="roomAmenity">Instance of a 'RoomAmenity' object with properties containing values.</param>
    protected override void Insert(string accessToken, RoomAmenity roomAmenity)
    {
        var roomAmenityDto = new RoomAmenityDto
        {
            RoomId = roomAmenity.RoomId,
            Name = roomAmenity.Name,
            Description = roomAmenity.Description,
            Icon = roomAmenity.Icon,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = roomAmenity.TransactedBy,
            Version = roomAmenity.Version,
            LogInfo = roomAmenity.LogInfo
        };

        roomAmenityDal.Insert(roomAmenityDto);
        roomAmenity.Id = roomAmenityDto.Id;
        roomAmenity.LastChanged = roomAmenityDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of a 'RoomAmenity' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="roomAmenity">Instance of a 'RoomAmenity' object with properties containing values.</param>
    protected override void Update(string accessToken, RoomAmenity roomAmenity)
    {
        var roomAmenityDto = new RoomAmenityDto
        {
            Id = roomAmenity.Id,
            RoomId = roomAmenity.RoomId,
            Name = roomAmenity.Name,
            Description = roomAmenity.Description,
            Icon = roomAmenity.Icon,
            IsActive = true,
            TransactedBy = roomAmenity.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = roomAmenity.Version,
            LogInfo = roomAmenity.LogInfo
        };

        roomAmenityDal.Update(roomAmenityDto);
        roomAmenity.LastChanged = roomAmenityDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'RoomAmenity' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="roomAmenity">Instance of a 'RoomAmenity' object with properties containing values.</param>
    protected override void Delete(string accessToken, RoomAmenity roomAmenity)
    {
        var roomAmenityDto = new RoomAmenityDto
        {
            Id = roomAmenity.Id,
            RoomId = roomAmenity.RoomId,
            IsActive = false,
            TransactedBy = roomAmenity.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = roomAmenity.Version,
            LogInfo = roomAmenity.LogInfo,
            Remark = roomAmenity.Remark
        };

        roomAmenityDal.Delete(roomAmenityDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, RoomAmenity roomAmenity) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, RoomAmenity roomAmenity) => base.Validate(accessToken, mode, roomAmenity);

    #endregion

    #region Get Calls

    public RoomAmenity GetById(Guid id)
    {
        var data = roomAmenityDal.FetchById(id);

        return new RoomAmenity
        {
            Id = data.Id,
            RoomId = data.RoomId,
            Name = data.Name,
            Description = data.Description,
            Icon = data.Icon,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public RoomAmenityList GetList()
    {
        var roomAmenityList = RoomAmenityList.NewRoomAmenityList();

        foreach (var data in roomAmenityDal.FetchList())
        {
            roomAmenityList.Add(new RoomAmenity
            {
                Id = data.Id,
                RoomId = data.RoomId,
                Name = data.Name,
                Description = data.Description,
                Icon = data.Icon,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomAmenityList;
    }

    public RoomAmenityList GetListById(Guid id)
    {
        var roomAmenityList = RoomAmenityList.NewRoomAmenityList();

        foreach (var data in roomAmenityDal.FetchListById(id))
        {
            roomAmenityList.Add(new RoomAmenity
            {
                Id = data.Id,
                RoomId = data.RoomId,
                Name = data.Name,
                Description = data.Description,
                Icon = data.Icon,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomAmenityList;
    }

    #endregion
}