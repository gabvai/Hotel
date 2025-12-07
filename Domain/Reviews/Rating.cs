namespace HotelApp.Domain.Reviews;

public sealed class Rating
{
    public int IvertinimasID { get; set; }
    public int AtsiliepimasID { get; set; }
    public Review? Atsiliepimas { get; set; }
    public int Balas { get; set; }
    public string Kriterijus { get; set; } = string.Empty;
}


