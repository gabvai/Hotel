using HotelApp.Domain.Rooms;

namespace HotelApp.Domain.RoomTypes;

public sealed class RoomType
{
    public int TipasID { get; set; }
    public string Pavadinimas { get; set; } = string.Empty;
    public string? Aprasymas { get; set; }
    public int MaxVietu { get; set; }
    public decimal Kaina { get; set; }
    public ICollection<Room> Kambariai { get; set; } = new List<Room>();
}

