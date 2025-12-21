using HotelApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Pages.Atsiliepimai;

public sealed class AtaskaitaModel : PageModel
{
	private readonly HotelDbContext _context;

	public AtaskaitaModel(HotelDbContext context)
	{
		_context = context;
	}

	public AtaskaitaViewModel ViewModel { get; set; } = new();

	public async Task OnGetAsync(DateTime? nuo, DateTime? iki)
	{
		ViewModel.Nuo = nuo;
		ViewModel.Iki = iki;

		var query = _context.KambarioTipai
			.Include(kt => kt.Kambariai)
				.ThenInclude(k => k.Atsiliepimai)
					.ThenInclude(a => a.Ivertinimai)
			.AsQueryable();

		var tipai = await query.ToListAsync();

		var grupes = new List<GrupesRezultatas>();

		var visiIvertinimaiBendri = new List<int>();

		foreach (var tipas in tipai)
		{
			var eilutes = new List<EilutesRezultatas>();
			var visiIvertinimaiGrupeje = new List<int>();

			foreach (var kambarys in tipas.Kambariai)
			{
				var atsiliepimai = kambarys.Atsiliepimai.AsQueryable();
				
				if (nuo.HasValue)
				{
					atsiliepimai = atsiliepimai.Where(a => a.Data >= nuo.Value);
				}
				
				if (iki.HasValue)
				{
					atsiliepimai = atsiliepimai.Where(a => a.Data <= iki.Value);
				}

				var atsiliepimaiList = atsiliepimai.ToList();
				
				// Rodo tik kambarius, kurie turi bent vieną atsiliepimą
				if (atsiliepimaiList.Count == 0)
				{
					continue;
				}

				var ivertinimai = atsiliepimaiList.SelectMany(a => a.Ivertinimai).ToList();
				var ivertinimuBalai = ivertinimai.Select(i => i.Balas).ToList();

				var vidutinisIvertinimas = ivertinimuBalai.Any() 
					? (decimal)ivertinimuBalai.Average() 
					: 0;

				eilutes.Add(new EilutesRezultatas
				{
					KambarioPavadinimas = kambarys.Pavadinimas,
					KainaParai = kambarys.KainaParai,
					VidutinisIvertinimas = vidutinisIvertinimas,
					AtsiliepimuSkaicius = atsiliepimaiList.Count,
					IvertinimuSkaicius = ivertinimai.Count
				});

				visiIvertinimaiGrupeje.AddRange(ivertinimuBalai);
				visiIvertinimaiBendri.AddRange(ivertinimuBalai);
			}

			if (eilutes.Any())
			{
				var grupesSuma = new EilutesRezultatas
				{
					KambarioPavadinimas = "Iš viso grupėje:",
					KainaParai = eilutes.Average(e => e.KainaParai),
					VidutinisIvertinimas = visiIvertinimaiGrupeje.Any()
						? (decimal)visiIvertinimaiGrupeje.Average()
						: 0,
					AtsiliepimuSkaicius = eilutes.Sum(e => e.AtsiliepimuSkaicius),
					IvertinimuSkaicius = eilutes.Sum(e => e.IvertinimuSkaicius),
					IsSuma = true
				};

				grupes.Add(new GrupesRezultatas
				{
					KambarioTipas = tipas.Pavadinimas,
					Eilutes = eilutes,
					GrupesSuma = grupesSuma
				});
			}
		}

		ViewModel.Grupes = grupes;

		// Visada inicializuojame BendrasRezultatas, net jei nėra grupių
		var visosEilutes = grupes.SelectMany(g => g.Eilutes).ToList();

		ViewModel.BendrasRezultatas = new BendrasRezultatas
		{
			BendrasVidutinisIvertinimas = visiIvertinimaiBendri.Any()
				? (decimal)visiIvertinimaiBendri.Average()
				: 0,
			BendrasAtsiliepimuSkaicius = visosEilutes.Sum(e => e.AtsiliepimuSkaicius),
			BendrasIvertinimuSkaicius = visosEilutes.Sum(e => e.IvertinimuSkaicius)
		};
	}
}


