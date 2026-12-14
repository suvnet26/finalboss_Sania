-- Databasen för hotellsystemnet med tabeller, relationer och begränsningar

CREATE DATABASE yh_sania_Hotellsystem;

USE yh_sania_Hotellsystem;

CREATE TABLE RoomType (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(64) NOT NULL
);

CREATE TABLE Customer (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(64) NOT NULL,
    Email VARCHAR(64) NOT NULL,
    PhoneNumber VARCHAR(32) NOT NULL
);

CREATE TABLE Room (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    RoomNumber INT NOT NULL UNIQUE,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    IsAvailable BOOL NOT NULL,
    RoomTypeId INT NOT NULL,
    FOREIGN KEY (RoomTypeId) REFERENCES RoomType(Id)
);

CREATE TABLE Booking (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ArrivalDate DATE NOT NULL,
    DepartureDate DATE NOT NULL,
    CustomerId INT NOT NULL,
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id),
    CHECK ( DepartureDate > ArrivalDate )
);

CREATE TABLE  BookingRoom (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    BookingId INT NOT NULL,
    RoomID INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    CheckinDate DATETIME NULL,
    CheckoutDate DATETIME NULL,
    FOREIGN KEY (BookingId) REFERENCES Booking(Id),
    FOREIGN KEY (RoomId) REFERENCES Room(Id),
    UNIQUE (BookingId, RoomId)
);

CREATE TABLE Review (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Comment TEXT NOT NULL,
    ReviewDate DATE NOT NULL,
    CustomerId INT NOT NULL,
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id)
);