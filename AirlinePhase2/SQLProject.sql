-- 1. Create the Database
CREATE DATABASE AirlineDB;
GO
USE AirlineDB;
GO

-- 2. Create Independent Tables [cite: 37, 52, 56, 14, 18]
CREATE TABLE Users (
    User_ID INT PRIMARY KEY,
    Name VARCHAR(100),
    Email VARCHAR(100),
    Phone_No VARCHAR(20)
);

CREATE TABLE Planes (
    Plane_id INT PRIMARY KEY,
    Plane_Model VARCHAR(50),
    Total_Capacity INT
);

CREATE TABLE Passengers (
    National_Id VARCHAR(20) PRIMARY KEY,
    Passport_No VARCHAR(50),
    Nationality VARCHAR(50),
    Gender VARCHAR(10),
    Name VARCHAR(100),
    Email VARCHAR(100),
    Phone_No VARCHAR(20)
);

CREATE TABLE Pilots (
    Pilot_Id INT PRIMARY KEY,
    Name VARCHAR(100),
    Email VARCHAR(100)
);

CREATE TABLE Flight_Attendants (
    Flight_Att_Id INT PRIMARY KEY,
    Name VARCHAR(100),
    Email VARCHAR(100)
);

-- 3. Create Dependent Tables (Level 1) [cite: 60, 28]
CREATE TABLE Seats (
    Seat_Id INT PRIMARY KEY,
    Seat_Number VARCHAR(10),
    Class VARCHAR(50),
    Plane_id INT FOREIGN KEY REFERENCES Planes(Plane_id)
);

CREATE TABLE Flights (
    Flight_Id INT PRIMARY KEY,
    Departure_Time DATETIME,
    Arrival_Time DATETIME,
    Origin VARCHAR(100),
    Destination VARCHAR(100),
    Status VARCHAR(50),
    Plane_id INT FOREIGN KEY REFERENCES Planes(Plane_id)
);

-- 4. Create Dependent Tables (Level 2 - Intersections & Transactions) [cite: 46, 80, 119]
CREATE TABLE Tickets (
    Ticket_ID INT PRIMARY KEY,
    Price DECIMAL(10,2),
    Baggage_Limit INT,
    Status VARCHAR(50),
    Payment_Date DATETIME,
    Payment_Method VARCHAR(50),
    Flight_Id INT FOREIGN KEY REFERENCES Flights(Flight_Id),
    Seat_Id INT FOREIGN KEY REFERENCES Seats(Seat_Id),
    National_Id VARCHAR(20) FOREIGN KEY REFERENCES Passengers(National_Id),
    User_ID INT FOREIGN KEY REFERENCES Users(User_ID)
);

CREATE TABLE Flight_Pilot_Map (
    Pilot_Id INT FOREIGN KEY REFERENCES Pilots(Pilot_Id),
    Flight_Id INT FOREIGN KEY REFERENCES Flights(Flight_Id),
    PRIMARY KEY (Pilot_Id, Flight_Id)
);

CREATE TABLE Flight_Attendant_Map (
    Flight_Att_Id INT FOREIGN KEY REFERENCES Flight_Attendants(Flight_Att_Id),
    Flight_Id INT FOREIGN KEY REFERENCES Flights(Flight_Id),
    PRIMARY KEY (Flight_Att_Id, Flight_Id)
);

-- ==========================================
-- 5. Data Seeding (Min 3 rows per table requirement)
-- ==========================================

INSERT INTO Users (User_ID, Name, Email, Phone_No) VALUES
(1, 'Admin One', 'admin1@airline.com', '01000000001'),
(2, 'Booking Agent', 'agent@airline.com', '01000000002'),
(3, 'Desk Clerk', 'clerk@airline.com', '01000000003');

INSERT INTO Planes (Plane_id, Plane_Model, Total_Capacity) VALUES
(101, 'Boeing 737', 150),
(102, 'Airbus A320', 180),
(103, 'Boeing 777', 300);

-- Using the IDs provided in your Phase 1 document [cite: 8]
INSERT INTO Passengers (National_Id, Passport_No, Nationality, Gender, Name, Email, Phone_No) VALUES
('2301028', 'P111222', 'Egyptian', 'Male', 'Mina', 'mina@email.com', '01234567890'),
('2300282', 'P333444', 'Egyptian', 'Male', 'John', 'john@email.com', '01122334455'),
('2300578', 'P555666', 'Egyptian', 'Male', 'Youssef', 'youssef@email.com', '01555667788');

INSERT INTO Flights (Flight_Id, Departure_Time, Arrival_Time, Origin, Destination, Status, Plane_id) VALUES
(1001, '2026-06-01 08:00:00', '2026-06-01 12:00:00', 'Cairo', 'Dubai', 'Scheduled', 101),
(1002, '2026-06-02 14:00:00', '2026-06-02 18:30:00', 'Cairo', 'London', 'Scheduled', 103),
(1003, '2026-06-03 09:00:00', '2026-06-03 11:00:00', 'Alexandria', 'Riyadh', 'Delayed', 102);

INSERT INTO Seats (Seat_Id, Seat_Number, Class, Plane_id) VALUES
(1, '1A', 'First Class', 101),
(2, '12B', 'Economy', 101),
(3, '5C', 'Business', 103);

INSERT INTO Tickets (Ticket_ID, Price, Baggage_Limit, Status, Payment_Date, Payment_Method, Flight_Id, Seat_Id, National_Id, User_ID) VALUES
(5001, 450.00, 30, 'Confirmed', '2026-05-10', 'Credit Card', 1001, 1, '2301028', 1),
(5002, 850.00, 40, 'Confirmed', '2026-05-11', 'Cash', 1002, 3, '2300282', 2),
(5003, 300.00, 20, 'Pending', NULL, 'Visa', 1003, 2, '2300578', 1);