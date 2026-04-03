using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'Owner' object to the database.
/// </summary>
[Serializable]
public class OwnerPersister(IOwnerDal ownerDal) : BusinessPersister<Owner>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts the contents of the 'Owner' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of the 'Owner' object with properties containing values.</param>
    protected override void Insert(string accessToken, Owner data)
    {
        var ownerDto = new OwnerDto
        {
            Name = data.Name,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            Address = data.Address,
            AvatarUrl = data.AvatarUrl,
            StatusId = data.StatusId,
            DocumentUrl = data.DocumentUrl,
            RejectionReason = data.RejectionReason,
            VerificationDate = data.VerificationDate,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = data.TransactedBy,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        ownerDal.Insert(ownerDto);
        data.Id = ownerDto.Id;
        data.LastChanged = ownerDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of the 'Owner' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of the 'Owner' object with properties containing values.</param>
    protected override void Update(string accessToken, Owner data)
    {
        var ownerDto = new OwnerDto
        {
            Id = data.Id,
            Name = data.Name,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            Address = data.Address,
            AvatarUrl = data.AvatarUrl,
            StatusId = data.StatusId,
            DocumentUrl = data.DocumentUrl,
            RejectionReason = data.RejectionReason,
            VerificationDate = data.VerificationDate,
            IsActive = true,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        ownerDal.Update(ownerDto);
        data.LastChanged = ownerDto.LastChanged;
    }

    /// <summary>
    /// Deletes the contents of an 'Owner' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of an 'Owner' object with properties containing values.</param>
    protected override void Delete(string accessToken, Owner data)
    {
        var ownerDto = new OwnerDto
        {
            Id = data.Id,
            IsActive = false,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo,
            Remark = data.Remark
        };

        ownerDal.Delete(ownerDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, Owner owner) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, Owner owner) => base.Validate(accessToken, mode, owner);

    #endregion

    #region Get Calls

    public Owner GetById(Guid id)
    {
        var data = ownerDal.FetchById(id);

        return new Owner
        {
            Id = data.Id,
            Name = data.Name,
            Email = data.Email,
            PhoneNo = data.PhoneNo,
            Address = data.Address,
            AvatarUrl = data.AvatarUrl,
            StatusId = data.StatusId,
            DocumentUrl = data.DocumentUrl,
            RejectionReason = data.RejectionReason,
            VerificationDate = data.VerificationDate,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public OwnerList GetList()
    {
        var ownerList = OwnerList.NewOwnerList();

        foreach (var data in ownerDal.FetchList())
        {
            ownerList.Add(new Owner
            {
                Id = data.Id,
                Name = data.Name,
                Email = data.Email,
                PhoneNo = data.PhoneNo,
                Address = data.Address,
                AvatarUrl = data.AvatarUrl,
                StatusId = data.StatusId,
                DocumentUrl = data.DocumentUrl,
                RejectionReason = data.RejectionReason,
                VerificationDate = data.VerificationDate,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return ownerList;
    }

    public OwnerList GetListById(Guid id)
    {
        var ownerList = OwnerList.NewOwnerList();

        foreach (var data in ownerDal.FetchListById(id))
        {
            ownerList.Add(new Owner
            {
                Id = data.Id,
                Name = data.Name,
                Email = data.Email,
                PhoneNo = data.PhoneNo,
                Address = data.Address,
                AvatarUrl = data.AvatarUrl,
                StatusId = data.StatusId,
                DocumentUrl = data.DocumentUrl,
                RejectionReason = data.RejectionReason,
                VerificationDate = data.VerificationDate,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return ownerList;
    }

    #endregion
}