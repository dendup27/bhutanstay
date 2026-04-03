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
public class RefreshTokenDal(BhutanStayDbContext context) : IRefreshTokenDal
{
    private readonly BhutanStayDbContext _context = context;
    
    #region CURD

    public void Insert(RefreshTokenDto data)
    {
        data.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.Name;
        data.LogInfo.ClassName = GetType().Name;
        data.LogInfo.Layer = "Data Layer";

        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer...", data.LogInfo.MethodName);

        var newData = new TokenData
        {
            Id = data.Id,
            UserId = data.UserId,
            RefreshToken = data.RefreshToken,
            RefreshTokenExpiryDate = data.RefreshTokenExpiryDate,
            IsActive = true,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        _context.TokenData.Add(newData);
        _context.SaveChanges();

        data.Id = newData.Id;
        data.LastChanged = newData.LastChanged;
        LogManager.GetLogger().LogInformation(data.LogInfo, "Data Layer", data.LogInfo.MethodName);
    }

    public void Update(RefreshTokenDto item) => throw new NotImplementedException();

    public void Delete(RefreshTokenDto item) => throw new NotImplementedException();

    public async Task UpdateRefreshTokenAsync(RefreshTokenDto data)
    {
        var newData = _context.TokenData.FirstOrDefault(r => r.UserId == data.UserId);

        if (newData == null || newData.UserId == Guid.Empty)
        {
            newData = new TokenData
            {
                UserId = data.UserId,
                RefreshToken = data.RefreshToken,
                RefreshTokenExpiryDate = data.RefreshTokenExpiryDate,
                AccessTokenExpiryDate = data.AccessTokenExpiryDate,
                IsActive = true,
                TransactedBy = data.TransactedBy,
                LastChanged = data.LastChanged,
                Remark = data.Remark,
                Version = data.Version
            };

            _context.TokenData.Add(newData);
        }
        else
        {
            newData.UserId = data.UserId;
            newData.RefreshToken = data.RefreshToken;
            newData.RefreshTokenExpiryDate = data.RefreshTokenExpiryDate;
            newData.AccessTokenExpiryDate = data.AccessTokenExpiryDate;
            newData.IsActive = data.IsActive;
            newData.TransactedBy = data.TransactedBy;
            newData.LastChanged = data.LastChanged;
            newData.Remark = data.Remark;
            newData.Version = data.Version;
        }

        await _context.SaveChangesAsync();
        data.TransactedDate = newData.TransactedDate;
    }

    #endregion

    #region Fetch

    public RefreshTokenDto FetchByUserId(Guid userId, bool isActive = true)
    {
        var result = _context.TokenData.FirstOrDefaultAsync(a => a.Id == userId && a.IsActive == isActive);

        if (result.Result == null)
            throw new DataNotFoundException("Refresh token data not found.");

        return ConvertEntityToDto(result.Result);
    }

    #endregion

    #region Convert Entity to Dto

    private static RefreshTokenDto ConvertEntityToDto(TokenData data)
    {
        return new RefreshTokenDto
        {
            Id = data.Id,
            UserId = data.UserId,
            RefreshToken = data.RefreshToken,
            RefreshTokenExpiryDate = data.RefreshTokenExpiryDate,
            AccessTokenExpiryDate = data.AccessTokenExpiryDate,
            IsActive = data.IsActive,
            Remark = data.Remark,
            TransactedBy = data.TransactedBy,
            LastChanged = data.LastChanged,
            TransactedDate = data.TransactedDate
        };
    }

    #endregion
}