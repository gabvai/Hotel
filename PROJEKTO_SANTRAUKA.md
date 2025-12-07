# 📋 HotelApp - Projekto Santrauka

## 🎯 Kas Buvo Padaryta?

### 1. Duomenų Bazės Integracija

**Problema:** Projektas naudojo tik in-memory duomenis, kurie dingsta po perkrovimo.

**Sprendimas:** Integruota SQL Server LocalDB duomenų bazė su Entity Framework Core.

**Kodėl SQL Server LocalDB?**
- ✅ Nemokama ir lengvai įdiegiama
- ✅ Veikia tiesiogiai Windows kompiuteryje (nereikia atskiro serverio)
- ✅ Puikiai tinka vystymui ir testavimui
- ✅ Pilnai suderinama su Entity Framework Core
- ✅ Mūsų schema naudoja T-SQL sintaksę (SQL Server kalba)
- ✅ Automatiškai sukuriama su projekto paleidimu

**Kodėl NE phpMyAdmin?**
- ❌ phpMyAdmin yra MySQL/MariaDB įrankis
- ❌ Mūsų schema naudoja SQL Server T-SQL sintaksę
- ❌ Reikėtų perrašyti visą schemą

### 2. Duomenų Bazės Schema

Sukurta 10 lentelių pagal pateiktą SQL schemą:
- `KambarioTipas` - Kambarių tipai
- `Kambarys` - Kambarių informacija
- `Naudotojas` - Registruoti vartotojai
- `Rezervacija` - Rezervacijos
- `AplankymoLaikotarpis` - Rezervacijų datos
- `Svecias` - Svečių sąrašai
- `Apmokejimas` - Mokėjimų informacija
- `Atsiliepimas` - Atsiliepimai
- `Ivertinimas` - Įvertinimai
- `Nuotrauka` - Kambarių nuotraukos

### 3. Entity Framework Core Integracija

**Kas padaryta:**
- ✅ Pridėti EF Core paketai (Microsoft.EntityFrameworkCore.SqlServer 8.0.0)
- ✅ Sukurtos Domain entitės pagal duomenų bazės schemą
- ✅ Sukurtas `HotelDbContext` su visais ryšiais
- ✅ Sukurtos migracijos duomenų bazės versijavimui
- ✅ Duomenų bazė automatiškai sukuriama paleidus projektą

### 4. Vartotojų Registracija ir Prisijungimas

**Registracija:**
- ✅ Forma su model binding ir validacija
- ✅ Slaptažodžių hash'inimas su BCrypt
- ✅ Duomenų saugojimas duomenų bazėje
- ✅ Patikrinimas, ar el. paštas jau egzistuoja
- ✅ Sėkmės/klaidos pranešimai

**Prisijungimas:**
- ✅ Forma su model binding ir validacija
- ✅ Slaptažodžių patikrinimas su BCrypt
- ✅ Klaidos pranešimas, jei duomenys neteisingi
- ✅ Session valdymas (vartotojo info išsaugoma)

**Saugumas:**
- ✅ Slaptažodžiai niekada nėra saugomi plaintext
- ✅ Naudojamas BCrypt hash'inimas
- ✅ Session valdymas prisijungusiems vartotojams

## 🔧 Techninė Informacija

### Naudojamos Technologijos

1. **ASP.NET Core 8.0** - Web framework
2. **Entity Framework Core 8.0** - ORM įrankis
3. **SQL Server LocalDB** - Duomenų bazė
4. **BCrypt.Net-Next 4.0.3** - Slaptažodžių hash'inimas
5. **Razor Pages** - UI framework

### Projekto Struktūra

```
HotelApp/
├── Domain/                    # Domain entitės (Clean Architecture)
│   ├── Users/                # Naudotojai
│   ├── Rooms/                # Kambariai
│   ├── Reservations/         # Rezervacijos
│   ├── Payments/             # Apmokėjimai
│   ├── Reviews/              # Atsiliepimai
│   └── ...
├── Infrastructure/            # Duomenų bazės logika
│   ├── Data/                 # DbContext
│   └── Rooms/                # Repositories
├── Pages/                     # Razor Pages
│   └── Paskyros/             # Registracija/Prisijungimas
├── Migrations/                # EF Core migracijos
├── Scripts/                   # SQL skriptai
├── appsettings.json          # Konfigūracija
└── Program.cs                 # Startup konfigūracija
```

### Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=Viesbutis;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

## 📝 Kaip Naudotis

### Pirmas Paleidimas Naujame Kompiuteryje

1. **Įdiekite .NET 8.0 SDK**
   - Atsisiųskite: https://dotnet.microsoft.com/download/dotnet/8.0
   - Patikrinkite: `dotnet --version`

2. **Įdiekite SQL Server LocalDB**
   - Atsisiųskite SQL Server Express: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Patikrinkite: `sqllocaldb info mssqllocaldb`

3. **Klonuokite Projektą**
   ```bash
   git clone <repo-url>
   cd HotelApp
   ```

4. **Atkurkite Paketus**
   ```bash
   dotnet restore
   ```

5. **Sukurkite Duomenų Bazę**
   ```bash
   dotnet ef database update
   ```

6. **Paleiskite Projektą**
   ```bash
   dotnet run
   ```

7. **Atidarykite Naršyklėje**
   - http://localhost:5001

### Peržiūrėti Duomenis Duomenų Bazėje

**SQL Server Management Studio:**
1. Prisijunkite prie: `(localdb)\mssqllocaldb`
2. Databases → Viesbutis → Tables → Naudotojas
3. Dešiniuoju pelės mygtuku → "Select Top 1000 Rows"

**Komandų eilutė:**
```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d Viesbutis -Q "SELECT * FROM Naudotojas"
```

## 🎓 Svarbūs Principai

### Clean Architecture
- Domain layer nepriklauso nuo Infrastructure
- Repository pattern naudojamas duomenų prieigai
- Separation of concerns

### Saugumas
- Slaptažodžiai hash'inami (BCrypt)
- SQL Injection apsauga per EF Core
- Session valdymas
- Formų validacija

### Best Practices
- DRY (Don't Repeat Yourself)
- SOLID principai
- Clean Code (Robert C. Martin)
- Proper error handling

## 🔍 Troubleshooting

### "Cannot connect to database"
```bash
sqllocaldb start mssqllocaldb
dotnet ef database update
```

### "Port already in use"
```bash
dotnet run --urls "http://localhost:5002"
```

### "Migration not found"
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 📚 Dokumentacija

- **README.md** - Pagrindinė projekto informacija
- **GREITAS_PALEIDIMAS.md** - 5 žingsnių instrukcija
- **DUOMENU_BAZE_SETUP.md** - Detali duomenų bazės instrukcija
- **PROJEKTO_SANTRAUKA.md** - Šis failas

## ✅ Kas Veikia?

- ✅ Duomenų bazės integracija
- ✅ Vartotojų registracija
- ✅ Vartotojų prisijungimas
- ✅ Slaptažodžių hash'inimas
- ✅ Session valdymas
- ✅ Duomenų saugojimas duomenų bazėje
- ✅ Klaidų valdymas

## 🚀 Ateities Plėtra

Galimos paskesnės funkcijos:
- [ ] Atsijungimo funkcija
- [ ] Vartotojo profilio redagavimas
- [ ] Slaptažodžio keitimas
- [ ] Admin panel vartotojų valdymui
- [ ] Email patvirtinimas
- [ ] Slaptažodžio atkūrimas

---

**Sukūrė:** HotelApp Development Team  
**Data:** 2025-12-07  
**Versija:** 1.0

