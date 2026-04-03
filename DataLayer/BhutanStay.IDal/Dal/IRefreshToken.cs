using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IRefreshTokenDal : IPersister<RefreshTokenDto>
{
    Task UpdateRefreshTokenAsync(RefreshTokenDto item);

    RefreshTokenDto FetchByUserId(Guid userId, bool isActive = true);
}