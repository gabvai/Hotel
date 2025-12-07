using HotelApp.Domain.Payments;
using HotelApp.Domain.Reservations;
using HotelApp.Domain.Reviews;

namespace HotelApp.Domain.Users;

public sealed class User
{
    public int NaudotojasID { get; set; }
    public string Vardas { get; set; } = string.Empty;
    public string Pavarde { get; set; } = string.Empty;
    public DateTime? GimimoData { get; set; }
    public string ElPastas { get; set; } = string.Empty;
    public string Slaptazodis { get; set; } = string.Empty;
    public string NaudotojoTipas { get; set; } = "Klientas";
    public ICollection<Reservation> Rezervacijos { get; set; } = new List<Reservation>();
    public ICollection<Payment> Apmokejimai { get; set; } = new List<Payment>();
    public ICollection<Review> Atsiliepimai { get; set; } = new List<Review>();
}

