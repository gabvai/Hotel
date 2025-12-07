namespace HotelApp.Domain.Reservations;

public sealed class VisitPeriod
{
    public int LaikotarpisID { get; set; }
    public int RezervacijaID { get; set; }
    public Reservation? Rezervacija { get; set; }
    public DateTime AtvykimoData { get; set; }
    public DateTime IsvykimoData { get; set; }
}


