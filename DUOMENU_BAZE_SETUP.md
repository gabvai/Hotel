# HotelApp - Duomenų Bazės Nustatymas

## 📊 Kokią Duomenų Bazę Naudojame?

### SQL Server LocalDB

**Kodėl SQL Server LocalDB?**
- ✅ Nemokama ir lengvai įdiegiama
- ✅ Veikia tiesiogiai Windows kompiuteryje (nereikia atskiro serverio)
- ✅ Puikiai tinka vystymui ir testavimui
- ✅ Pilnai suderinama su Entity Framework Core
- ✅ Mūsų schema naudoja T-SQL sintaksę (SQL Server kalba)
- ✅ Automatiškai sukuriama su projekto paleidimu

**Alternatyvos, kurias NENAUDOJAME:**
- ❌ phpMyAdmin - tai MySQL/MariaDB, o mūsų schema yra SQL Server
- ❌ PostgreSQL - reikėtų keisti schemą
- ❌ SQLite - per paprasta, neturi visų SQL Server funkcijų

## 🗄️ Duomenų Bazės Struktūra

Projektas naudoja šias lenteles:
- `KambarioTipas` - Kambarių tipai (Standartinis, Liuksas, etc.)
- `Kambarys` - Kambarių informacija
- `Naudotojas` - Registruoti vartotojai
- `Rezervacija` - Rezervacijos
- `AplankymoLaikotarpis` - Rezervacijų datos
- `Svecias` - Svečių sąrašai
- `Apmokejimas` - Mokėjimų informacija
- `Atsiliepimas` - Atsiliepimai
- `Ivertinimas` - Įvertinimai
- `Nuotrauka` - Kambarių nuotraukos

## 🚀 Kaip Pasileisti Projektą Naujame Kompiuteryje

### 1. Reikalingi Įrankiai

#### A) .NET 8.0 SDK
1. Atsisiųskite iš: https://dotnet.microsoft.com/download/dotnet/8.0
2. Įdiekite .NET 8.0 SDK
3. Patikrinkite terminale:
   ```bash
   dotnet --version
   ```
   Turėtų rodyti: `8.0.x` arba aukštesnę versiją

#### B) SQL Server LocalDB
1. Atsisiųskite **SQL Server Express** (jame yra LocalDB):
   - https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Pasirinkite "Express" versiją
   - Arba tiesiog įdiekite "SQL Server Express LocalDB"
2. Patikrinkite, ar veikia:
   ```bash
   sqllocaldb info mssqllocaldb
   ```

### 2. Projekto Nustatymas

#### A) Klonuokite arba Atsisiųskite Projektą
```bash
git clone <jūsų-repo-url>
cd HotelApp
```

#### B) Atkurkite NuGet Paketus
```bash
dotnet restore
```

#### C) Sukurkite Duomenų Bazę
Projektas automatiškai sukurs duomenų bazę pirmą kartą paleidus. Bet jei norite sukurti rankiniu būdu:

**Variantas 1: Automatiškai (Rekomenduojama)**
```bash
dotnet ef database update
```

**Variantas 2: Rankiniu būdu su SQL skriptu**
1. Atidarykite SQL Server Management Studio (SSMS)
2. Prisijunkite prie: `(localdb)\mssqllocaldb`
3. Atidarykite failą: `Scripts/CreateDatabase.sql`
4. Paleiskite visą skriptą

