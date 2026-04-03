using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'SeasonalPricing' object to the database.
/// </summary>
[Serializable]
public class SeasonalPricingPersister(ISeasonalPricingDal seasonalPricingDal) : BusinessPersister<SeasonalPricing>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'SeasonalPricing' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="seasonalPricing">Instance of a 'SeasonalPricing' object with properties containing values.</param>
    protected override void Insert(string accessToken, SeasonalPricing seasonalPricing)
    {
        var seasonalPricingDto = new SeasonalPricingDto
        {
            Name = seasonalPricing.Name,
            StartDate = seasonalPricing.StartDate,
            EndDate = seasonalPricing.EndDate,
            PriceMultiplier = seasonalPricing.PriceMultiplier,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = seasonalPricing.TransactedBy,
            Version = seasonalPricing.Version,
            LogInfo = seasonalPricing.LogInfo
        };

        seasonalPricingDal.Insert(seasonalPricingDto);
        seasonalPricing.Id = seasonalPricingDto.Id;
        seasonalPricing.LastChanged = seasonalPricingDto.LastChanged;
    }

    /// <summary>
    /// Updates contents of a 'SeasonalPricing' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="seasonalPricing">Instance of a 'SeasonalPricing' object with properties containing values.</param>
    protected override void Update(string accessToken, SeasonalPricing seasonalPricing)
    {
        var seasonalPricingDto = new SeasonalPricingDto
        {
            Id = seasonalPricing.Id,
            Name = seasonalPricing.Name,
            StartDate = seasonalPricing.StartDate,
            EndDate = seasonalPricing.EndDate,
            PriceMultiplier = seasonalPricing.PriceMultiplier,
            IsActive = true,
            TransactedBy = seasonalPricing.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = seasonalPricing.Version,
            LogInfo = seasonalPricing.LogInfo
        };

        seasonalPricingDal.Update(seasonalPricingDto);
        seasonalPricing.LastChanged = seasonalPricingDto.LastChanged;
    }

    /// <summary>
    /// Deletes contents of a 'SeasonalPricing' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="seasonalPricing">Instance of a 'SeasonalPricing' object with properties containing values.</param>
    protected override void Delete(string accessToken, SeasonalPricing seasonalPricing)
    {
        var seasonalPricingDto = new SeasonalPricingDto
        {
            Id = seasonalPricing.Id,
            IsActive = false,
            TransactedBy = seasonalPricing.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = seasonalPricing.Version,
            LogInfo = seasonalPricing.LogInfo,
            Remark = seasonalPricing.Remark
        };

        seasonalPricingDal.Delete(seasonalPricingDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, SeasonalPricing seasonalPricing) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, SeasonalPricing seasonalPricing) => base.Validate(accessToken, mode, seasonalPricing);

    #endregion

    #region Get Calls

    public SeasonalPricing GetById(Guid id)
    {
        var data = seasonalPricingDal.FetchById(id);

        return new SeasonalPricing
        {
            Id = data.Id,
            Name = data.Name,
            StartDate = data.StartDate,
            EndDate = data.EndDate,
            PriceMultiplier = data.PriceMultiplier,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public SeasonalPricingList GetList()
    {
        var seasonalPricingList = SeasonalPricingList.NewSeasonalPricingList();

        foreach (var data in seasonalPricingDal.FetchList())
        {
            seasonalPricingList.Add(new SeasonalPricing
            {
                Id = data.Id,
                Name = data.Name,
                StartDate = data.StartDate,
                EndDate = data.EndDate,
                PriceMultiplier = data.PriceMultiplier,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return seasonalPricingList;
    }
    
    public SeasonalPricingList GetListById(Guid id)
    {
        var seasonalPricingList = SeasonalPricingList.NewSeasonalPricingList();

        foreach (var data in seasonalPricingDal.FetchListById(id))
        {
            seasonalPricingList.Add(new SeasonalPricing
            {
                Id = data.Id,
                Name = data.Name,
                StartDate = data.StartDate,
                EndDate = data.EndDate,
                PriceMultiplier = data.PriceMultiplier,
                IsActive = data.IsActive,
                TransactedBy = data.TransactedBy,
                TransactedDate = data.TransactedDate,
                Remark = data.Remark,
                Version = data.Version,
                LastChanged = data.LastChanged
            });
        }

        return seasonalPricingList;
    }

    #endregion
}