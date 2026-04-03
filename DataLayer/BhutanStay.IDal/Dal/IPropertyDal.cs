using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IPropertyDal : IFetch<PropertyDto>, IPersister<PropertyDto>
{
}