#### D) Patikrinkite Connection String
Failas: `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=Viesbutis;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Jei naudojate kitą SQL Server instanciją, pakeiskite `(localdb)\\mssqllocaldb` į savo serverio adresą.

### 3. Paleiskite Projektą

```bash
dotnet run
```

Projektas bus prieinamas:
- **HTTP**: http://localhost:5001
- **Arba**: http://localhost:5000 (jei 5001 užimtas)

## 🔧 Troubleshooting

### Problema: "Cannot connect to database"

**Sprendimas:**
1. Patikrinkite, ar LocalDB veikia:
   ```bash
   sqllocaldb start mssqllocaldb
   ```
2. Patikrinkite connection string `appsettings.json`
3. Jei duomenų bazė neegzistuoja, paleiskite:
   ```bash
   dotnet ef database update
   ```

### Problema: "Port already in use"

**Sprendimas:**
1. Raskite procesą:
   ```bash
   netstat -ano | findstr :5001
   ```
2. Sustabdykite:
   ```bash
   taskkill /PID <PID_NUMERIS> /F
   ```
3. Arba naudokite kitą portą:
   ```bash
   dotnet run --urls "http://localhost:5002"
   ```

### Problema: "Migration not found"

**Sprendimas:**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 📝 Naudingos Komandos

### Peržiūrėti Vartotojus Duomenų Bazėje

**SQL Server Management Studio:**
1. Prisijunkite prie `(localdb)\mssqllocaldb`
2. Databases → Viesbutis → Tables → Naudotojas
3. Dešiniuoju pelės mygtuku → "Select Top 1000 Rows"

**Komandų eilutė:**
```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d Viesbutis -Q "SELECT * FROM Naudotojas"
```

### Ištrinti ir Perkurti Duomenų Bazę

```bash
dotnet ef database drop
dotnet ef database update
```

### Peržiūrėti Migracijas

```bash
dotnet ef migrations list
```

## 🎯 Funkcionalumas

### Registracija
- Vartotojai gali užsiregistruoti per `/Paskyros/Registracija`
- Duomenys išsaugomi duomenų bazėje
- Slaptažodžiai hash'inami su BCrypt

### Prisijungimas
- Vartotojai gali prisijungti per `/Paskyros/Prisijungti`
- Patikrinamas el. paštas ir slaptažodis
- Jei duomenys neteisingi - rodoma klaida
- Sėkmingai prisijungus - vartotojo info išsaugoma session'e

### Duomenų Saugojimas
- Visi duomenys saugomi SQL Server LocalDB
- Duomenų bazė: `Viesbutis`
- Automatinis backup nėra - reikia rankiniu būdu (jei reikia)

## 📦 Projekto Struktūra

```
HotelApp/
├── Domain/              # Domain entitės
│   ├── Users/          # Naudotojai
│   ├── Rooms/          # Kambariai
│   ├── Reservations/   # Rezervacijos
│   └── ...
├── Infrastructure/      # Duomenų bazės logika
│   ├── Data/          # DbContext
│   └── Rooms/         # Repositories
├── Pages/              # Razor Pages
│   └── Paskyros/       # Registracija/Prisijungimas
├── Migrations/         # EF Core migracijos
├── Scripts/           # SQL skriptai
└── appsettings.json   # Konfigūracija
```

## 🔐 Saugumas

- Slaptažodžiai hash'inami su BCrypt (jokių plaintext slaptažodžių)
- Session valdymas prisijungusiems vartotojams
- SQL Injection apsauga per Entity Framework Core
- Validacija visuose formos laukuose

## 📚 Papildoma Informacija

### Entity Framework Core
- ORM (Object-Relational Mapping) įrankis
- Automatiškai generuoja SQL užklausas
- Migracijų sistema duomenų bazės versijavimui

### BCrypt
- Slaptažodžių hash'inimo biblioteka
- Automatiškai prideda salt
- Saugus ir patikimas

## ❓ Dažniausiai Užduodami Klausimai

**Q: Ar galiu naudoti MySQL vietoj SQL Server?**  
A: Ne, reikėtų perrašyti visą schemą ir DbContext. SQL Server yra geriau tinkantis.

**Q: Kaip eksportuoti duomenis?**  
A: Naudokite SSMS: Dešiniuoju pelės mygtuku ant lentelės → "Script Table as" → "SELECT To"

**Q: Ar duomenys išlieka po kompiuterio perkrovimo?**  
A: Taip, LocalDB duomenys saugomi diske ir išlieka.

**Q: Kaip pakeisti duomenų bazės pavadinimą?**  
A: Pakeiskite `Database=Viesbutis` connection string'e ir paleiskite `dotnet ef database update`

---

**Sukūrė:** HotelApp Development Team  
**Data:** 2025-12-07  
**Versija:** 1.0

