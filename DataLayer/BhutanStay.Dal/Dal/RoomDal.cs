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
public class RoomDal(BhutanStayDbContext context) : IRoomDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(RoomDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newRoom = new Room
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
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.Room.Add(newRoom);
        _context.SaveChanges();

        data.Id = newRoom.Id;
        data.TransactedDate = newRoom.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(RoomDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Room.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Room data not found");

        result.PropertyId = data.PropertyId;
        result.RoomTypeId = data.RoomTypeId;
        result.RoomNo = data.RoomNo;
        result.Floor = data.Floor;
        result.Capacity = data.Capacity;
        result.BasePrise = data.BasePrise;
        result.Description = data.Description;
        result.Icon = data.Icon;
        result.StatusId = data.StatusId;
        result.Icon = data.Icon;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(RoomDto data)
    {
        data.LogInfo ??= LogInfo.NewLogInfo();
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.Room.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Room data not found");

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

    public RoomDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.Room.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Room data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<RoomDto> FetchList(bool isActive = true)
    {
        var result = _context.Room.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<RoomDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.Room.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<RoomDto> SearchRoomListByFilters(string cityName, string countryName, DateTime? checkinDate, DateTime? checkoutDate, int roomCapacity, bool isActive = true)
    {
        var query = from a in _context.Room
            join b in _context.Property on a.PropertyId equals b.Id
            where a.IsActive == isActive
            select new { a, b };

        // Apply filter only if cityName is provided
        if (!string.IsNullOrWhiteSpace(cityName))
            query = query.Where(x => x.b.City.ToLower().Contains(cityName.ToLower()));

        // Apply filter only if countryName is provided
        if (!string.IsNullOrWhiteSpace(countryName))
            query = query.Where(x => x.b.Country.ToLower().Contains(countryName.ToLower()));

        // Apply filter only if checkinDate is provided
        if (checkinDate != null && checkinDate != DateTime.MinValue)
            query = query.Where(x => x.b.CheckinDate == checkinDate);

        // Apply filter only if checkoutDate is provided
        if (checkoutDate != null && checkoutDate != DateTime.MinValue)
            query = query.Where(x => x.b.CheckoutDate == checkoutDate);

        // Apply filter only if roomCapacity is provided
        if (roomCapacity > 0)
            query = query.Where(x => x.a.Capacity == roomCapacity);

        // Final projection
        var result = query.Select(x => ConvertEntityToDtoForSearch(x.a, x.b)).ToList();

        return result.ToList();
    }

    #endregion

    #region Private Methods

    private static RoomDto ConvertEntityToDto(Room data)
    {
        return new RoomDto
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
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    private static RoomDto ConvertEntityToDtoForSearch(Room data, Property property)
    {
        return new RoomDto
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
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}