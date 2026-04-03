using FluentValidation;
using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves the contents of a 'User' object to the database.
/// </summary>
[Serializable]
public class UserPersister(IUserDal userDal, IValidator<User> userValidator) : BusinessPersister<User>
{
    private readonly IUserDal _userDal = userDal;
    private readonly IValidator<User> _userValidator = userValidator;

    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'User' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="user">Instance of a 'User' object with properties containing values.</param>
    protected override void Insert(string accessToken, User user)
    {
        var userDto = new UserDto
        {
            Name = user.Name?.Trim(),
            Email = user.Email,
            PhoneNo = user.PhoneNo,
            AspNetUserId = user.AspNetUserId,
            LastLoginDate = user.LastLoginDate,
            IsActive = true,
            TransactedBy = user.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = user.Version,
            LogInfo = user.LogInfo
        };

        _userDal.Insert(userDto);
        user.Id = userDto.Id;
        user.TransactedDate = userDto.TransactedDate;
    }

    /// <summary>
    /// Updates contents of a 'User' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="user">Instance of a 'User' object with properties containing values.</param>
    protected override void Update(string accessToken, User user)
    {
        var userDto = new UserDto
        {
            Id = user.Id,
            Name = user.Name?.Trim(),
            Email = user.Email,
            PhoneNo = user.PhoneNo,
            LastLoginDate = user.LastLoginDate,
            IsActive = true,
            TransactedBy = user.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = user.Version
        };

        _userDal.Update(userDto);
        user.TransactedDate = userDto.TransactedDate;
    }

    /// <summary>
    /// Deletes 'User' object from database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="user">Id property of 'User' object is used to uniquly identify and delete perticular 'User'.</param>
    protected override void Delete(string accessToken, User user)
    {
        var userDto = new UserDto
        {
            Id = user.Id,
            IsActive = false,
            TransactedBy = user.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = user.Version
        };

        _userDal.Update(userDto);
        user.TransactedDate = userDto.TransactedDate;
    }

    protected override string GenerateDocumentNumber(string accessToken, User user) => string.Empty;

    #endregion

    #region Model Factory Mathods

    public User GetById(string accessToken, Guid id)
    {
        var data = _userDal.FetchById(id);

        var user = new User();

        user.Id = data.Id;
        user.Name = data.Name;
        user.Email = data.Email;
        user.PhoneNo = data.PhoneNo;
        user.IsActive = data.IsActive;
        user.TransactedBy = data.TransactedBy;
        user.TransactedDate = data.TransactedDate;
        user.Remark = data.Remark;
        user.LastChanged = data.LastChanged;
        user.Version = data.Version;
        return user;
    }

    public User GetByAspNetUserId(string accessToken, Guid aspNetUserId)
    {
        var data = _userDal.FetchByAspNetUserId(aspNetUserId);
        var user = User.NewUser();

        user.Id = data.Id;
        user.Name = data.Name;
        user.Email = data.Email;
        user.PhoneNo = data.PhoneNo;
        user.IsActive = data.IsActive;
        user.TransactedBy = data.TransactedBy;
        user.TransactedDate = data.TransactedDate;
        user.Remark = data.Remark;
        user.LastChanged = data.LastChanged;
        user.Version = data.Version;
        return user;
    }

    public User GetUserByUsername(string accessToken, string userName)
    {
        var data = _userDal.FetchByUserName(userName);

        var user = User.NewUser();

        user.Id = data.Id;
        user.Name = data.Name;
        user.Email = data.Email;
        user.PhoneNo = data.PhoneNo;
        user.IsActive = data.IsActive;
        user.TransactedBy = data.TransactedBy;
        user.TransactedDate = data.TransactedDate;
        user.Remark = data.Remark;
        user.LastChanged = data.LastChanged;
        user.Version = data.Version;
        return user;
    }

    public bool IsExistsById(string accessToken, Guid id) => _userDal.IsExistsById(id);

    public UserList GetList(string accessToken)
    {
        var userList = UserList.NewUserList();

        foreach (var user in _userDal.FetchList())
        {
            userList.Add(new User
            {
                Id = user.Id,
                Name = user.Name?.Trim(),
                Email = user.Email,
                PhoneNo = user.PhoneNo,
                LastLoginDate = user.LastLoginDate,
                IsActive = user.IsActive,
                TransactedBy = user.TransactedBy,
                TransactedDate = user.TransactedDate,
                Remark = user.Remark,
                LastChanged = user.LastChanged,
                Version = user.Version
            });
        }

        return userList;
    }

    #endregion

    #region Validate Method

    /// <summary>
    /// Validate method to validate 'Application User' object before 'Insert' and 'Update' operation.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="mode"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    /// 
    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, User user)
    {
        var retVal = base.Validate(accessToken, mode, user);

        if (mode != DbPersistenceModeEnum.Delete)
        {
            var results = _userValidator.Validate(user);

            foreach (var data in results.Errors)
                user.ErrorList.Add(new Error(ErrorType.ValidationError, data.ErrorMessage));

            retVal = results.IsValid;
        }

        if (retVal)
        {
            switch (mode)
            {
                case DbPersistenceModeEnum.Insert:
                case DbPersistenceModeEnum.Update:
                    if (_userDal.IsExistsByUsername(user.Id, user.Name))
                    {
                        user.ErrorList.Add(new Error(ErrorType.SystemError, "User already exists!"));
                        retVal = false;
                    }

                    break;
            }
        }

        return retVal;
    }

    #endregion
}