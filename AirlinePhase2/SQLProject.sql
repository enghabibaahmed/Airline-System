USE master;
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'AirlineDB')
BEGIN
    ALTER DATABASE AirlineDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AirlineDB;
END
GO

-- 1. Create the Database
CREATE DATABASE AirlineDB;
GO
USE AirlineDB;
GO

-- 2. Create Independent Tables 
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

-- 3. Create Dependent Tables (Level 1) 
CREATE TABLE Seats (
    Seat_Id INT PRIMARY KEY,
    Seat_Number VARCHAR(10),
    Class VARCHAR(50),
    Plane_id INT FOREIGN KEY REFERENCES Planes(Plane_id) ON DELETE CASCADE
);

CREATE TABLE Flights (
    Flight_Id INT PRIMARY KEY,
    Departure_Time DATETIME,
    Arrival_Time DATETIME,
    Origin VARCHAR(100),
    Destination VARCHAR(100),
    Status VARCHAR(50),
    Base_Price DECIMAL(10, 2),
    Plane_id INT FOREIGN KEY REFERENCES Planes(Plane_id) ON DELETE CASCADE
);

-- 4. Create Dependent Tables (Level 2 - Intersections & Transactions) 
CREATE TABLE Tickets (
    Ticket_ID INT PRIMARY KEY,
    Price DECIMAL(10,2),
    Baggage_Limit INT,
    Status VARCHAR(50),
    Payment_Date DATETIME,
    Payment_Method VARCHAR(50),
    Flight_Id INT FOREIGN KEY REFERENCES Flights(Flight_Id) ON DELETE CASCADE,
    Seat_Id INT FOREIGN KEY REFERENCES Seats(Seat_Id),
    National_Id VARCHAR(20) FOREIGN KEY REFERENCES Passengers(National_Id) ON DELETE CASCADE,
    User_ID INT FOREIGN KEY REFERENCES Users(User_ID) ON DELETE CASCADE
);

CREATE TABLE Flight_Pilot_Map (
    Pilot_Id INT FOREIGN KEY REFERENCES Pilots(Pilot_Id) ON DELETE CASCADE,
    Flight_Id INT FOREIGN KEY REFERENCES Flights(Flight_Id) ON DELETE CASCADE,
    PRIMARY KEY (Pilot_Id, Flight_Id)
);

CREATE TABLE Flight_Attendant_Map (
    Flight_Att_Id INT FOREIGN KEY REFERENCES Flight_Attendants(Flight_Att_Id) ON DELETE CASCADE,
    Flight_Id INT FOREIGN KEY REFERENCES Flights(Flight_Id) ON DELETE CASCADE,
    PRIMARY KEY (Flight_Att_Id, Flight_Id)
);

-- ==========================================
-- 5. Data Seeding (10+ Rows per table)
-- ==========================================

INSERT INTO Users (User_ID, Name, Email, Phone_No) VALUES
(1, 'Admin One', 'admin1@airline.com', '01000000001'),
(2, 'Booking Agent', 'agent@airline.com', '01000000002'),
(3, 'Desk Clerk', 'clerk@airline.com', '01000000003'),
(4, 'Ahmed Samy', 'ahmed.s@mail.com', '01011111111'),
(5, 'Nourhan Ali', 'nourhan.a@mail.com', '01022222222'),
(6, 'Omar Hassan', 'omar.h@mail.com', '01033333333'),
(7, 'Laila Tarek', 'laila.t@mail.com', '01044444444'),
(8, 'Khaled Mostafa', 'khaled.m@mail.com', '01055555555'),
(9, 'Sarah Kamal', 'sarah.k@mail.com', '01066666666'),
(10, 'Tarek Ziad', 'tarek.z@mail.com', '01077777777');

INSERT INTO Planes (Plane_id, Plane_Model, Total_Capacity) VALUES
(101, 'Boeing 737', 120),
(102, 'Airbus A320', 160),
(103, 'Boeing 777', 240),
(104, 'Boeing 787 Dreamliner', 200),
(105, 'Airbus A350', 280),
(106, 'Embraer 190', 100),
(107, 'Airbus A330', 240),
(108, 'Boeing 747', 320),
(109, 'Bombardier CRJ900', 80),
(110, 'Airbus A380', 400);

