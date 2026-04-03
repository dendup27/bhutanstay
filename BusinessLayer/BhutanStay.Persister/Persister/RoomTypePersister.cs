using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'RoomType' object to the database.
/// </summary>
[Serializable]
public class RoomTypePersister(IRoomTypeDal roomTypeDal) : BusinessPersister<RoomType>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts the contents of a 'RoomType' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="roomType">Instance of a 'RoomType' object with properties containing values.</param>
    protected override void Insert(string accessToken, RoomType roomType)
    {
        var roomTypeDto = new RoomTypeDto
        {
            Name = roomType.Name,
            Description = roomType.Description,
            BaseCapacity = roomType.BaseCapacity,
            Icon = roomType.Icon,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = roomType.TransactedBy,
            Version = roomType.Version,
            LogInfo = roomType.LogInfo
        };

        roomTypeDal.Insert(roomTypeDto);
        roomType.Id = roomTypeDto.Id;
        roomType.LastChanged = roomTypeDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of a 'RoomType' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="roomType">Instance of a 'RoomType' object with properties containing values.</param>
    protected override void Update(string accessToken, RoomType roomType)
    {
        var roomTypeDto = new RoomTypeDto
        {
            Id = roomType.Id,
            Name = roomType.Name,
            Description = roomType.Description,
            BaseCapacity = roomType.BaseCapacity,
            Icon = roomType.Icon,
            IsActive = true,
            TransactedBy = roomType.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = roomType.Version,
            LogInfo = roomType.LogInfo
        };

        roomTypeDal.Update(roomTypeDto);
        roomType.LastChanged = roomTypeDto.LastChanged;
    }

    /// <summary>
    /// Deletes the contents of a 'RoomType' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="roomType">Instance of a 'RoomType' object with properties containing values.</param>
    protected override void Delete(string accessToken, RoomType roomType)
    {
        var roomTypeDto = new RoomTypeDto
        {
            Id = roomType.Id,
            IsActive = false,
            TransactedBy = roomType.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = roomType.Version,
            LogInfo = roomType.LogInfo,
            Remark = roomType.Remark
        };

        roomTypeDal.Delete(roomTypeDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, RoomType roomType) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, RoomType roomType) => base.Validate(accessToken, mode, roomType);

    #endregion

    #region Get Calls

    public RoomType GetById(Guid id)
    {
        var data = roomTypeDal.FetchById(id);

        return new RoomType
        {
            Id = data.Id,
            Name = data.Name,
            Description = data.Description,
            BaseCapacity = data.BaseCapacity,
            Icon = data.Icon,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public RoomTypeList GetList()
    {
        var roomTypeList = RoomTypeList.NewRoomTypeList();

        foreach (var data in roomTypeDal.FetchList())
        {
            roomTypeList.Add(new RoomType
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                BaseCapacity = data.BaseCapacity,
                Icon = data.Icon,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomTypeList;
    }

    public RoomTypeList GetListById(Guid id)
    {
        var roomTypeList = RoomTypeList.NewRoomTypeList();

        foreach (var data in roomTypeDal.FetchListById(id))
        {
            roomTypeList.Add(new RoomType
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                BaseCapacity = data.BaseCapacity,
                Icon = data.Icon,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return roomTypeList;
    }

    #endregion
}