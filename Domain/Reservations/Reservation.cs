using HotelApp.Domain.Guests;
using HotelApp.Domain.Payments;
using HotelApp.Domain.Reviews;
using HotelApp.Domain.Rooms;
using HotelApp.Domain.Users;

namespace HotelApp.Domain.Reservations;

public sealed class Reservation
{
    public int RezervacijaID { get; set; }
    public int NaudotojasID { get; set; }
    public User? Naudotojas { get; set; }
    public int KambarysID { get; set; }
    public Room? Kambarys { get; set; }
    public DateTime RezervacijosData { get; set; }
    public string? PapildomiPageidavimai { get; set; }
    public VisitPeriod? AplankymoLaikotarpis { get; set; }
    public ICollection<Guest> Sveciai { get; set; } = new List<Guest>();
    public ICollection<Payment> Apmokejimai { get; set; } = new List<Payment>();
    public ICollection<Review> Atsiliepimai { get; set; } = new List<Review>();
}

