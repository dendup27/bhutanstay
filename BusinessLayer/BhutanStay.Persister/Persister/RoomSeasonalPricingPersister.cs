using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

/// <summary>
/// Class that saves contents of the 'RoomSeasonalPricing' object to the database.
/// </summary>
[Serializable]
public class RoomSeasonalPricingPersister(IRoomSeasonalPricingDal seasonalPricingDal) : BusinessPersister<RoomSeasonalPricing>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts the contents of a 'RoomSeasonalPricing' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'RoomSeasonalPricing' object with properties containing values.</param>
    protected override void Insert(string accessToken, RoomSeasonalPricing data)
    {
        var seasonalPricingDto = new RoomSeasonalPricingDto
        {
            SeasonalPricingId = data.SeasonalPricingId,
            RoomId = data.RoomId,
            Price = data.Price,
            IsActive = true,
            LastChanged = DateTimeHelper.CurrentDateTime,
            TransactedBy = data.TransactedBy,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        seasonalPricingDal.Insert(seasonalPricingDto);
        data.Id = seasonalPricingDto.Id;
        data.LastChanged = seasonalPricingDto.LastChanged;
    }

    /// <summary>
    /// Updates the contents of a 'RoomSeasonalPricing' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'RoomSeasonalPricing' object with properties containing values.</param>
    protected override void Update(string accessToken, RoomSeasonalPricing data)
    {
        var seasonalPricingDto = new RoomSeasonalPricingDto
        {
            Id = data.Id,
            SeasonalPricingId = data.SeasonalPricingId,
            RoomId = data.RoomId,
            Price = data.Price,
            IsActive = true,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo
        };

        seasonalPricingDal.Update(seasonalPricingDto);
        data.LastChanged = seasonalPricingDto.LastChanged;
    }

    /// <summary>
    /// Deletes the contents of a 'RoomSeasonalPricing' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="data">Instance of a 'RoomSeasonalPricing' object with properties containing values.</param>
    protected override void Delete(string accessToken, RoomSeasonalPricing data)
    {
        var seasonalPricingDto = new RoomSeasonalPricingDto
        {
            Id = data.Id,
            IsActive = false,
            TransactedBy = data.TransactedBy,
            LastChanged = DateTimeHelper.CurrentDateTime,
            Version = data.Version,
            LogInfo = data.LogInfo,
            Remark = data.Remark
        };

        seasonalPricingDal.Delete(seasonalPricingDto);
    }

    protected override string GenerateDocumentNumber(string accessToken, RoomSeasonalPricing seasonalPricing) => string.Empty;

    #endregion

    #region Validate Method

    public override bool Validate(string accessToken, DbPersistenceModeEnum mode, RoomSeasonalPricing seasonalPricing) => base.Validate(accessToken, mode, seasonalPricing);

    #endregion

    #region Get Calls

    public RoomSeasonalPricing GetById(Guid id)
    {
        var data = seasonalPricingDal.FetchById(id);

        return new RoomSeasonalPricing
        {
            Id = data.Id,
            SeasonalPricingId = data.SeasonalPricingId,
            RoomId = data.RoomId,
            Price = data.Price,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            Version = data.Version,
            LastChanged = data.LastChanged
        };
    }

    public RoomSeasonalPricingList GetList()
    {
        var seasonalPricingList = RoomSeasonalPricingList.NewRoomSeasonalPricingList();

        foreach (var data in seasonalPricingDal.FetchList())
        {
            seasonalPricingList.Add(new RoomSeasonalPricing
            {
                Id = data.Id,
                SeasonalPricingId = data.SeasonalPricingId,
                RoomId = data.RoomId,
                Price = data.Price,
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

    public RoomSeasonalPricingList GetListById(Guid id)
    {
        var seasonalPricingList = RoomSeasonalPricingList.NewRoomSeasonalPricingList();

        foreach (var data in seasonalPricingDal.FetchListById(id))
        {
            seasonalPricingList.Add(new RoomSeasonalPricing
            {
                Id = data.Id,
                SeasonalPricingId = data.SeasonalPricingId,
                RoomId = data.RoomId,
                Price = data.Price,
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