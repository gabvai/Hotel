using HotelApp.Domain.Reviews;
using HotelApp.Domain.Rooms;
using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Pages.Kambariai;

public sealed class PerziuraModel : PageModel
{
	private readonly HotelDbContext _context;

	public PerziuraModel(HotelDbContext context)
	{
		_context = context;
	}

	public int RoomId { get; set; }
	public Room? Room { get; set; }
	public List<ReviewInfo> Atsiliepimai { get; set; } = new();

	public async Task<IActionResult> OnGetAsync(int? id)
	{
		if (id == null)
		{
			return NotFound();
		}

		RoomId = id.Value;
		Room = await _context.Kambariai
			.Include(r => r.Tipas)
			.Include(r => r.Nuotraukos)
			.FirstOrDefaultAsync(r => r.KambarysID == id);

		if (Room == null)
		{
			return NotFound();
		}

		// Gauname atsiliepimus su įvertinimais ir naudotojais
		Atsiliepimai = await _context.Atsiliepimai
			.Where(a => a.KambarysID == id.Value)
			.Include(a => a.Naudotojas)
			.Include(a => a.Ivertinimai)
			.OrderByDescending(a => a.Data)
			.Select(a => new ReviewInfo
			{
				AtsiliepimasID = a.AtsiliepimasID,
				NaudotojasVardas = a.Naudotojas != null ? $"{a.Naudotojas.Vardas} {a.Naudotojas.Pavarde}" : "Anonimas",
				Komentaras = a.Komentaras,
				Nuotrauka = a.Nuotrauka,
				Data = a.Data,
				Ivertinimai = a.Ivertinimai.Select(i => new RatingInfo
				{
					Kriterijus = i.Kriterijus,
					Balas = i.Balas
				}).ToList()
			})
			.ToListAsync();

		return Page();
	}
}

public sealed class ReviewInfo
{
	public int AtsiliepimasID { get; set; }
	public string NaudotojasVardas { get; set; } = string.Empty;
	public string? Komentaras { get; set; }
	public string? Nuotrauka { get; set; }
	public DateTime Data { get; set; }
	public List<RatingInfo> Ivertinimai { get; set; } = new();
	
	public decimal VidutinisIvertinimas => Ivertinimai.Any() 
		? (decimal)Ivertinimai.Average(i => i.Balas) 
		: 0;
}

public sealed class RatingInfo
{
	public string Kriterijus { get; set; } = string.Empty;
	public int Balas { get; set; }
}



