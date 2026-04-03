using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Enums;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'Property' object to the database.
/// </summary>
[Serializable]
public class PropertyPersister(IPropertyDal propertyDal) : BusinessPersister<Property>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'Property' object with properties containing values.</param>
    protected override void Insert(string accessToken, Property data)
    {
        var propertyDto = new PropertyDto
        {
            OwnerId = data.OwnerId,
            PropertyTypeId = data.PropertyTypeId,
            Name = data.Name,
            Description = data.Description,
            Address = data.Address,
            City = data.City,
            Country = data.Country,
            StatusId = (int)PropertyStatusEnum.Pending,
            Icon = data.Icon,
            Rating = data.Rating,
            ReviewCount = data.ReviewCount,
            CommissionRate = data.CommissionRate,
            EmailAddress = data.EmailAddress,
            PhoneNo = data.PhoneNo,
            CheckinDate = data.CheckinDate,
            CheckoutDate = data.CheckoutDate,
            RejectionReason = data.RejectionReason,
            ApprovalDate = data.ApprovalDate,
            AccountName = data.AccountName,
            AccountNo = data.AccountNo,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = data.TransactedBy,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        propertyDal.Insert(propertyDto);
        data.Id = propertyDto.Id;
        data.LastChanged = propertyDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'Property' object with properties containing values.</param>
    protected override void Update(string accessToken, Property data)
    {
        var propertyDto = new PropertyDto
        {
            Id = data.Id,
            OwnerId = data.OwnerId,
            PropertyTypeId = data.PropertyTypeId,
            Name = data.Name,
            Description = data.Description,
            Address = data.Address,
            City = data.City,
            Country = data.Country,
            StatusId = data.StatusId,
            Icon = data.Icon,
            Rating = data.Rating,
            ReviewCount = data.ReviewCount,
            CommissionRate = data.CommissionRate,
            EmailAddress = data.EmailAddress,
            PhoneNo = data.PhoneNo,
            CheckinDate = data.CheckinDate,
            CheckoutDate = data.CheckoutDate,
            RejectionReason = data.RejectionReason,
            ApprovalDate = data.ApprovalDate,
            AccountName = data.AccountName,
            AccountNo = data.AccountNo,
            IsActive = true,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        propertyDal.Update(propertyDto);
        data.LastChanged = propertyDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="property">Instance of a 'Property' object with properties containing values.</param>
    protected override void Delete(string accessToken, Property property)
    {
        var propertyDto = new PropertyDto
        {
            Id = property.Id,
            IsActive = false,
            TransactedBy = property.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = property.Version,
            LogInfo = property.LogInfo,
            Remark = property.Remark
        };

        propertyDal.Delete(propertyDto);
    }

    /// <summary>
    /// Approve the property by the admin
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="property"></param>
    public void Approve(string accessToken, Property property)
    {
        var propertyDto = propertyDal.FetchById(property.Id);

        propertyDto.StatusId = (int)PropertyStatusEnum.Approved;
        propertyDto.ApprovalDate = DateTimeHelper.CurrentDateTime;
        propertyDto.TransactedBy = property.TransactedBy;
        propertyDto.LogInfo = property.LogInfo;

        propertyDal.Update(propertyDto);
    }

    /// <summary>
    /// Reject the property by the admin
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="property"></param>
    public void Reject(string accessToken, Property property)
    {
        var propertyDto = propertyDal.FetchById(property.Id);

        propertyDto.StatusId = (int)PropertyStatusEnum.Rejected;
        propertyDto.RejectionReason = property.RejectionReason;
        propertyDto.TransactedBy = property.TransactedBy;
        propertyDto.LogInfo = property.LogInfo;

        propertyDal.Update(propertyDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, Property property) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, Property property) => base.Validate(accessToken, mode, property);

    #endregion

    #region Get Calls

    public Property GetById(Guid id)
    {
        var data = propertyDal.FetchById(id);

        return new Property
        {
            Id = data.Id,
            OwnerId = data.OwnerId,
            PropertyTypeId = data.PropertyTypeId,
            Name = data.Name,
            Description = data.Description,
            Address = data.Address,
            City = data.City,
            Country = data.Country,
            StatusId = data.StatusId,
            Icon = data.Icon,
            Rating = data.Rating,
            ReviewCount = data.ReviewCount,
            CommissionRate = data.CommissionRate,
            EmailAddress = data.EmailAddress,
            PhoneNo = data.PhoneNo,
            CheckinDate = data.CheckinDate,
            CheckoutDate = data.CheckoutDate,
            RejectionReason = data.RejectionReason,
            ApprovalDate = data.ApprovalDate,
            AccountName = data.AccountName,
            AccountNo = data.AccountNo,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public PropertyList GetList()
    {
        var propertyList = PropertyList.NewPropertyList();

        foreach (var data in propertyDal.FetchList())
        {
            propertyList.Add(new Property
            {
                Id = data.Id,
                OwnerId = data.OwnerId,
                PropertyTypeId = data.PropertyTypeId,
                Name = data.Name,
                Description = data.Description,
                Address = data.Address,
                City = data.City,
                Country = data.Country,
                StatusId = data.StatusId,
                Icon = data.Icon,
                Rating = data.Rating,
                ReviewCount = data.ReviewCount,
                CommissionRate = data.CommissionRate,
                EmailAddress = data.EmailAddress,
                PhoneNo = data.PhoneNo,
                CheckinDate = data.CheckinDate,
                CheckoutDate = data.CheckoutDate,
                RejectionReason = data.RejectionReason,
                ApprovalDate = data.ApprovalDate,
                AccountName = data.AccountName,
                AccountNo = data.AccountNo,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return propertyList;
    }

    public PropertyList GetListById(Guid id)
    {
        var propertyList = PropertyList.NewPropertyList();

        foreach (var data in propertyDal.FetchListById(id))
        {
            propertyList.Add(new Property
            {
                Id = data.Id,
                OwnerId = data.OwnerId,
                PropertyTypeId = data.PropertyTypeId,
                Name = data.Name,
                Description = data.Description,
                Address = data.Address,
                City = data.City,
                Country = data.Country,
                StatusId = data.StatusId,
                Icon = data.Icon,
                Rating = data.Rating,
                ReviewCount = data.ReviewCount,
                CommissionRate = data.CommissionRate,
                EmailAddress = data.EmailAddress,
                PhoneNo = data.PhoneNo,
                CheckinDate = data.CheckinDate,
                CheckoutDate = data.CheckoutDate,
                RejectionReason = data.RejectionReason,
                ApprovalDate = data.ApprovalDate,
                AccountName = data.AccountName,
                AccountNo = data.AccountNo,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return propertyList;
    }

    #endregion
}