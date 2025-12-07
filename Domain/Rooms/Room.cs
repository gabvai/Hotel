using HotelApp.Domain.Photos;
using HotelApp.Domain.Reservations;
using HotelApp.Domain.Reviews;
using HotelApp.Domain.RoomTypes;

namespace HotelApp.Domain.Rooms;

public sealed class Room
{
    public int KambarysID { get; set; }
    public string Pavadinimas { get; set; } = string.Empty;
    public string? Aprasymas { get; set; }
    public decimal KainaParai { get; set; }
    public int VietuSkaicius { get; set; }
    public int Aukstas { get; set; }
    public bool YraBalkonas { get; set; }
    public string Busena { get; set; } = "Laisvas";
    public int TipasID { get; set; }
    public RoomType? Tipas { get; set; }
    public ICollection<Photo> Nuotraukos { get; set; } = new List<Photo>();
    public ICollection<Reservation> Rezervacijos { get; set; } = new List<Reservation>();
    public ICollection<Review> Atsiliepimai { get; set; } = new List<Review>();

    public string Name
    {
        get => Pavadinimas;
        set => Pavadinimas = value;
    }

    public string? Description
    {
        get => Aprasymas;
        set => Aprasymas = value;
    }

    public int MaxGuests
    {
        get => VietuSkaicius;
        set => VietuSkaicius = value;
    }

    public decimal PricePerNight
    {
        get => KainaParai;
        set => KainaParai = value;
    }

    public bool HasBalcony
    {
        get => YraBalkonas;
        set => YraBalkonas = value;
    }

    public int Floor
    {
        get => Aukstas;
        set => Aukstas = value;
    }

    public string Type => Tipas?.Pavadinimas ?? string.Empty;

    public int BedCount { get; set; }

    public double SizeSquareMeters { get; set; }

    public bool HasSeaView { get; set; }

    public DateTime? RenovationDate { get; set; }
}