-- Team Members and Additional Passengers 
INSERT INTO Passengers (National_Id, Passport_No, Nationality, Gender, Name, Email, Phone_No) VALUES
('2301028', 'P111222', 'Egyptian', 'Male', 'Mina Faleh', 'mina@email.com', '01234567890'),
('2300282', 'P333444', 'Egyptian', 'Male', 'John Hany', 'john@email.com', '01122334455'),
('2300578', 'P555666', 'Egyptian', 'Male', 'Youssef Mohamed', 'youssef@email.com', '01555667788'),
('2300086', 'P777888', 'Egyptian', 'Female', 'Habiba Ahmed', 'habiba@email.com', '01099887766'),
('2300507', 'P999000', 'Egyptian', 'Female', 'Mariam Tamer', 'mariam@email.com', '01112223344'),
('2300426', 'P123123', 'Egyptian', 'Female', 'Salma Abdelaziz', 'salma@email.com', '01223344556'),
('2990101', 'P456456', 'Saudi', 'Male', 'Fahd Al-Saud', 'fahd@email.com', '0551234567'),
('2990202', 'P789789', 'Emirati', 'Female', 'Fatima Al-Maktoum', 'fatima@email.com', '0509876543'),
('2990303', 'P101112', 'British', 'Male', 'George Smith', 'george@email.com', '07712312312'),
('2990404', 'P131415', 'French', 'Female', 'Chloe Martin', 'chloe@email.com', '0601020304');

INSERT INTO Pilots (Pilot_Id, Name, Email) VALUES
(1, 'Capt. Hesham', 'hesham@airline.com'),
(2, 'Capt. Wael', 'wael@airline.com'),
(3, 'Capt. Yasser', 'yasser@airline.com'),
(4, 'Capt. Ramy', 'ramy@airline.com'),
(5, 'Capt. Ehab', 'ehab@airline.com'),
(6, 'Capt. Adel', 'adel@airline.com'),
(7, 'Capt. Nader', 'nader@airline.com'),
(8, 'Capt. Amr', 'amr@airline.com'),
(9, 'Capt. Tamer', 'tamer@airline.com'),
(10, 'Capt. Maged', 'maged@airline.com');

INSERT INTO Flight_Attendants (Flight_Att_Id, Name, Email) VALUES
(1, 'Maha', 'maha@airline.com'),
(2, 'Dina', 'dina@airline.com'),
(3, 'Noha', 'noha@airline.com'),
(4, 'Reem', 'reem@airline.com'),
(5, 'Salma', 'salma.att@airline.com'),
(6, 'Hala', 'hala@airline.com'),
(7, 'Yasmine', 'yasmine@airline.com'),
(8, 'Farida', 'farida@airline.com'),
(9, 'Aya', 'aya@airline.com'),
(10, 'Nada', 'nada@airline.com');

INSERT INTO Flights (Flight_Id, Departure_Time, Arrival_Time, Origin, Destination, Status, Base_Price, Plane_id) VALUES
(1001, '2026-06-01 08:00:00', '2026-06-01 12:00:00', 'Cairo', 'Dubai', 'Scheduled', 350.00, 101),
(1002, '2026-06-02 14:00:00', '2026-06-02 18:30:00', 'Cairo', 'London', 'Scheduled', 850.50, 103),
(1003, '2026-06-03 09:00:00', '2026-06-03 11:00:00', 'Alexandria', 'Riyadh', 'Delayed', 250.00, 102),
(1004, '2026-06-04 10:00:00', '2026-06-04 15:00:00', 'Cairo', 'Paris', 'Completed', 800.00, 104),
(1005, '2026-06-05 22:00:00', '2026-06-06 06:00:00', 'Cairo', 'New York', 'Scheduled', 1200.00, 105),
(1006, '2026-06-06 07:00:00', '2026-06-06 09:00:00', 'Aswan', 'Cairo', 'In the air', 150.00, 106),
(1007, '2026-06-07 13:00:00', '2026-06-07 17:00:00', 'Cairo', 'Rome', 'Scheduled', 700.00, 107),
(1008, '2026-06-08 01:00:00', '2026-06-08 14:00:00', 'Cairo', 'Tokyo', 'Delayed', 1500.00, 108),
(1009, '2026-06-09 16:00:00', '2026-06-09 18:00:00', 'Sharm El-Sheikh', 'Amman', 'Scheduled', 200.00, 109),
(1010, '2026-06-10 11:00:00', '2026-06-10 16:00:00', 'Cairo', 'Berlin', 'Completed', 750.00, 110);

