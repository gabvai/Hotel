using HotelApp.Domain.Users;
using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelApp.Pages.Paskyros;

public sealed class RegistracijaModel : PageModel
{
	private readonly HotelDbContext _context;

	public RegistracijaModel(HotelDbContext context)
	{
		_context = context;
	}

	[BindProperty]
	[Required(ErrorMessage = "Vardas yra privalomas")]
	public string Vardas { get; set; } = string.Empty;

	[BindProperty]
	[Required(ErrorMessage = "Pavardė yra privaloma")]
	public string Pavarde { get; set; } = string.Empty;

	[BindProperty]
	public DateTime? GimimoData { get; set; }

	[BindProperty]
	[Required(ErrorMessage = "El. paštas yra privalomas")]
	[EmailAddress(ErrorMessage = "Neteisingas el. pašto formatas")]
	public string ElPastas { get; set; } = string.Empty;

	[BindProperty]
	[Required(ErrorMessage = "Slaptažodis yra privalomas")]
	[MinLength(6, ErrorMessage = "Slaptažodis turi būti bent 6 simbolių")]
	public string Slaptazodis { get; set; } = string.Empty;

	[BindProperty]
	[Required(ErrorMessage = "Naudotojo tipas yra privalomas")]
	public string NaudotojoTipas { get; set; } = "Klientas";

	public string? ErrorMessage { get; set; }
	public string? SuccessMessage { get; set; }

	public void OnGet()
	{
	}

	public async Task<IActionResult> OnPostAsync()
	{
		if (!ModelState.IsValid)
		{
			return Page();
		}

		var existingUser = await _context.Naudotojai
			.FirstOrDefaultAsync(u => u.ElPastas == ElPastas);

		if (existingUser != null)
		{
			ErrorMessage = "Vartotojas su šiuo el. paštu jau egzistuoja.";
			return Page();
		}

		var hashedPassword = BCrypt.Net.BCrypt.HashPassword(Slaptazodis);

		var newUser = new User
		{
			Vardas = Vardas,
			Pavarde = Pavarde,
			GimimoData = GimimoData,
			ElPastas = ElPastas,
			Slaptazodis = hashedPassword,
			NaudotojoTipas = NaudotojoTipas
		};

		_context.Naudotojai.Add(newUser);
		await _context.SaveChangesAsync();

		SuccessMessage = "Registracija sėkminga! Dabar galite prisijungti.";
		
		Vardas = string.Empty;
		Pavarde = string.Empty;
		ElPastas = string.Empty;
		Slaptazodis = string.Empty;
		NaudotojoTipas = "Klientas";
		GimimoData = null;

		return Page();
	}
}



