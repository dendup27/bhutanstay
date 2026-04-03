using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IOwnerDal : IFetch<OwnerDto>, IPersister<OwnerDto>
{
}