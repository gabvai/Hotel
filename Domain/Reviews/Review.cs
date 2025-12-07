using HotelApp.Domain.Reservations;
using HotelApp.Domain.Rooms;
using HotelApp.Domain.Users;

namespace HotelApp.Domain.Reviews;

public sealed class Review
{
    public int AtsiliepimasID { get; set; }
    public int NaudotojasID { get; set; }
    public User? Naudotojas { get; set; }
    public int RezervacijaID { get; set; }
    public Reservation? Rezervacija { get; set; }
    public string? Komentaras { get; set; }
    public string? Nuotrauka { get; set; }
    public DateTime Data { get; set; }
    public int KambarysID { get; set; }
    public Room? Kambarys { get; set; }
    public ICollection<Rating> Ivertinimai { get; set; } = new List<Rating>();
}

