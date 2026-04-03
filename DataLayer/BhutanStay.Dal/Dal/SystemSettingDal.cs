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
public class SystemSettingDal(BhutanStayDbContext context) : ISystemSettingDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    public void Insert(SystemSettingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newSystemSetting = new SystemSetting
        {
            Key = data.Key,
            Value = data.Value,
            TypeId = data.TypeId,
            CategoryId = data.CategoryId,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.SystemSetting.Add(newSystemSetting);
        _context.SaveChanges();

        data.Id = newSystemSetting.Id;
        data.TransactedDate = newSystemSetting.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(SystemSettingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.SystemSetting.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("System setting data not found");

        result.Key = data.Key;
        result.Value = data.Value;
        result.TypeId = data.TypeId;
        result.CategoryId = data.CategoryId;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Delete(SystemSettingDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.SystemSetting.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("System setting data not found");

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

    public SystemSettingDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.SystemSetting.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("System setting data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<SystemSettingDto> FetchList(bool isActive = true)
    {
        var result = _context.SystemSetting.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<SystemSettingDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.SystemSetting.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region Private Methods

    private static SystemSettingDto ConvertEntityToDto(SystemSetting data)
    {
        return new SystemSettingDto
        {
            Id = data.Id,
            Key = data.Key,
            Value = data.Value,
            TypeId = data.TypeId,
            CategoryId = data.CategoryId,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}