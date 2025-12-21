using HotelApp.Domain.Reviews;
using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelApp.Pages.Atsiliepimai;

public sealed class KurtiModel : PageModel
{
	private readonly HotelDbContext _context;

	public KurtiModel(HotelDbContext context)
	{
		_context = context;
	}

	[BindProperty]
	public KurtiViewModel ViewModel { get; set; } = new();

	public List<RezervacijaInfo> Rezervacijos { get; set; } = new();

	public async Task<IActionResult> OnGetAsync(int? kambarysId, int? rezervacijaId)
	{
		var userIdStr = HttpContext.Session.GetString("UserId");
		if (string.IsNullOrEmpty(userIdStr))
		{
			return RedirectToPage("/Paskyros/Prisijungti");
		}

		var userId = int.Parse(userIdStr);

		// Jei nurodytas kambarys ID, nustatome jį
		if (kambarysId.HasValue)
		{
			ViewModel.KambarysID = kambarysId.Value;
		}

		// Jei nurodytas rezervacijos ID, nustatome jį
		if (rezervacijaId.HasValue)
		{
			ViewModel.RezervacijaID = rezervacijaId.Value;
		}

		// Gauname vartotojo rezervacijas
		var query = _context.Rezervacijos
			.Where(r => r.NaudotojasID == userId);

		// Jei nurodytas kambarys ID, filtruojame pagal jį
		if (kambarysId.HasValue)
		{
			query = query.Where(r => r.KambarysID == kambarysId.Value);
		}

		Rezervacijos = await query
			.Include(r => r.Kambarys)
			.Include(r => r.AplankymoLaikotarpis)
			.Select(r => new RezervacijaInfo
			{
				RezervacijaID = r.RezervacijaID,
				KambarysID = r.KambarysID,
				KambarioPavadinimas = r.Kambarys != null ? r.Kambarys.Pavadinimas : "Nežinomas",
				RezervacijosData = r.RezervacijosData,
				AtvykimoData = r.AplankymoLaikotarpis != null ? r.AplankymoLaikotarpis.AtvykimoData : (DateTime?)null,
				IsvykimoData = r.AplankymoLaikotarpis != null ? r.AplankymoLaikotarpis.IsvykimoData : (DateTime?)null
			})
			.OrderByDescending(r => r.RezervacijosData)
			.ToListAsync();

		return Page();
	}

