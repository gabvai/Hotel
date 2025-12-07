# 🏨 HotelApp

Viešbučio valdymo sistema su ASP.NET Core ir SQL Server.

## 🚀 Greitas Paleidimas

```bash
# 1. Atkurkite paketus
dotnet restore

# 2. Sukurkite duomenų bazę
dotnet ef database update

# 3. Paleiskite projektą
dotnet run
```

Atidarykite: **http://localhost:5001**

## 📋 Reikalavimai

- .NET 8.0 SDK
- SQL Server LocalDB (arba SQL Server Express)

## 🗄️ Duomenų Bazė

Projektas naudoja **SQL Server LocalDB** duomenų bazei.

**Kodėl SQL Server?**
- Nemokama LocalDB versija
- Puikiai tinka vystymui
- Pilnai suderinama su Entity Framework Core
- Mūsų schema naudoja T-SQL sintaksę

## 📚 Dokumentacija

- **Greitas paleidimas:** `GREITAS_PALEIDIMAS.md`
- **Detali instrukcija:** `DUOMENU_BAZE_SETUP.md`

## 🎯 Funkcionalumas

- ✅ Vartotojų registracija ir prisijungimas
- ✅ Kambarių valdymas
- ✅ Rezervacijų sistema
- ✅ Apmokėjimų valdymas
- ✅ Atsiliepimų sistema

## 🔧 Technologijos

- **Backend:** ASP.NET Core 8.0 (Razor Pages)
- **Duomenų bazė:** SQL Server LocalDB
- **ORM:** Entity Framework Core 8.0
- **Slaptažodžių hash:** BCrypt.Net-Next

## 📖 Struktūra

```
HotelApp/
├── Domain/          # Domain entitės
├── Infrastructure/  # Duomenų bazės logika
├── Pages/           # Razor Pages
├── Migrations/      # EF Core migracijos
└── Scripts/         # SQL skriptai
```

## 🔐 Saugumas

- Slaptažodžiai hash'inami su BCrypt
- Session valdymas
- SQL Injection apsauga per EF Core
- Formų validacija

## 📝 Licencija

Šis projektas sukurtas mokymo tikslams.

---

**Sukūrė:** HotelApp Development Team

