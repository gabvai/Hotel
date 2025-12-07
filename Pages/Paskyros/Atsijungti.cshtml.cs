using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HotelApp.Pages.Paskyros;

public sealed class AtsijungtiModel : PageModel
{
	public IActionResult OnPost()
	{
		HttpContext.Session.Clear();
		return RedirectToPage("/Index");
	}
}

