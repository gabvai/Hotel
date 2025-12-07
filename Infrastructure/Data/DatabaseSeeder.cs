using HotelApp.Domain.RoomTypes;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Data;

public static class DatabaseSeeder
{
	public static async Task SeedAsync(HotelDbContext context)
	{
		if (await context.KambarioTipai.AnyAsync())
		{
			return;
		}

		var roomTypes = new[]
		{
			new RoomType { Pavadinimas = "Dvivietis", Aprasymas = "Standartinis dvivietis kambarys", MaxVietu = 2, Kaina = 59.99m },
			new RoomType { Pavadinimas = "Liuksas", Aprasymas = "Prabangus kambarys su papildomais patogumais", MaxVietu = 3, Kaina = 109.99m },
			new RoomType { Pavadinimas = "Šeimyninis", Aprasymas = "Erdvus kambarys tinkamas šeimai", MaxVietu = 4, Kaina = 129.50m },
			new RoomType { Pavadinimas = "Vienvietis", Aprasymas = "Kompaktiškas vienvietis kambarys", MaxVietu = 1, Kaina = 45.00m }
		};

		context.KambarioTipai.AddRange(roomTypes);
		await context.SaveChangesAsync();
	}
}

