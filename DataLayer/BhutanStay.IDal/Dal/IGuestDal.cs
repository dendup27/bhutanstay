using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IGuestDal : IFetch<GuestDto>, IPersister<GuestDto>
{
}