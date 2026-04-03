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
public class UserDal(BhutanStayDbContext context) : IUserDal
{
    private readonly BhutanStayDbContext _context = context;

    #region CRUD Methods

    public void Insert(UserDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.Name;
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newData = new User
        {
            AspNetUserId = data.AspNetUserId,
            Name = data.Name,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            AvatarUrl = data.AvatarUrl,
            LastLoginDate = data.LastLoginDate,
            IsActive = true,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.User.Add(newData);
        _context.SaveChanges();

        data.Id = newData.Id;
        data.TransactedDate = newData.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(UserDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.Name;
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newData = _context.User.FirstOrDefault(r => r.Id == data.Id);

        if (newData == null)
            throw new DataNotFoundException("User data not found");

        newData.Email = data.Email;
        newData.PhoneNo = data.PhoneNo;
        newData.AvatarUrl = data.AvatarUrl;
        newData.LastLoginDate = data.LastLoginDate;
        newData.IsActive = data.IsActive;
        newData.TransactedBy = data.TransactedBy;
        newData.LastChanged = data.LastChanged;
        newData.Remark = data.Remark;
        newData.Version = data.Version;

        _context.SaveChanges();
        data.TransactedDate = newData.TransactedDate;
    }

    public void Delete(UserDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.Name;
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newData = _context.User.FirstOrDefault(r => r.Id == data.Id);

        if (newData == null)
            throw new DataNotFoundException("User data not found");

        newData.IsActive = data.IsActive;
        newData.TransactedBy = data.TransactedBy;
        newData.LastChanged = data.LastChanged;
        newData.Remark = data.Remark;
        newData.Version = data.Version;

        _context.SaveChanges();
        data.TransactedDate = newData.TransactedDate;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    #endregion

    #region Fetch Methods

    /// <summary>
    /// To get the user by id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="isActive"></param>
    /// <returns></returns>
    /// <exception cref="DataNotFoundException"></exception>
    public UserDto FetchById(Guid id, bool isActive = true)
    {
        var result = _context.User.FirstOrDefaultAsync(a => a.Id == id && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("User data not found.");

        return ConvertEntityToDto(result.Result);
    }

    /// <summary>
    /// To get the active user list
    /// </summary>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public List<UserDto> FetchList(bool isActive = true)
    {
        var result = _context.User.Where(r => r.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    /// <summary>
    /// To get the user list by id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public List<UserDto> FetchListById(Guid id, bool isActive = true)
    {
        var result = _context.User.Where(a => a.Id == id && a.IsActive == isActive).Select(r => ConvertEntityToDto(r)).ToListAsync();
        return result.Result;
    }

    /// <summary>
    /// To get the user based on the ASP user id
    /// </summary>
    /// <param name="aspNetUserId"></param>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public UserDto FetchByAspNetUserId(Guid aspNetUserId, bool isActive = true)
    {
        var result = _context.User.FirstOrDefaultAsync(a => a.AspNetUserId == aspNetUserId && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("User data not found.");

        return ConvertEntityToDto(result.Result);
    }

    /// <summary>
    /// To get the user based on username
    /// </summary>
    /// <param name="username"></param>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public UserDto FetchByUserName(string username, bool isActive = true)
    {
        var result = _context.User.FirstOrDefaultAsync(a => a.Name.ToLower() == username.ToLower() && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("User data not found.");

        return ConvertEntityToDto(result.Result);
    }

    /// <summary>
    /// To check if the user exists by id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public bool IsExistsById(Guid id, bool isActive = true) => _context.User.Any(r => r.Id == id && r.IsActive == isActive);

    /// <summary>
    /// To check if the user exists by username
    /// </summary>
    /// <param name="id"></param>
    /// <param name="username"></param>
    /// <param name="isActive"></param>
    /// <returns></returns>
    public bool IsExistsByUsername(Guid id, string username, bool isActive = true) => _context.User.Any(r => r.Id != id && r.Name.ToLower() == username.ToLower() && r.IsActive == isActive);

    #endregion

    #region private Methods

    private static UserDto ConvertEntityToDto(User data)
    {
        return new UserDto
        {
            Id = data.Id,
            Name = data.Name,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            LastLoginDate = data.LastLoginDate,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}