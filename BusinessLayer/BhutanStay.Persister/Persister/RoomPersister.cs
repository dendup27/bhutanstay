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
/// Class that saves contents of the 'Room' object to the database.
/// </summary>
[Serializable]
public class RoomPersister(IRoomDal roomDal) : BusinessPersister<Room>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts the contents of a 'Room' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'Room' object with properties containing values.</param>
    protected override void Insert(string accessToken, Room data)
    {
        var roomDto = new RoomDto
        {
            PropertyId = data.PropertyId,
            RoomTypeId = data.RoomTypeId,
            RoomNo = data.RoomNo,
            Floor = data.Floor,
            Capacity = data.Capacity,
            BasePrise = data.BasePrise,
            Description = data.Description,
            Icon = data.Icon,
            StatusId = data.StatusId,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = data.TransactedBy,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        roomDal.Insert(roomDto);
        data.Id = roomDto.Id;
        data.LastChanged = roomDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of a 'Room' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'Room' object with properties containing values.</param>
    protected override void Update(string accessToken, Room data)
    {
        var roomDto = new RoomDto
        {
            Id = data.Id,
            PropertyId = data.PropertyId,
            RoomTypeId = data.RoomTypeId,
            RoomNo = data.RoomNo,
            Floor = data.Floor,
            Capacity = data.Capacity,
            BasePrise = data.BasePrise,
            Description = data.Description,
            Icon = data.Icon,
            StatusId = data.StatusId,
            IsActive = true,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        roomDal.Update(roomDto);
        data.LastChanged = roomDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'Room' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'Room' object with properties containing values.</param>
    protected override void Delete(string accessToken, Room data)
    {
        var roomDto = new RoomDto
        {
            Id = data.Id,
            IsActive = false,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo,
            Remark = data.Remark
        };

        roomDal.Delete(roomDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, Room room) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, Room room) => base.Validate(accessToken, mode, room);

    #endregion

    #region Get Calls

    public Room GetById(Guid id)
    {
        var data = roomDal.FetchById(id);

        return new Room
        {
            Id = data.Id,
            PropertyId = data.PropertyId,
            RoomTypeId = data.RoomTypeId,
            RoomNo = data.RoomNo,
            Floor = data.Floor,
            Capacity = data.Capacity,
            BasePrise = data.BasePrise,
            Description = data.Description,
            Icon = data.Icon,
            StatusId = data.StatusId,
            StatusLabel = EnumUtility.GetDisplayName((RoomStatusEnum)data.StatusId),
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public RoomList GetListById(Guid id)
    {
        var roomList = RoomList.NewRoomList();

        foreach (var data in roomDal.FetchListById(id))
        {
            roomList.Add(new Room
            {
                Id = data.Id,
                PropertyId = data.PropertyId,
                RoomTypeId = data.RoomTypeId,
                RoomNo = data.RoomNo,
                Floor = data.Floor,
                Capacity = data.Capacity,
                BasePrise = data.BasePrise,
                Description = data.Description,
                Icon = data.Icon,
                StatusId = data.StatusId,
                StatusLabel = EnumUtility.GetDisplayName((RoomStatusEnum)data.StatusId),
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomList;
    }

    public RoomList GetList()
    {
        var roomList = RoomList.NewRoomList();

        foreach (var data in roomDal.FetchList())
        {
            roomList.Add(new Room
            {
                Id = data.Id,
                PropertyId = data.PropertyId,
                RoomTypeId = data.RoomTypeId,
                RoomNo = data.RoomNo,
                Floor = data.Floor,
                Capacity = data.Capacity,
                BasePrise = data.BasePrise,
                Description = data.Description,
                Icon = data.Icon,
                StatusId = data.StatusId,
                StatusLabel = EnumUtility.GetDisplayName((RoomStatusEnum)data.StatusId),
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomList;
    }

    public RoomList GetAvailableRoomList()
    {
        var roomList = RoomList.NewRoomList();

        foreach (var data in roomDal.FetchList())
        {
            roomList.Add(new Room
            {
                Id = data.Id,
                PropertyId = data.PropertyId,
                RoomTypeId = data.RoomTypeId,
                RoomNo = data.RoomNo,
                Floor = data.Floor,
                Capacity = data.Capacity,
                BasePrise = data.BasePrise,
                Description = data.Description,
                Icon = data.Icon,
                StatusId = data.StatusId,
                StatusLabel = EnumUtility.GetDisplayName((RoomStatusEnum)data.StatusId),
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomList;
    }

    #endregion

    #region Search

    /// <summary>
    /// Search room based on the provided filters
    /// </summary>
    /// <param name="cityName"></param>
    /// <param name="countryName"></param>
    /// <param name="checkinDate"></param>
    /// <param name="checkoutDate"></param>
    /// <param name="roomCapacity"></param>
    /// <returns></returns>
    public RoomList SearchRoomListByFilters(string cityName, string countryName, DateTime? checkinDate, DateTime? checkoutDate, int roomCapacity)
    {
        var roomList = RoomList.NewRoomList();

        foreach (var data in roomDal.SearchRoomListByFilters(cityName, countryName, checkinDate, checkoutDate, roomCapacity))
        {
            roomList.Add(new Room
            {
                Id = data.Id,
                PropertyId = data.PropertyId,
                RoomTypeId = data.RoomTypeId,
                RoomNo = data.RoomNo,
                Floor = data.Floor,
                Capacity = data.Capacity,
                BasePrise = data.BasePrise,
                Description = data.Description,
                Icon = data.Icon,
                StatusId = data.StatusId,
                StatusLabel = EnumUtility.GetDisplayName((RoomStatusEnum)data.StatusId),
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomList;
    }

    #endregion
}