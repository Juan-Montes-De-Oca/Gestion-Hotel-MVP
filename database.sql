CREATE DATABASE HotelDB;

USE HotelDB;

CREATE TABLE Rooms (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Number INT NOT NULL UNIQUE,
    Category VARCHAR(20) NOT NULL,
    Type VARCHAR(80) NOT NULL,
    PricePerNight DECIMAL(10,2) NOT NULL,
    Days INT NOT NULL DEFAULT 1,
    Status VARCHAR(30) NOT NULL DEFAULT 'Disponible',
    Details VARCHAR(200) NOT NULL DEFAULT 'Estándar',
    FloorLevel INT NULL,
    BedCount INT NULL,
    HasJacuzzi BIT NULL,
    HasBalcony BIT NULL
);
