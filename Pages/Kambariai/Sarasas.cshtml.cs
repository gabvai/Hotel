using HotelApp.Domain.Rooms;
using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Pages.Kambariai;

public sealed class SarasasModel : PageModel
{
	private readonly HotelDbContext _context;
	public IReadOnlyList<Room> Rooms { get; private set; } = Array.Empty<Room>();

	[BindProperty(SupportsGet = true)]
	public decimal? KainaMin { get; set; }

	[BindProperty(SupportsGet = true)]
	public decimal? KainaMax { get; set; }

	[BindProperty(SupportsGet = true)]
	public int? TipasID { get; set; }

	[BindProperty(SupportsGet = true)]
	public string? Busena { get; set; }

	public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> RoomTypes { get; set; } = new();

	public SarasasModel(HotelDbContext context)
	{
		_context = context;
	}

	public async Task OnGetAsync()
	{
		await LoadRoomTypesAsync();

		var query = _context.Kambariai
			.Include(r => r.Tipas)
			.Include(r => r.Nuotraukos)
			.AsQueryable();

		if (KainaMin.HasValue)
		{
			query = query.Where(r => r.KainaParai >= KainaMin.Value);
		}

		if (KainaMax.HasValue)
		{
			query = query.Where(r => r.KainaParai <= KainaMax.Value);
		}

		if (TipasID.HasValue)
		{
			query = query.Where(r => r.TipasID == TipasID.Value);
		}

		if (!string.IsNullOrEmpty(Busena))
		{
			query = query.Where(r => r.Busena == Busena);
		}

		Rooms = await query.ToListAsync();
	}

	private async Task LoadRoomTypesAsync()
	{
		var types = await _context.KambarioTipai.ToListAsync();
		RoomTypes = types.Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
		{
			Value = t.TipasID.ToString(),
			Text = t.Pavadinimas,
			Selected = t.TipasID == TipasID
		}).ToList();
		RoomTypes.Insert(0, new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
		{
			Value = "",
			Text = "Bet koks",
			Selected = !TipasID.HasValue
		});
	}
}



