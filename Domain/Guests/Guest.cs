using HotelApp.Domain.Reservations;

namespace HotelApp.Domain.Guests;

public sealed class Guest
{
    public int SveciasID { get; set; }
    public int RezervacijaID { get; set; }
    public Reservation? Rezervacija { get; set; }
    public string Vardas { get; set; } = string.Empty;
    public string Pavarde { get; set; } = string.Empty;
    public DateTime? GimimoData { get; set; }
}

