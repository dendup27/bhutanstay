using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'UserRole' object to the database.
/// </summary>
[Serializable]
public class UserRolePersister(IUserRoleDal userRoleDal) : BusinessPersister<UserRole>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'UserRole' object with properties containing values.</param>
    protected override void Insert(string accessToken, UserRole data)
    {
        var userRoleDto = new UserRoleDto
        {
            UserId = data.UserId,
            RoleId = data.RoleId,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = data.TransactedBy,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        userRoleDal.Insert(userRoleDto);
        data.Id = userRoleDto.Id;
        data.LastChanged = userRoleDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'UserRole' object with properties containing values.</param>
    protected override void Update(string accessToken, UserRole data)
    {
        var userRoleDto = new UserRoleDto
        {
            Id = data.Id,
            UserId = data.UserId,
            RoleId = data.RoleId,
            IsActive = true,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        userRoleDal.Update(userRoleDto);
        data.LastChanged = userRoleDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'UserRole' object with properties containing values.</param>
    protected override void Delete(string accessToken, UserRole data)
    {
        var userRoleDto = new UserRoleDto
        {
            Id = data.Id,
            IsActive = false,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo,
            Remark = data.Remark
        };

        userRoleDal.Delete(userRoleDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, UserRole userRole) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, UserRole userRole) => base.Validate(accessToken, mode, userRole);

    #endregion

    #region Get Calls

    public UserRole GetById(Guid id)
    {
        var data = userRoleDal.FetchById(id);

        return new UserRole
        {
            Id = data.Id,
            UserId = data.UserId,
            RoleId = data.RoleId,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }
    public UserRole GetByUserId(Guid userId)
    {
        var data = userRoleDal.FetchByUserId(userId);

        return new UserRole
        {
            Id = data.Id,
            UserId = data.UserId,
            RoleId = data.RoleId,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public UserRoleList GetList()
    {
        var userRoleList = UserRoleList.NewUserRoleList();

        foreach (var data in userRoleDal.FetchList())
        {
            userRoleList.Add(new UserRole
            {
                Id = data.Id,
                UserId = data.UserId,
                RoleId = data.RoleId,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return userRoleList;
    }
    
    public UserRoleList GetListById(Guid id)
    {
        var userRoleList = UserRoleList.NewUserRoleList();

        foreach (var data in userRoleDal.FetchListById(id))
        {
            userRoleList.Add(new UserRole
            {
                Id = data.Id,
                UserId = data.UserId,
                RoleId = data.RoleId,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return userRoleList;
    }
    
    public UserRoleList GetListByUserId(Guid userId)
    {
        var userRoleList = UserRoleList.NewUserRoleList();

        foreach (var data in userRoleDal.FetchListByUserId(userId))
        {
            userRoleList.Add(new UserRole
            {
                Id = data.Id,
                UserId = data.UserId,
                RoleId = data.RoleId,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return userRoleList;
    }

    #endregion
}