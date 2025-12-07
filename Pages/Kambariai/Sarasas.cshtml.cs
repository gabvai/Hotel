using HotelApp.Domain.Rooms;
using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Pages.Kambariai;

public sealed class SarasasModel : PageModel
{
	private readonly HotelDbContext _context;
	public IReadOnlyList<Room> Rooms { get; private set; } = Array.Empty<Room>();

	public SarasasModel(HotelDbContext context)
	{
		_context = context;
	}

	public async Task OnGetAsync()
	{
		Rooms = await _context.Kambariai
			.Include(r => r.Tipas)
			.ToListAsync();
	}
}



