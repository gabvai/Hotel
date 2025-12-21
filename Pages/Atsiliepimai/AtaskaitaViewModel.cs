namespace HotelApp.Pages.Atsiliepimai;

public sealed class AtaskaitaViewModel
{
    public DateTime? Nuo { get; set; }
    public DateTime? Iki { get; set; }
    public List<GrupesRezultatas> Grupes { get; set; } = new();
    public BendrasRezultatas BendrasRezultatas { get; set; } = new();
}

public sealed class GrupesRezultatas
{
    public string KambarioTipas { get; set; } = string.Empty;
    public List<EilutesRezultatas> Eilutes { get; set; } = new();
    public EilutesRezultatas GrupesSuma { get; set; } = new();
}

public sealed class EilutesRezultatas
{
    public string KambarioPavadinimas { get; set; } = string.Empty;
    public decimal KainaParai { get; set; }
    public decimal VidutinisIvertinimas { get; set; }
    public int AtsiliepimuSkaicius { get; set; }
    public int IvertinimuSkaicius { get; set; }
    public bool IsSuma { get; set; }
}

public sealed class BendrasRezultatas
{
    public decimal BendrasVidutinisIvertinimas { get; set; }
    public int BendrasAtsiliepimuSkaicius { get; set; }
    public int BendrasIvertinimuSkaicius { get; set; }
}



