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
public class UserRoleDal(BhutanStayDbContext context) : IUserRoleDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="data"></param>
    public void Insert(UserRoleDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newUserRole = new UserRole
        {
            UserId = data.UserId,
            RoleId = data.RoleId,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.UserRole.Add(newUserRole);
        _context.SaveChanges();

        data.Id = newUserRole.Id;
        data.TransactedDate = newUserRole.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    /// <summary>
    /// Updates the contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="DataNotFoundException"></exception>
    public void Update(UserRoleDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.UserRole.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("User role data not found");

        result.UserId = data.UserId;
        result.RoleId = data.RoleId;
        result.IsActive = data.IsActive;
        result.Version = data.Version;
        result.TransactedBy = data.TransactedBy;
        result.LastChanged = data.LastChanged;

        _context.SaveChanges();
        data.TransactedDate = result.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    /// <summary>
    /// Deletes the contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="DataNotFoundException"></exception>
    public void Delete(UserRoleDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.ToString();
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var result = _context.UserRole.FirstOrDefault(r => r.Id == data.Id);

        if (result == null)
            throw new DataNotFoundException("User role data not found");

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

    public UserRoleDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.UserRole.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("User role data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public UserRoleDto FetchByUserId(Guid userId, bool isActive = true)
    {
        var result = _context.UserRole.FirstOrDefaultAsync(a => a.UserId == userId && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("User role data not found.");

        return ConvertEntityToDto(result.Result);
    }

    public List<UserRoleDto> FetchList(bool isActive = true)
    {
        var result = _context.UserRole.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<UserRoleDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.UserRole.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    public List<UserRoleDto> FetchListByUserId(Guid userId, bool isActive = true)
    {
        var result = _context.UserRole.Where(a => a.UserId == userId && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    #endregion

    #region private Methods

    private static UserRoleDto ConvertEntityToDto(UserRole data)
    {
        return new UserRoleDto
        {
            Id = data.Id,
            UserId = data.UserId,
            RoleId = data.RoleId,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}