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
public class PropertyTypeDal(BhutanStayDbContext context) : IPropertyTypeDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(PropertyTypeDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newPropertyType = new PropertyType
        {
            Name = data.Name,
            Description = data.Description,
            Icon = data.Icon,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.PropertyType.Add(newPropertyType);
        _context.SaveChanges();

        data.Id = newPropertyType.Id;
        data.TransactedDate = newPropertyType.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(PropertyTypeDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.PropertyType.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Property type data not found");

        result.Name = data.Name;
        result.Description = data.Description;
        result.Icon = data.Icon;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(PropertyTypeDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.PropertyType.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("Property type data not found");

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

    public PropertyTypeDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.PropertyType.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("User data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<PropertyTypeDto> FetchList(bool isActive = true)
    {
        var result = _context.PropertyType.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<PropertyTypeDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.PropertyType.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static PropertyTypeDto ConvertEntityToDto(PropertyType data)
    {
        return new PropertyTypeDto
        {
            Id = data.Id,
            Name = data.Name,
            Description = data.Description,
            Icon = data.Icon,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}