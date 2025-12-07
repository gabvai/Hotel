using HotelApp.Domain.Rooms;

namespace HotelApp.Domain.Photos;

public sealed class Photo
{
    public int NuotraukaID { get; set; }
    public int KambarysID { get; set; }
    public Room? Kambarys { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Pavadinimas { get; set; }
}

