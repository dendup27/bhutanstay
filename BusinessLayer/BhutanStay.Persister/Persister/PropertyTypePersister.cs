using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'PropertyType' object to the database.
/// </summary>
[Serializable]
public class PropertyTypePersister(IPropertyTypeDal propertyTypeDal) : BusinessPersister<PropertyType>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'PropertyType' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="propertyType">Instance of a 'PropertyType' object with properties containing values.</param>
    protected override void Insert(string accessToken, PropertyType propertyType)
    {
        var propertyTypeDto = new PropertyTypeDto
        {
            Name = propertyType.Name,
            Description = propertyType.Description,
            Icon = propertyType.Icon,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = propertyType.TransactedBy,
            Version = propertyType.Version,
            LogInfo = propertyType.LogInfo
        };

        propertyTypeDal.Insert(propertyTypeDto);
        propertyType.Id = propertyTypeDto.Id;
        propertyType.LastChanged = propertyTypeDto.LastChanged;
    }

    /// <summary>
    /// Updates contents of a 'PropertyType' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="propertyType">Instance of a 'PropertyType' object with properties containing values.</param>
    protected override void Update(string accessToken, PropertyType propertyType)
    {
        var propertyTypeDto = new PropertyTypeDto
        {
            Id = propertyType.Id,
            Name = propertyType.Name,
            Description = propertyType.Description,
            Icon = propertyType.Icon,
            IsActive = true,
            TransactedBy = propertyType.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = propertyType.Version,
            LogInfo = propertyType.LogInfo
        };

        propertyTypeDal.Update(propertyTypeDto);
        propertyType.LastChanged = propertyTypeDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'PropertyType' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="propertyType">Instance of a 'PropertyType' object with properties containing values.</param>
    protected override void Delete(string accessToken, PropertyType propertyType)
    {
        var propertyTypeDto = new PropertyTypeDto
        {
            Id = propertyType.Id,
            IsActive = false,
            TransactedBy = propertyType.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = propertyType.Version,
            LogInfo = propertyType.LogInfo,
            Remark = propertyType.Remark
        };

        propertyTypeDal.Delete(propertyTypeDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, PropertyType propertyType) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, PropertyType propertyType) => base.Validate(accessToken, mode, propertyType);

    #endregion

    #region Get Calls

    public PropertyType GetById(Guid id)
    {
        var data = propertyTypeDal.FetchById(id);

        return new PropertyType
        {
            Id = data.Id,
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

    public PropertyTypeList GetList()
    {
        var propertyTypeList = PropertyTypeList.NewPropertyTypeList();

        foreach (var data in propertyTypeDal.FetchList())
        {
            propertyTypeList.Add(new PropertyType
            {
                Id = data.Id,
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

        return propertyTypeList;
    }

    public PropertyTypeList GetListById(Guid id)
    {
        var propertyTypeList = PropertyTypeList.NewPropertyTypeList();

        foreach (var data in propertyTypeDal.FetchListById(id))
        {
            propertyTypeList.Add(new PropertyType
            {
                Id = data.Id,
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

        return propertyTypeList;
    }

    #endregion
}