	public async Task<IActionResult> OnPostAsync()
	{
		var userIdStr = HttpContext.Session.GetString("UserId");
		if (string.IsNullOrEmpty(userIdStr))
		{
			return RedirectToPage("/Paskyros/Prisijungti");
		}

		var userId = int.Parse(userIdStr);

		if (!ModelState.IsValid)
		{
			// Perkrauname rezervacijas
			Rezervacijos = await _context.Rezervacijos
				.Where(r => r.NaudotojasID == userId)
				.Include(r => r.Kambarys)
				.Include(r => r.AplankymoLaikotarpis)
				.Select(r => new RezervacijaInfo
				{
					RezervacijaID = r.RezervacijaID,
					KambarysID = r.KambarysID,
					KambarioPavadinimas = r.Kambarys != null ? r.Kambarys.Pavadinimas : "Nežinomas",
					RezervacijosData = r.RezervacijosData,
					AtvykimoData = r.AplankymoLaikotarpis != null ? r.AplankymoLaikotarpis.AtvykimoData : (DateTime?)null,
					IsvykimoData = r.AplankymoLaikotarpis != null ? r.AplankymoLaikotarpis.IsvykimoData : (DateTime?)null
				})
				.OrderByDescending(r => r.RezervacijosData)
				.ToListAsync();
			return Page();
		}

		// Patikriname, ar rezervacija priklauso vartotojui
		var rezervacija = await _context.Rezervacijos
			.FirstOrDefaultAsync(r => r.RezervacijaID == ViewModel.RezervacijaID && r.NaudotojasID == userId);

		if (rezervacija == null)
		{
			ModelState.AddModelError("", "Rezervacija nerasta arba nepriklauso jums.");
			Rezervacijos = await _context.Rezervacijos
				.Where(r => r.NaudotojasID == userId)
				.Include(r => r.Kambarys)
				.Include(r => r.AplankymoLaikotarpis)
				.Select(r => new RezervacijaInfo
				{
					RezervacijaID = r.RezervacijaID,
					KambarysID = r.KambarysID,
					KambarioPavadinimas = r.Kambarys != null ? r.Kambarys.Pavadinimas : "Nežinomas",
					RezervacijosData = r.RezervacijosData,
					AtvykimoData = r.AplankymoLaikotarpis != null ? r.AplankymoLaikotarpis.AtvykimoData : (DateTime?)null,
					IsvykimoData = r.AplankymoLaikotarpis != null ? r.AplankymoLaikotarpis.IsvykimoData : (DateTime?)null
				})
				.OrderByDescending(r => r.RezervacijosData)
				.ToListAsync();
			return Page();
		}

		// Sukuriame atsiliepimą
		var atsiliepimas = new Review
		{
			NaudotojasID = userId,
			RezervacijaID = ViewModel.RezervacijaID,
			KambarysID = rezervacija.KambarysID,
			Komentaras = ViewModel.Komentaras,
			Nuotrauka = ViewModel.Nuotrauka,
			Data = DateTime.Now
		};

		_context.Atsiliepimai.Add(atsiliepimas);
		await _context.SaveChangesAsync();

		// Sukuriame įvertinimus kiekvienam kriterijui
		var kriterijai = new[] { "Svara", "Aptarnavimas", "Patogumai" };
		var balai = new[]
		{
			ViewModel.SvaraBalas,
			ViewModel.AptarnavimasBalas,
			ViewModel.PatogumaiBalas
		};

		for (int i = 0; i < kriterijai.Length; i++)
		{
			var balas = balai[i];
			if (balas.HasValue && balas.Value >= 1 && balas.Value <= 5)
			{
				var ivertinimas = new Rating
				{
					AtsiliepimasID = atsiliepimas.AtsiliepimasID,
					Kriterijus = kriterijai[i],
					Balas = balas.Value
				};
				_context.Ivertinimai.Add(ivertinimas);
			}
		}

		await _context.SaveChangesAsync();

		return RedirectToPage("/Kambariai/Perziura", new { id = rezervacija.KambarysID });
	}
}

public sealed class KurtiViewModel
{
	[Required(ErrorMessage = "Rezervacija yra privaloma")]
	[Display(Name = "Rezervacija")]
	public int RezervacijaID { get; set; }

	[Display(Name = "Kambarys")]
	public int KambarysID { get; set; }

	[Display(Name = "Komentaras")]
	[MaxLength(2000, ErrorMessage = "Komentaras negali būti ilgesnis nei 2000 simbolių")]
	public string? Komentaras { get; set; }

	[Display(Name = "Nuotraukos URL")]
	[MaxLength(500, ErrorMessage = "Nuotraukos URL negali būti ilgesnis nei 500 simbolių")]
	[Url(ErrorMessage = "Neteisingas URL formatas")]
	public string? Nuotrauka { get; set; }

	[Required(ErrorMessage = "Švaros įvertinimas yra privalomas")]
	[Range(1, 5, ErrorMessage = "Balas turi būti nuo 1 iki 5")]
	[Display(Name = "Švara (1-5)")]
	public int? SvaraBalas { get; set; }

	[Required(ErrorMessage = "Aptarnavimo įvertinimas yra privalomas")]
	[Range(1, 5, ErrorMessage = "Balas turi būti nuo 1 iki 5")]
	[Display(Name = "Aptarnavimas (1-5)")]
	public int? AptarnavimasBalas { get; set; }

	[Required(ErrorMessage = "Patogumų įvertinimas yra privalomas")]
	[Range(1, 5, ErrorMessage = "Balas turi būti nuo 1 iki 5")]
	[Display(Name = "Patogumai (1-5)")]
	public int? PatogumaiBalas { get; set; }
}

public sealed class RezervacijaInfo
{
	public int RezervacijaID { get; set; }
	public int KambarysID { get; set; }
	public string KambarioPavadinimas { get; set; } = string.Empty;
	public DateTime RezervacijosData { get; set; }
	public DateTime? AtvykimoData { get; set; }
	public DateTime? IsvykimoData { get; set; }
}
