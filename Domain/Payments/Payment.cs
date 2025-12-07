using HotelApp.Domain.Reservations;
using HotelApp.Domain.Users;

namespace HotelApp.Domain.Payments;

public sealed class Payment
{
    public int ApmokejimasID { get; set; }
    public int NaudotojasID { get; set; }
    public User? Naudotojas { get; set; }
    public int RezervacijaID { get; set; }
    public Reservation? Rezervacija { get; set; }
    public DateTime Data { get; set; }
    public decimal Suma { get; set; }
    public string ApmokejimoBusena { get; set; } = "Neapmoketas";
    public string? StripeID { get; set; }
}

