using HotelApp.Domain.Guests;
using HotelApp.Domain.Payments;
using HotelApp.Domain.Photos;
using HotelApp.Domain.Reservations;
using HotelApp.Domain.Reviews;
using HotelApp.Domain.Rooms;
using HotelApp.Domain.RoomTypes;
using HotelApp.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infrastructure.Data;

public sealed class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
    {
    }

    public DbSet<RoomType> KambarioTipai { get; set; }
    public DbSet<Room> Kambariai { get; set; }
    public DbSet<Photo> Nuotraukos { get; set; }
    public DbSet<User> Naudotojai { get; set; }
    public DbSet<Reservation> Rezervacijos { get; set; }
    public DbSet<VisitPeriod> AplankymoLaikotarpiai { get; set; }
    public DbSet<Guest> Sveciai { get; set; }
    public DbSet<Payment> Apmokejimai { get; set; }
    public DbSet<Review> Atsiliepimai { get; set; }
    public DbSet<Rating> Ivertinimai { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.ToTable("KambarioTipas");
            entity.HasKey(e => e.TipasID);
            entity.Property(e => e.TipasID).HasColumnName("TipasID");
            entity.Property(e => e.Pavadinimas).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Aprasymas).HasMaxLength(1000);
            entity.Property(e => e.Kaina).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("Kambarys", t => t.HasCheckConstraint("CK_Kambarys_Busena", "Busena IN ('Laisvas','Uzimtas')"));
            entity.HasKey(e => e.KambarysID);
            entity.Property(e => e.KambarysID).HasColumnName("KambarysID");
            entity.Property(e => e.Pavadinimas).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Aprasymas).HasMaxLength(1000);
            entity.Property(e => e.KainaParai).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Busena).HasMaxLength(20).IsRequired();
            entity.Ignore(e => e.BedCount);
            entity.Ignore(e => e.SizeSquareMeters);
            entity.Ignore(e => e.HasSeaView);
            entity.Ignore(e => e.RenovationDate);
            entity.Ignore(e => e.Name);
            entity.Ignore(e => e.Description);
            entity.Ignore(e => e.MaxGuests);
            entity.Ignore(e => e.PricePerNight);
            entity.Ignore(e => e.HasBalcony);
            entity.Ignore(e => e.Floor);
            entity.Ignore(e => e.Type);
            entity.HasOne(e => e.Tipas)
                .WithMany(t => t.Kambariai)
                .HasForeignKey(e => e.TipasID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Photo>(entity =>
        {
            entity.ToTable("Nuotrauka");
            entity.HasKey(e => e.NuotraukaID);
            entity.Property(e => e.NuotraukaID).HasColumnName("NuotraukaID");
            entity.Property(e => e.Url).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Pavadinimas).HasMaxLength(200);
            entity.HasOne(e => e.Kambarys)
                .WithMany(r => r.Nuotraukos)
                .HasForeignKey(e => e.KambarysID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Naudotojas", t => t.HasCheckConstraint("CK_Naudotojas_NaudotojoTipas", "NaudotojoTipas IN ('Administratorius','Klientas','Darbuotojas')"));
            entity.HasKey(e => e.NaudotojasID);
            entity.Property(e => e.NaudotojasID).HasColumnName("NaudotojasID");
            entity.Property(e => e.Vardas).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Pavarde).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ElPastas).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Slaptazodis).HasMaxLength(255).IsRequired();
            entity.Property(e => e.NaudotojoTipas).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Rezervacija");
            entity.HasKey(e => e.RezervacijaID);
            entity.Property(e => e.RezervacijaID).HasColumnName("RezervacijaID");
            entity.Property(e => e.PapildomiPageidavimai).HasMaxLength(1000);
            entity.HasOne(e => e.Naudotojas)
                .WithMany(u => u.Rezervacijos)
                .HasForeignKey(e => e.NaudotojasID)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Kambarys)
                .WithMany(r => r.Rezervacijos)
                .HasForeignKey(e => e.KambarysID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VisitPeriod>(entity =>
        {
            entity.ToTable("AplankymoLaikotarpis");
            entity.HasKey(e => e.LaikotarpisID);
            entity.Property(e => e.LaikotarpisID).HasColumnName("LaikotarpisID");
            entity.HasOne(e => e.Rezervacija)
                .WithOne(r => r.AplankymoLaikotarpis)
                .HasForeignKey<VisitPeriod>(e => e.RezervacijaID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Guest>(entity =>
        {
            entity.ToTable("Svecias");
            entity.HasKey(e => e.SveciasID);
            entity.Property(e => e.SveciasID).HasColumnName("SveciasID");
            entity.Property(e => e.Vardas).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Pavarde).HasMaxLength(100).IsRequired();
            entity.HasOne(e => e.Rezervacija)
                .WithMany(r => r.Sveciai)
                .HasForeignKey(e => e.RezervacijaID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Apmokejimas", t => t.HasCheckConstraint("CK_Apmokejimas_ApmokejimoBusena", "ApmokejimoBusena IN ('Apmoketas','Neapmoketas')"));
            entity.HasKey(e => e.ApmokejimasID);
            entity.Property(e => e.ApmokejimasID).HasColumnName("ApmokejimasID");
            entity.Property(e => e.Suma).HasColumnType("decimal(10,2)");
            entity.Property(e => e.ApmokejimoBusena).HasMaxLength(20).IsRequired();
            entity.Property(e => e.StripeID).HasMaxLength(100);
            entity.HasOne(e => e.Naudotojas)
                .WithMany(u => u.Apmokejimai)
                .HasForeignKey(e => e.NaudotojasID)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Rezervacija)
                .WithMany(r => r.Apmokejimai)
                .HasForeignKey(e => e.RezervacijaID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("Atsiliepimas");
            entity.HasKey(e => e.AtsiliepimasID);
            entity.Property(e => e.AtsiliepimasID).HasColumnName("AtsiliepimasID");
            entity.Property(e => e.Komentaras).HasMaxLength(2000);
            entity.Property(e => e.Nuotrauka).HasMaxLength(500);
            entity.HasOne(e => e.Naudotojas)
                .WithMany(u => u.Atsiliepimai)
                .HasForeignKey(e => e.NaudotojasID)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Rezervacija)
                .WithMany(r => r.Atsiliepimai)
                .HasForeignKey(e => e.RezervacijaID)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Kambarys)
                .WithMany(r => r.Atsiliepimai)
                .HasForeignKey(e => e.KambarysID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.ToTable("Ivertinimas", t => t.HasCheckConstraint("CK_Ivertinimas_Kriterijus", "Kriterijus IN ('Svara','Aptarnavimas','Patogumai')"));
            entity.HasKey(e => e.IvertinimasID);
            entity.Property(e => e.IvertinimasID).HasColumnName("IvertinimasID");
            entity.Property(e => e.Kriterijus).HasMaxLength(20).IsRequired();
            entity.HasOne(e => e.Atsiliepimas)
                .WithMany(r => r.Ivertinimai)
                .HasForeignKey(e => e.AtsiliepimasID)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

