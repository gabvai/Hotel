namespace HotelApp.Domain.Rooms;

public interface IRoomRepository
{
	IReadOnlyList<Room> GetAll();
}