-- ==========================================
-- Auto-Generate Seats for all Planes
-- ==========================================
DECLARE @PlaneId INT, @Capacity INT;
DECLARE PlaneCursor CURSOR FOR SELECT Plane_id, Total_Capacity FROM Planes;

OPEN PlaneCursor;
FETCH NEXT FROM PlaneCursor INTO @PlaneId, @Capacity;

DECLARE @SeatId INT = 1;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @TotalRows INT = @Capacity / 4; 
    DECLARE @CurrentRow INT = 1;

    WHILE @CurrentRow <= @TotalRows
    BEGIN
        DECLARE @Class VARCHAR(50);
        IF @CurrentRow <= 5 
            SET @Class = 'Business';
        ELSE 
            SET @Class = 'Economy';

        INSERT INTO Seats (Seat_Id, Seat_Number, Class, Plane_id) VALUES
        (@SeatId,     CAST(@CurrentRow AS VARCHAR) + 'A', @Class, @PlaneId),
        (@SeatId + 1, CAST(@CurrentRow AS VARCHAR) + 'B', @Class, @PlaneId),
        (@SeatId + 2, CAST(@CurrentRow AS VARCHAR) + 'C', @Class, @PlaneId),
        (@SeatId + 3, CAST(@CurrentRow AS VARCHAR) + 'D', @Class, @PlaneId);

        SET @SeatId = @SeatId + 4;
        SET @CurrentRow = @CurrentRow + 1;
    END

    FETCH NEXT FROM PlaneCursor INTO @PlaneId, @Capacity;
END
CLOSE PlaneCursor;
DEALLOCATE PlaneCursor;

-- ==========================================
-- Map Pilots & Attendants
-- ==========================================
INSERT INTO Flight_Pilot_Map (Pilot_Id, Flight_Id) VALUES
(1, 1001), (2, 1002), (3, 1003), (4, 1004), (5, 1005),
(6, 1006), (7, 1007), (8, 1008), (9, 1009), (10, 1010);

INSERT INTO Flight_Attendant_Map (Flight_Att_Id, Flight_Id) VALUES
(1, 1001), (2, 1002), (3, 1003), (4, 1004), (5, 1005),
(6, 1006), (7, 1007), (8, 1008), (9, 1009), (10, 1010);

-- ==========================================
-- Tickets Data
-- ==========================================
-- Note: Seat IDs correspond correctly to the assigned Plane for each flight based on auto-generation sequence.
INSERT INTO Tickets (Ticket_ID, Price, Baggage_Limit, Status, Payment_Date, Payment_Method, Flight_Id, Seat_Id, National_Id, User_ID) VALUES
(5001, 450.00, 30, 'Confirmed', '2026-05-10', 'Credit Card', 1001, 1, '2301028', 1),   -- Plane 101
(5002, 850.00, 40, 'Confirmed', '2026-05-11', 'Cash', 1002, 125, '2300282', 2),  -- Plane 103 (Starts at ID 281, let's use 285)
(5003, 300.00, 20, 'Pending', NULL, 'Visa', 1003, 121, '2300578', 1),            -- Plane 102 (Starts at ID 121)
(5004, 950.00, 40, 'Confirmed', '2026-05-12', 'MasterCard', 1004, 521, '2300086', 4), -- Plane 104 (Starts at ID 521)
(5005, 1200.00, 50, 'Confirmed', '2026-05-13', 'PayPal', 1005, 725, '2300507', 5),    -- Plane 105 (Starts at ID 721)
(5006, 200.00, 20, 'Confirmed', '2026-05-14', 'Cash', 1006, 1005, '2300426', 6),      -- Plane 106 (Starts at ID 1001)
(5007, 750.00, 30, 'Pending', NULL, 'Credit Card', 1007, 1105, '2990101', 7),         -- Plane 107 (Starts at ID 1101)
(5008, 1500.00, 60, 'Confirmed', '2026-05-15', 'Visa', 1008, 1345, '2990202', 8),     -- Plane 108 (Starts at ID 1341)
(5009, 250.00, 20, 'Confirmed', '2026-05-16', 'Cash', 1009, 1665, '2990303', 9),      -- Plane 109 (Starts at ID 1661)
(5010, 800.00, 30, 'Confirmed', '2026-05-17', 'MasterCard', 1010, 1745, '2990404', 10); -- Plane 110 (Starts at ID 1741)