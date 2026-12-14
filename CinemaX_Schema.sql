-- CinemaX Database Project
-- 01_CinemaX_Schema.sql

IF DB_ID(N'CinemaX') IS NULL
BEGIN
    CREATE DATABASE CinemaX;
END;
GO

USE CinemaX;
GO

-- 1) Drop existing tables

DROP TABLE IF EXISTS Tickets;
DROP TABLE IF EXISTS Payments;
DROP TABLE IF EXISTS Bookings;
DROP TABLE IF EXISTS Movie_Cast;
DROP TABLE IF EXISTS Movies_Genres;
DROP TABLE IF EXISTS Showtimes;
DROP TABLE IF EXISTS Seats;
DROP TABLE IF EXISTS Halls;
DROP TABLE IF EXISTS Cinemas;
DROP TABLE IF EXISTS Customers;
DROP TABLE IF EXISTS People;
DROP TABLE IF EXISTS Genres;
DROP TABLE IF EXISTS Movies;


-- 2) Movies

CREATE TABLE Movies(
    MoviesID INT IDENTITY(1,1) CONSTRAINT PK_Movies PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Overview NVARCHAR(MAX) NULL,
    Runtime INT NOT NULL,
    ReleaseDate DATE NULL,
    Rating DECIMAL(3,1),
    PosterPath NVARCHAR(300) NULL,
    CONSTRAINT CK_Movies_Runtime CHECK (Runtime > 0),
    CONSTRAINT CK_Movies_Rating CHECK (Rating BETWEEN 0 AND 10)
);


-- 3) Genres

CREATE TABLE Genres(
    GenreID INT IDENTITY(1,1) CONSTRAINT PK_Genres PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_Genres_Name UNIQUE(Name)
);


-- 4) Movies_Genres

CREATE TABLE Movies_Genres(
    MoviesID INT NOT NULL,
    GenreID INT NOT NULL,
    CONSTRAINT pk_Movies_Genres PRIMARY KEY (MoviesID, GenreID),
    CONSTRAINT fk_MG_Movie FOREIGN KEY (MoviesID)
        REFERENCES Movies(MoviesID) ON DELETE CASCADE,
    CONSTRAINT fk_MG_Genres FOREIGN KEY (GenreID)
        REFERENCES Genres(GenreID) ON DELETE CASCADE
);


-- 5) People

CREATE TABLE People(
    PersonID INT IDENTITY(1,1) CONSTRAINT PK_People PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL
);


-- 6) Movie_Cast

CREATE TABLE Movie_Cast(
    MoviesID INT NOT NULL,
    PersonID INT NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    CharacterName NVARCHAR(120) NULL,
    CONSTRAINT pk_Movie_Cast PRIMARY KEY (MoviesID, PersonID, Role),
    CONSTRAINT fk_MC_Movie FOREIGN KEY (MoviesID)
        REFERENCES Movies(MoviesID) ON DELETE CASCADE,
    CONSTRAINT fk_MC_Person FOREIGN KEY (PersonID)
        REFERENCES People(PersonID),
    CONSTRAINT chk_MC_Role CHECK (Role IN ('Actor', 'Director'))
);


-- 7) Cinemas

CREATE TABLE Cinemas(
    CinemaID INT IDENTITY(1,1) CONSTRAINT PK_Cinemas PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    City NVARCHAR(60) NOT NULL,
    Adress NVARCHAR(200) NULL
);


-- 8) Halls

CREATE TABLE Halls(
    HallID INT IDENTITY(1,1) CONSTRAINT PK_Halls PRIMARY KEY,
    CinemaID INT NOT NULL,
    HallName NVARCHAR(50) NOT NULL,
    HallType NVARCHAR(10) NOT NULL,
    CONSTRAINT fk_Hall_Cinema FOREIGN KEY (CinemaID)
        REFERENCES Cinemas(CinemaID),
    CONSTRAINT uq_Hall_Name UNIQUE (CinemaID, HallID),
    CONSTRAINT chk_Hall_Type CHECK (HallType IN (N'2D', N'3D', N'IMAX'))
);


-- 9) Seats

