using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface ISeasonalPricingDal : IFetch<SeasonalPricingDto>, IPersister<SeasonalPricingDto>
{
}