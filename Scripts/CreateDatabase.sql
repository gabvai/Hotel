------------------------------------------------------------
-- (nebūtina) SUSIKURIAM DUOMENŲ BAZĘ
------------------------------------------------------------
CREATE DATABASE Viesbutis;
GO
USE Viesbutis;
GO

------------------------------------------------------------
-- KAMBARIO TIPAS
------------------------------------------------------------
CREATE TABLE KambarioTipas (
    TipasID        INT IDENTITY(1,1) PRIMARY KEY,
    Pavadinimas    NVARCHAR(100)  NOT NULL,
    Aprasymas      NVARCHAR(1000) NULL,
    MaxVietu       INT            NOT NULL,
    Kaina          DECIMAL(10,2)  NOT NULL
);

------------------------------------------------------------
-- KAMBARYS
------------------------------------------------------------
CREATE TABLE Kambarys (
    KambarysID      INT IDENTITY(1,1) PRIMARY KEY,
    Pavadinimas     NVARCHAR(100)  NOT NULL,
    Aprasymas       NVARCHAR(1000) NULL,
    KainaParai      DECIMAL(10,2)  NOT NULL,
    VietuSkaicius   INT            NOT NULL,
    Aukstas         INT            NOT NULL,
    YraBalkonas     BIT            NOT NULL,
    Busena          NVARCHAR(20)   NOT NULL
        CHECK (Busena IN ('Laisvas','Uzimtas')),
    TipasID         INT            NOT NULL,
    CONSTRAINT FK_Kambarys_KambarioTipas
        FOREIGN KEY (TipasID) REFERENCES KambarioTipas(TipasID)
);

------------------------------------------------------------
-- NUOTRAUKA
------------------------------------------------------------
CREATE TABLE Nuotrauka (
    NuotraukaID  INT IDENTITY(1,1) PRIMARY KEY,
    KambarysID   INT            NOT NULL,
    Url          NVARCHAR(500)  NOT NULL,
    Pavadinimas  NVARCHAR(200)  NULL,
    CONSTRAINT FK_Nuotrauka_Kambarys
        FOREIGN KEY (KambarysID) REFERENCES Kambarys(KambarysID)
);

------------------------------------------------------------
-- NAUDOTOJAS
------------------------------------------------------------
CREATE TABLE Naudotojas (
    NaudotojasID    INT IDENTITY(1,1) PRIMARY KEY,
    Vardas          NVARCHAR(100)  NOT NULL,
    Pavarde         NVARCHAR(100)  NOT NULL,
    GimimoData      DATE           NULL,
    ElPastas        NVARCHAR(255)  NOT NULL,
    Slaptazodis     NVARCHAR(255)  NOT NULL,
    NaudotojoTipas  NVARCHAR(20)   NOT NULL
        CHECK (NaudotojoTipas IN ('Administratorius','Klientas','Darbuotojas'))
);

------------------------------------------------------------
-- REZERVACIJA
------------------------------------------------------------
CREATE TABLE Rezervacija (
    RezervacijaID         INT IDENTITY(1,1) PRIMARY KEY,
    NaudotojasID          INT            NOT NULL,
    KambarysID            INT            NOT NULL,
    RezervacijosData      DATE           NOT NULL,
    PapildomiPageidavimai NVARCHAR(1000) NULL,
    CONSTRAINT FK_Rezervacija_Naudotojas
        FOREIGN KEY (NaudotojasID) REFERENCES Naudotojas(NaudotojasID),
    CONSTRAINT FK_Rezervacija_Kambarys
        FOREIGN KEY (KambarysID) REFERENCES Kambarys(KambarysID)
);

------------------------------------------------------------
-- APLANKYMO LAIKOTARPIS
------------------------------------------------------------
CREATE TABLE AplankymoLaikotarpis (
    LaikotarpisID  INT IDENTITY(1,1) PRIMARY KEY,
    RezervacijaID  INT   NOT NULL,
    AtvykimoData   DATE  NOT NULL,
    IsvykimoData   DATE  NOT NULL,
    CONSTRAINT FK_AplankymoLaikotarpis_Rezervacija
        FOREIGN KEY (RezervacijaID) REFERENCES Rezervacija(RezervacijaID)
);

------------------------------------------------------------
-- SVEČIAS
------------------------------------------------------------
CREATE TABLE Svecias (
    SveciasID      INT IDENTITY(1,1) PRIMARY KEY,
    RezervacijaID  INT            NOT NULL,
    Vardas         NVARCHAR(100)  NOT NULL,
    Pavarde        NVARCHAR(100)  NOT NULL,
    GimimoData     DATE           NULL,
    CONSTRAINT FK_Svecias_Rezervacija
        FOREIGN KEY (RezervacijaID) REFERENCES Rezervacija(RezervacijaID)
);

------------------------------------------------------------
-- APMOKĖJIMAS
------------------------------------------------------------
CREATE TABLE Apmokejimas (
    ApmokejimasID     INT IDENTITY(1,1) PRIMARY KEY,
    NaudotojasID      INT            NOT NULL,
    RezervacijaID     INT            NOT NULL,
    Data              DATE           NOT NULL,
    Suma              DECIMAL(10,2)  NOT NULL,
    ApmokejimoBusena  NVARCHAR(20)   NOT NULL
        CHECK (ApmokejimoBusena IN ('Apmoketas','Neapmoketas')),
    StripeID          NVARCHAR(100)  NULL,
    CONSTRAINT FK_Apmokejimas_Naudotojas
        FOREIGN KEY (NaudotojasID) REFERENCES Naudotojas(NaudotojasID),
    CONSTRAINT FK_Apmokejimas_Rezervacija
        FOREIGN KEY (RezervacijaID) REFERENCES Rezervacija(RezervacijaID)
);

------------------------------------------------------------
-- ATSILIEPIMAS
------------------------------------------------------------
CREATE TABLE Atsiliepimas (
    AtsiliepimasID  INT IDENTITY(1,1) PRIMARY KEY,
    NaudotojasID    INT            NOT NULL,
    RezervacijaID   INT            NOT NULL,
    Komentaras      NVARCHAR(2000) NULL,
    Nuotrauka       NVARCHAR(500)  NULL,
    Data            DATE           NOT NULL,
    KambarysID      INT            NOT NULL,
    CONSTRAINT FK_Atsiliepimas_Naudotojas
        FOREIGN KEY (NaudotojasID) REFERENCES Naudotojas(NaudotojasID),
    CONSTRAINT FK_Atsiliepimas_Rezervacija
        FOREIGN KEY (RezervacijaID) REFERENCES Rezervacija(RezervacijaID),
    CONSTRAINT FK_Atsiliepimas_Kambarys
        FOREIGN KEY (KambarysID) REFERENCES Kambarys(KambarysID)
);

------------------------------------------------------------
-- ĮVERTINIMAS
------------------------------------------------------------
CREATE TABLE Ivertinimas (
    IvertinimasID  INT IDENTITY(1,1) PRIMARY KEY,
    AtsiliepimasID INT           NOT NULL,
    Balas          INT           NOT NULL,
    Kriterijus     NVARCHAR(20)  NOT NULL
        CHECK (Kriterijus IN ('Svara','Aptarnavimas','Patogumai')),
    CONSTRAINT FK_Ivertinimas_Atsiliepimas
        FOREIGN KEY (AtsiliepimasID) REFERENCES Atsiliepimas(AtsiliepimasID)
);


