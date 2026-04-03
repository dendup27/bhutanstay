using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'PropertyAmenity' object to the database.
/// </summary>
[Serializable]
public class PropertyAmenityPersister(IPropertyAmenityDal propertyAmenityDal) : BusinessPersister<PropertyAmenity>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="propertyAmenity">Instance of a 'PropertyAmenity' object with properties containing values.</param>
    protected override void Insert(string accessToken, PropertyAmenity propertyAmenity)
    {
        var propertyAmenityDto = new PropertyAmenityDto
        {
            PropertyId = propertyAmenity.PropertyId,
            Name = propertyAmenity.Name,
            Description = propertyAmenity.Description,
            Icon = propertyAmenity.Icon,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = propertyAmenity.TransactedBy,
            Version = propertyAmenity.Version,
            LogInfo = propertyAmenity.LogInfo
        };

        propertyAmenityDal.Insert(propertyAmenityDto);
        propertyAmenity.Id = propertyAmenityDto.Id;
        propertyAmenity.LastChanged = propertyAmenityDto.LastChanged;
    }

    /// <summary>
    /// Updates contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="propertyAmenity">Instance of a 'PropertyAmenity' object with properties containing values.</param>
    protected override void Update(string accessToken, PropertyAmenity propertyAmenity)
    {
        var propertyAmenityDto = new PropertyAmenityDto
        {
            Id = propertyAmenity.Id,
            PropertyId = propertyAmenity.PropertyId,
            Name = propertyAmenity.Name,
            Description = propertyAmenity.Description,
            Icon = propertyAmenity.Icon,
            IsActive = true,
            TransactedBy = propertyAmenity.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = propertyAmenity.Version,
            LogInfo = propertyAmenity.LogInfo
        };

        propertyAmenityDal.Update(propertyAmenityDto);
        propertyAmenity.LastChanged = propertyAmenityDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="propertyAmenity">Instance of a 'PropertyAmenity' object with properties containing values.</param>
    protected override void Delete(string accessToken, PropertyAmenity propertyAmenity)
    {
        var propertyAmenityDto = new PropertyAmenityDto
        {
            Id = propertyAmenity.Id,
            IsActive = false,
            TransactedBy = propertyAmenity.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = propertyAmenity.Version,
            LogInfo = propertyAmenity.LogInfo,
            Remark = propertyAmenity.Remark
        };

        propertyAmenityDal.Delete(propertyAmenityDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, PropertyAmenity propertyAmenity) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, PropertyAmenity propertyAmenity) => base.Validate(accessToken, mode, propertyAmenity);

    #endregion

    #region Get Calls

    public PropertyAmenity GetById(Guid id)
    {
        var data = propertyAmenityDal.FetchById(id);

        return new PropertyAmenity
        {
            Id = data.Id,
            PropertyId = data.PropertyId,
            Name = data.Name,
            Description = data.Description,
            Icon = data.Icon,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public PropertyAmenityList GetList()
    {
        var propertyAmenityList = PropertyAmenityList.NewPropertyAmenityList();

        foreach (var data in propertyAmenityDal.FetchList())
        {
            propertyAmenityList.Add(new PropertyAmenity
            {
                Id = data.Id,
                PropertyId = data.PropertyId,
                Name = data.Name,
                Description = data.Description,
                Icon = data.Icon,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return propertyAmenityList;
    }

    public PropertyAmenityList GetListById(Guid id)
    {
        var propertyAmenityList = PropertyAmenityList.NewPropertyAmenityList();

        foreach (var data in propertyAmenityDal.FetchListById(id))
        {
            propertyAmenityList.Add(new PropertyAmenity
            {
                Id = data.Id,
                PropertyId = data.PropertyId,
                Name = data.Name,
                Description = data.Description,
                Icon = data.Icon,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return propertyAmenityList;
    }

    #endregion
}