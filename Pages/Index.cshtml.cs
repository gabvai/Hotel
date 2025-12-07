using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HotelApp.Pages;

public sealed class IndexModel : PageModel
{
	public bool IsLoggedIn { get; private set; }
	public string? UserName { get; private set; }

	public void OnGet()
	{
		IsLoggedIn = !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
		UserName = HttpContext.Session.GetString("UserName");
	}
}



