using BhutanStay.IDal.Base;
using BhutanStay.IDal.Dto;

namespace BhutanStay.IDal.Dal;

public interface IRoomDal : IFetch<RoomDto>, IPersister<RoomDto>
{
    List<RoomDto> SearchRoomListByFilters(string cityName, string countryName, DateTime? checkinDate, DateTime? checkoutDate, int roomCapacity, bool isActive = true);
}