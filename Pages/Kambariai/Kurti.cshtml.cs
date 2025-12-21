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

public sealed class KurtiModel : PageModel
{
	private readonly HotelDbContext _context;

	public KurtiModel(HotelDbContext context)
	{
		_context = context;
	}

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

	public string? ErrorMessage { get; set; }
	public string? SuccessMessage { get; set; }

	public async Task<IActionResult> OnGetAsync()
	{
		if (!HttpContext.IsDarbuotojas())
		{
			return RedirectToPage("/Index");
		}

		await LoadRoomTypesAsync();
		return Page();
	}

	public async Task<IActionResult> OnPostAsync()
	{
		if (!HttpContext.IsDarbuotojas())
		{
			return RedirectToPage("/Index");
		}

		if (!ModelState.IsValid)
		{
			await LoadRoomTypesAsync();
			return Page();
		}

		var room = new Room
		{
			Pavadinimas = Pavadinimas,
			Aprasymas = Aprasymas,
			TipasID = TipasID,
			KainaParai = KainaParai,
			VietuSkaicius = VietuSkaicius,
			Aukstas = Aukstas,
			YraBalkonas = YraBalkonas,
			Busena = Busena
		};

		_context.Kambariai.Add(room);
		await _context.SaveChangesAsync();

		if (NuotraukuUrl != null && NuotraukuUrl.Any())
		{
			foreach (var url in NuotraukuUrl.Where(u => !string.IsNullOrWhiteSpace(u)))
			{
				var photo = new Photo
				{
					KambarysID = room.KambarysID,
					Url = url.Trim()
				};
				_context.Nuotraukos.Add(photo);
			}
			await _context.SaveChangesAsync();
		}

		SuccessMessage = "Kambarys sėkmingai sukurtas!";
		
		Pavadinimas = string.Empty;
		Aprasymas = null;
		TipasID = 0;
		KainaParai = 0;
		VietuSkaicius = 0;
		Aukstas = 0;
		YraBalkonas = false;
		Busena = "Laisvas";

		await LoadRoomTypesAsync();
		return Page();
	}

	private async Task LoadRoomTypesAsync()
	{
		var types = await _context.KambarioTipai.ToListAsync();
		RoomTypes = types.Select(t => new SelectListItem
		{
			Value = t.TipasID.ToString(),
			Text = t.Pavadinimas
		}).ToList();
	}
}



