using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IBookingDal : IFetch<BookingDto>, IPersister<BookingDto>
{
    int FetchMaxBookingNo(bool isActive = true);
}