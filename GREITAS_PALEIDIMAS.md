# ⚡ Greitas Paleidimas - HotelApp

## 🎯 5 Žingsnių Instrukcija

### 1️⃣ Įdiekite .NET 8.0 SDK
```bash
# Atsisiųskite iš: https://dotnet.microsoft.com/download/dotnet/8.0
# Patikrinkite:
dotnet --version
```

### 2️⃣ Įdiekite SQL Server LocalDB
- Atsisiųskite SQL Server Express: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
- Arba tiesiog "SQL Server Express LocalDB"
- Patikrinkite:
  ```bash
  sqllocaldb info mssqllocaldb
  ```

### 3️⃣ Klonuokite Projektą
```bash
git clone <repo-url>
cd HotelApp
```

### 4️⃣ Atkurkite Paketus ir Sukurkite DB
```bash
dotnet restore
dotnet ef database update
```

### 5️⃣ Paleiskite Projektą
```bash
dotnet run
```

Atidarykite naršyklėje: **http://localhost:5001**

---

## 🔍 Problema?

**"Cannot connect to database"**
```bash
sqllocaldb start mssqllocaldb
dotnet ef database update
```

**"Port already in use"**
```bash
dotnet run --urls "http://localhost:5002"
```

**"Migration not found"**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 📊 Peržiūrėti Duomenis

**SQL Server Management Studio:**
- Server: `(localdb)\mssqllocaldb`
- Database: `Viesbutis`

**Arba komandų eilutė:**
```bash
sqlcmd -S "(localdb)\mssqllocaldb" -d Viesbutis -Q "SELECT * FROM Naudotojas"
```

---

## ✅ Kas Veikia?

- ✅ Registracija: `/Paskyros/Registracija`
- ✅ Prisijungimas: `/Paskyros/Prisijungti`
- ✅ Duomenys saugomi SQL Server LocalDB
- ✅ Slaptažodžiai hash'inami (BCrypt)

---

**Daugiau informacijos:** Žiūrėkite `DUOMENU_BAZE_SETUP.md`

