using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelApp.Pages.Paskyros;

public sealed class PrisijungtiModel : PageModel
{
	private readonly HotelDbContext _context;

	public PrisijungtiModel(HotelDbContext context)
	{
		_context = context;
	}

	[BindProperty]
	[Required(ErrorMessage = "El. paštas yra privalomas")]
	[EmailAddress(ErrorMessage = "Neteisingas el. pašto formatas")]
	public string ElPastas { get; set; } = string.Empty;

	[BindProperty]
	[Required(ErrorMessage = "Slaptažodis yra privalomas")]
	public string Slaptazodis { get; set; } = string.Empty;

	public string? ErrorMessage { get; set; }

	public void OnGet()
	{
	}

	public async Task<IActionResult> OnPostAsync()
	{
		if (!ModelState.IsValid)
		{
			return Page();
		}

		var user = await _context.Naudotojai
			.FirstOrDefaultAsync(u => u.ElPastas == ElPastas);

		if (user == null)
		{
			ErrorMessage = "Neteisingas el. paštas arba slaptažodis.";
			return Page();
		}

		if (!BCrypt.Net.BCrypt.Verify(Slaptazodis, user.Slaptazodis))
		{
			ErrorMessage = "Neteisingas el. paštas arba slaptažodis.";
			return Page();
		}

		HttpContext.Session.SetString("UserId", user.NaudotojasID.ToString());
		HttpContext.Session.SetString("UserEmail", user.ElPastas);
		HttpContext.Session.SetString("UserName", $"{user.Vardas} {user.Pavarde}");
		HttpContext.Session.SetString("UserType", user.NaudotojoTipas);

		return RedirectToPage("/Index");
	}
}