CREATE TABLE Seats(
    SeatID INT IDENTITY(1,1) CONSTRAINT PK_Seats PRIMARY KEY,
    HallID INT NOT NULL,
    RowLabel CHAR(1) NOT NULL,
    SeatType NVARCHAR(10) NOT NULL CONSTRAINT DF_Seats_Type DEFAULT N'Regular',
    SeatNumber INT NOT NULL,
    CONSTRAINT fk_Seat_Hall FOREIGN KEY (HallID)
        REFERENCES Halls(HallID),
    CONSTRAINT uq_Seat UNIQUE (HallID, SeatNumber, RowLabel),
    CONSTRAINT CK_Seats_Number CHECK (SeatNumber > 0),
    CONSTRAINT chk_Seat_Type CHECK (SeatType IN ('Regular', 'Vip'))
);


-- 10) Showtimes

CREATE TABLE Showtimes(
    ShowtimeID INT IDENTITY(1,1) CONSTRAINT PK_Showtimes PRIMARY KEY,
    MoviesID INT NOT NULL,
    HallID INT NOT NULL,
    StartTime DATETIME NOT NULL,
    Price DECIMAL(8,2) NOT NULL,
    CONSTRAINT uq_Hall_StratTime UNIQUE (StartTime, HallID),
    CONSTRAINT CK_Showtimes_Price CHECK (Price >= 0),
    CONSTRAINT fk_Hall_Moive FOREIGN KEY (MoviesID)
        REFERENCES Movies(MoviesID),
    CONSTRAINT fk_ST_Hall FOREIGN KEY (HallID)
        REFERENCES Halls(HallID)
);


-- 11) Customers

CREATE TABLE Customers(
    CustomerID INT IDENTITY(1,1) CONSTRAINT PK_Customers PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL,
    Email NVARCHAR(255) UNIQUE,
    Phone NVARCHAR(20) NULL,
    PasswordHash NVARCHAR(128) NOT NULL,
    Role NVARCHAR(10) NOT NULL CONSTRAINT DF_Customers_Role DEFAULT N'Customer',
    CONSTRAINT CK_Customers_Role CHECK (Role IN (N'Customer', N'Staff', N'Admin')),
    JoinDate DATE NOT NULL CONSTRAINT DF_Customers_Join DEFAULT (CAST(GETDATE() AS DATE))
);


-- 12) Bookings

CREATE TABLE Bookings(
    BookingID INT IDENTITY(1,1) CONSTRAINT PK_Bookings PRIMARY KEY,
    CustomerID INT NOT NULL,
    ShowtimeID INT NOT NULL,
    BookingDate DATETIME NOT NULL CONSTRAINT DF_Bookings_Date DEFAULT (GETDATE()),
    Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Bookings_Status DEFAULT N'Confirmed',
    CONSTRAINT chk_Bookings_Status CHECK (Status IN ('Confirmed', 'Cancelled')),
    CONSTRAINT fk_Customer FOREIGN KEY (CustomerID)
        REFERENCES Customers(CustomerID),
    CONSTRAINT fk_Showtime FOREIGN KEY (ShowtimeID)
        REFERENCES Showtimes(ShowtimeID)
);


-- 13) Tickets

CREATE TABLE Tickets(
    TicketID INT IDENTITY(1,1) CONSTRAINT PK_Tickets PRIMARY KEY,
    BookingID INT NOT NULL,
    SeatID INT NOT NULL,
    ShowtimeID INT NOT NULL,
    Price DECIMAL(8,2) NOT NULL,
    CONSTRAINT CK_Tickets_Price CHECK (Price >= 0),
    CONSTRAINT uq_Showtime_Seat UNIQUE (ShowtimeID, SeatID),
    CONSTRAINT fk_Seat_Showtime FOREIGN KEY (ShowtimeID)
        REFERENCES Showtimes(ShowtimeID),
    CONSTRAINT fk_Booking_Showtime FOREIGN KEY (BookingID)
        REFERENCES Bookings(BookingID),
    CONSTRAINT fk_Booking_Seat FOREIGN KEY (SeatID)
        REFERENCES Seats(SeatID)
);


-- 13) Payments

CREATE TABLE Payments(
    PaymentID INT IDENTITY(1,1) CONSTRAINT PK_Payments PRIMARY KEY,
    BookingID INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL CONSTRAINT CK_Payments_Amount CHECK (Amount >= 0),
    Method NVARCHAR(20) NOT NULL,
    PaidAt DATETIME NOT NULL CONSTRAINT DF_Payments_PaidAt DEFAULT (GETDATE()),
    CONSTRAINT UQ_Payments_Booking UNIQUE (BookingID),
    CONSTRAINT chk_Method CHECK (Method IN ('Card', 'Cash')),
    CONSTRAINT fk_Booking_Payment FOREIGN KEY (BookingID)
        REFERENCES Bookings(BookingID)
);
