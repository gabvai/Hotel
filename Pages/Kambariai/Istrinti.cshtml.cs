using HotelApp.Infrastructure.Authorization;
using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Pages.Kambariai;

public sealed class IstrintiModel : PageModel
{
	private readonly HotelDbContext _context;

	public IstrintiModel(HotelDbContext context)
	{
		_context = context;
	}

	public async Task<IActionResult> OnPostAsync(int? id)
	{
		if (!HttpContext.IsDarbuotojas())
		{
			return RedirectToPage("/Index");
		}

		if (id == null)
		{
			return NotFound();
		}

		var room = await _context.Kambariai.FindAsync(id);
		if (room == null)
		{
			return NotFound();
		}

		_context.Kambariai.Remove(room);
		await _context.SaveChangesAsync();

		return RedirectToPage("/Kambariai/Sarasas");
	}
}

