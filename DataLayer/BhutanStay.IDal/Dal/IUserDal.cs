using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IUserDal : IFetch<UserDto>, IPersister<UserDto>
{
    #region Public Method Declartions

    UserDto FetchByAspNetUserId(Guid aspNetUserId, bool isActive = true);

    UserDto FetchByUserName(string userName, bool isActive = true);

    bool IsExistsById(Guid id, bool isActive = true);

    bool IsExistsByUsername(Guid id, string username, bool isActive = true);
    
    #endregion
}