using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IUserRoleDal : IFetch<UserRoleDto>, IPersister<UserRoleDto>
{
    UserRoleDto FetchByUserId(Guid userId, bool isActive = true);
    
    List<UserRoleDto> FetchListByUserId(Guid userId, bool isActive = true);
}