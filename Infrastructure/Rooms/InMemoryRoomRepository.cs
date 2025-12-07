using HotelApp.Domain.Rooms;
using HotelApp.Domain.RoomTypes;

namespace HotelApp.Infrastructure.Rooms;

public sealed class InMemoryRoomRepository : IRoomRepository
{
	private static readonly IReadOnlyList<Room> Rooms = new List<Room>
	{
		new Room 
		{ 
			Pavadinimas = "Standartinis", 
			Aprasymas = "Patogus dvivietis kambarys", 
			VietuSkaicius = 2, 
			KainaParai = 59.99m, 
			YraBalkonas = false, 
			TipasID = 1,
			Aukstas = 2, 
			BedCount = 2, 
			SizeSquareMeters = 18, 
			HasSeaView = false, 
			RenovationDate = new DateTime(2022,5,1),
			Tipas = new RoomType { TipasID = 1, Pavadinimas = "Dvivietis", MaxVietu = 2, Kaina = 59.99m }
		},
		new Room 
		{ 
			Pavadinimas = "Liuksas", 
			Aprasymas = "Erdvus kambarys su balkonu", 
			VietuSkaicius = 3, 
			KainaParai = 109.99m, 
			YraBalkonas = true, 
			TipasID = 2,
			Aukstas = 5, 
			BedCount = 2, 
			SizeSquareMeters = 28, 
			HasSeaView = true, 
			RenovationDate = new DateTime(2024,3,15),
			Tipas = new RoomType { TipasID = 2, Pavadinimas = "Liuksas", MaxVietu = 3, Kaina = 109.99m }
		},
		new Room 
		{ 
			Pavadinimas = "Šeimyninis", 
			Aprasymas = "Tinka šeimai iki 4 asmenų", 
			VietuSkaicius = 4, 
			KainaParai = 129.50m, 
			YraBalkonas = true, 
			TipasID = 3,
			Aukstas = 3, 
			BedCount = 4, 
			SizeSquareMeters = 32, 
			HasSeaView = false, 
			RenovationDate = null,
			Tipas = new RoomType { TipasID = 3, Pavadinimas = "Šeimyninis", MaxVietu = 4, Kaina = 129.50m }
		}
	};

	public IReadOnlyList<Room> GetAll() => Rooms;
}



