namespace HotelApp.Infrastructure.Authorization;

public static class AuthorizationHelper
{
	public static bool IsDarbuotojas(this HttpContext context)
	{
		var userType = context.Session.GetString("UserType");
		return userType == "Darbuotojas" || userType == "Administratorius";
	}

	public static bool IsLoggedIn(this HttpContext context)
	{
		return !string.IsNullOrEmpty(context.Session.GetString("UserId"));
	}
}

