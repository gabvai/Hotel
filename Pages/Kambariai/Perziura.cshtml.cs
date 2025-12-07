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

	public async Task<IActionResult> OnGetAsync(int? id)
	{
		if (id == null)
		{
			return NotFound();
		}

		RoomId = id.Value;
		Room = await _context.Kambariai
			.Include(r => r.Tipas)
			.FirstOrDefaultAsync(r => r.KambarysID == id);

		if (Room == null)
		{
			return NotFound();
		}

		return Page();
	}
}



