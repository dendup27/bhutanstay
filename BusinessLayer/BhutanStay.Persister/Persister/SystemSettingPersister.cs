using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'SystemSetting' object to the database.
/// </summary>
[Serializable]
public class SystemSettingPersister(ISystemSettingDal systemSettingDal) : BusinessPersister<SystemSetting>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'SystemSetting' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'SystemSetting' object with properties containing values.</param>
    protected override void Insert(string accessToken, SystemSetting data)
    {
        var systemSettingDto = new SystemSettingDto
        {
            Key = data.Key,
            Value = data.Value,
            TypeId = data.TypeId,
            CategoryId = data.CategoryId,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = data.TransactedBy,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        systemSettingDal.Insert(systemSettingDto);
        data.Id = systemSettingDto.Id;
        data.LastChanged = systemSettingDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of a 'SystemSetting' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'SystemSetting' object with properties containing values.</param>
    protected override void Update(string accessToken, SystemSetting data)
    {
        var systemSettingDto = new SystemSettingDto
        {
            Id = data.Id,
            Key = data.Key,
            Value = data.Value,
            TypeId = data.TypeId,
            CategoryId = data.CategoryId,
            IsActive = true,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        systemSettingDal.Update(systemSettingDto);
        data.LastChanged = systemSettingDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'SystemSetting' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="systemSetting">Instance of a 'SystemSetting' object with properties containing values.</param>
    protected override void Delete(string accessToken, SystemSetting systemSetting)
    {
        var systemSettingDto = new SystemSettingDto
        {
            Id = systemSetting.Id,
            IsActive = false,
            TransactedBy = systemSetting.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = systemSetting.Version,
            LogInfo = systemSetting.LogInfo,
            Remark = systemSetting.Remark
        };

        systemSettingDal.Delete(systemSettingDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, SystemSetting systemSetting) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, SystemSetting systemSetting) => base.Validate(accessToken, mode, systemSetting);

    #endregion

    #region Get Calls

    public SystemSetting GetById(Guid id)
    {
        var data = systemSettingDal.FetchById(id);

        return new SystemSetting
        {
            Id = data.Id,
            Key = data.Key,
            Value = data.Value,
            TypeId = data.TypeId,
            CategoryId = data.CategoryId,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public SystemSettingList GetList()
    {
        var systemSettingList = SystemSettingList.NewSystemSettingList();

        foreach (var data in systemSettingDal.FetchList())
        {
            systemSettingList.Add(new SystemSetting
            {
                Id = data.Id,
                Key = data.Key,
                Value = data.Value,
                TypeId = data.TypeId,
                CategoryId = data.CategoryId,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return systemSettingList;
    }

    public SystemSettingList GetListById(Guid id)
    {
        var systemSettingList = SystemSettingList.NewSystemSettingList();

        foreach (var data in systemSettingDal.FetchListById(id))
        {
            systemSettingList.Add(new SystemSetting
            {
                Id = data.Id,
                Key = data.Key,
                Value = data.Value,
                TypeId = data.TypeId,
                CategoryId = data.CategoryId,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return systemSettingList;
    }

    #endregion
}