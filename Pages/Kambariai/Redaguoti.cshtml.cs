using HotelApp.Domain.Photos;
using HotelApp.Domain.Rooms;
using HotelApp.Infrastructure.Authorization;
using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelApp.Pages.Kambariai;

public sealed class RedaguotiModel : PageModel
{
	private readonly HotelDbContext _context;

	public RedaguotiModel(HotelDbContext context)
	{
		_context = context;
	}

	[BindProperty]
	public int RoomId { get; set; }
	public Room? Room { get; set; }
	public List<SelectListItem> RoomTypes { get; set; } = new();

	[BindProperty]
	[Required(ErrorMessage = "Pavadinimas yra privalomas")]
	public string Pavadinimas { get; set; } = string.Empty;

	[BindProperty]
	public string? Aprasymas { get; set; }

	[BindProperty]
	[Required(ErrorMessage = "Kambario tipas yra privalomas")]
	public int TipasID { get; set; }

	[BindProperty]
	[Required(ErrorMessage = "Kaina yra privaloma")]
	[Range(0.01, double.MaxValue, ErrorMessage = "Kaina turi būti didesnė už 0")]
	public decimal KainaParai { get; set; }

	[BindProperty]
	[Required(ErrorMessage = "Vietų skaičius yra privalomas")]
	[Range(1, int.MaxValue, ErrorMessage = "Vietų skaičius turi būti bent 1")]
	public int VietuSkaicius { get; set; }

	[BindProperty]
	[Required(ErrorMessage = "Aukštas yra privalomas")]
	[Range(1, int.MaxValue, ErrorMessage = "Aukštas turi būti bent 1")]
	public int Aukstas { get; set; }

	[BindProperty]
	public bool YraBalkonas { get; set; }

	[BindProperty]
	[Required]
	public string Busena { get; set; } = "Laisvas";

	[BindProperty]
	public List<string> NuotraukuUrl { get; set; } = new();

	public List<Photo> EsamosNuotraukos { get; set; } = new();

	public string? ErrorMessage { get; set; }
	public string? SuccessMessage { get; set; }

	public async Task<IActionResult> OnGetAsync(int? id)
	{
		if (!HttpContext.IsDarbuotojas())
		{
			return RedirectToPage("/Index");
		}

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

		Pavadinimas = Room.Pavadinimas;
		Aprasymas = Room.Aprasymas;
		TipasID = Room.TipasID;
		KainaParai = Room.KainaParai;
		VietuSkaicius = Room.VietuSkaicius;
		Aukstas = Room.Aukstas;
		YraBalkonas = Room.YraBalkonas;
		Busena = Room.Busena;
		EsamosNuotraukos = Room.Nuotraukos.ToList();

		await LoadRoomTypesAsync();
		return Page();
	}

	public async Task<IActionResult> OnPostAsync()
	{
		if (!HttpContext.IsDarbuotojas())
		{
			return RedirectToPage("/Index");
		}

		if (RoomId == 0)
		{
			return NotFound();
		}

		if (!ModelState.IsValid)
		{
			Room = await _context.Kambariai
				.Include(r => r.Tipas)
				.Include(r => r.Nuotraukos)
				.FirstOrDefaultAsync(r => r.KambarysID == RoomId);
			EsamosNuotraukos = Room?.Nuotraukos.ToList() ?? new();
			await LoadRoomTypesAsync();
			return Page();
		}

		Room = await _context.Kambariai.FindAsync(RoomId);
		if (Room == null)
		{
			return NotFound();
		}

		Room.Pavadinimas = Pavadinimas;
		Room.Aprasymas = Aprasymas;
		Room.TipasID = TipasID;
		Room.KainaParai = KainaParai;
		Room.VietuSkaicius = VietuSkaicius;
		Room.Aukstas = Aukstas;
		Room.YraBalkonas = YraBalkonas;
		Room.Busena = Busena;

		await _context.SaveChangesAsync();

		if (NuotraukuUrl != null && NuotraukuUrl.Any())
		{
			foreach (var url in NuotraukuUrl.Where(u => !string.IsNullOrWhiteSpace(u)))
			{
				var photo = new Photo
				{
					KambarysID = RoomId,
					Url = url.Trim()
				};
				_context.Nuotraukos.Add(photo);
			}
			await _context.SaveChangesAsync();
		}

		Room = await _context.Kambariai
			.Include(r => r.Tipas)
			.Include(r => r.Nuotraukos)
			.FirstOrDefaultAsync(r => r.KambarysID == RoomId);
		EsamosNuotraukos = Room?.Nuotraukos.ToList() ?? new();

		SuccessMessage = "Kambarys sėkmingai atnaujintas!";
		await LoadRoomTypesAsync();
		return Page();
	}

	private async Task LoadRoomTypesAsync()
	{
		var types = await _context.KambarioTipai.ToListAsync();
		RoomTypes = types.Select(t => new SelectListItem
		{
			Value = t.TipasID.ToString(),
			Text = t.Pavadinimas,
			Selected = t.TipasID == TipasID
		}).ToList();
	}
}



