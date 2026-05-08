--User Table Search & Filter
CREATE OR ALTER PROCEDURE SearchUserByID
    @UserID INT
AS
BEGIN
    SELECT *
    FROM Users
    WHERE User_ID = @UserID;
END;
GO

CREATE OR ALTER PROCEDURE SearchUserByName
    @Name VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Users
    WHERE Name LIKE '%' + @Name + '%';
END;
GO

CREATE OR ALTER PROCEDURE FilterUsersByEmail
    @Email VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Users
    WHERE Email LIKE '%' + @Email + '%';
END;
GO

--Passanger Table Search & Filter

CREATE OR ALTER PROCEDURE SearchPassenger
    @Input VARCHAR(50)
AS
BEGIN
    SELECT *
    FROM Passengers
    WHERE National_Id = @Input
       OR Passport_No = @Input;
END;
GO

CREATE OR ALTER PROCEDURE FilterPassengersByNationality
    @Nationality VARCHAR(50)
AS
BEGIN
    SELECT *
    FROM Passengers
    WHERE Nationality = @Nationality;
END;
GO

CREATE OR ALTER PROCEDURE FilterPassengersByGender
    @Gender VARCHAR(10)
AS
BEGIN
    SELECT *
    FROM Passengers
    WHERE Gender = @Gender;
END;
GO

CREATE OR ALTER PROCEDURE SearchPassengerByName
    @Name VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Passengers
    WHERE Name LIKE '%' + @Name + '%';
END;
GO

CREATE OR ALTER PROCEDURE UpdatePassenger
    @NID VARCHAR(20),
    @Passport VARCHAR(50),
    @Nat VARCHAR(50),
    @Gen VARCHAR(10),
    @Name VARCHAR(100),
    @Email VARCHAR(100),
    @Phone VARCHAR(20)
AS
BEGIN
    UPDATE Passengers
    SET Passport_No = @Passport,
        Nationality = @Nat,
        Gender = @Gen,
        Name = @Name,
        Email = @Email,
        Phone_No = @Phone
    WHERE National_Id = @NID;
END;
GO

--Planes Table Search & Filter

CREATE OR ALTER PROCEDURE SearchPlane
    @PlaneID INT
AS
BEGIN
    SELECT *
    FROM Planes
    WHERE Plane_id = @PlaneID;
END;
GO

CREATE OR ALTER PROCEDURE SearchPlaneModel
    @Model VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Planes
    WHERE Plane_Model LIKE '%' + @Model + '%';
END;
GO

CREATE OR ALTER PROCEDURE FilterPlanesByCapacity
    @MinCapacity INT,
    @MaxCapacity INT
AS
BEGIN
    SELECT *
    FROM Planes
    WHERE Total_Capacity BETWEEN @MinCapacity AND @MaxCapacity;
END;
GO

--Pilots Table Search & Filter

CREATE OR ALTER PROCEDURE SearchPilot
    @PilotID INT
AS
BEGIN
    SELECT *
    FROM Pilots
    WHERE Pilot_Id = @PilotID;
END;
GO

CREATE OR ALTER PROCEDURE SearchPilotByName
    @Name VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Pilots
    WHERE Name LIKE '%' + @Name + '%';
END;
GO

--Flight Attendant Table Search & Filter

CREATE OR ALTER PROCEDURE SearchFlightAttendant
    @AttendantID INT
AS
BEGIN
    SELECT *
    FROM Flight_Attendants
    WHERE Flight_Att_Id = @AttendantID;
END;
GO

CREATE OR ALTER PROCEDURE SearchFlightAttendantByName
    @Name VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Flight_Attendants
    WHERE Name LIKE '%' + @Name + '%';
END;
GO

--Flights Table Search & Filter

CREATE OR ALTER PROCEDURE SearchFlight
    @FlightID INT
AS
BEGIN
    SELECT *
    FROM Flights
    WHERE Flight_Id = @FlightID;
END;
GO

CREATE OR ALTER PROCEDURE FilterFlightsByStatus
    @Status VARCHAR(50)
AS
BEGIN
    SELECT *
    FROM Flights
    WHERE Status = @Status
    ORDER BY Departure_Time DESC;
END;
GO

CREATE OR ALTER PROCEDURE SearchFlightsByOrigin
    @Origin VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Flights
    WHERE Origin LIKE '%' + @Origin + '%';
END;
GO

CREATE OR ALTER PROCEDURE SearchFlightsByDestination
    @Destination VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Flights
    WHERE Destination LIKE '%' + @Destination + '%';
END;
GO

CREATE OR ALTER PROCEDURE SearchFlightsDynamic
    @Keyword VARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Flights
    WHERE Origin LIKE '%' + @Keyword + '%'
       OR Destination LIKE '%' + @Keyword + '%'
       OR Status LIKE '%' + @Keyword + '%';
END;
GO

CREATE OR ALTER PROCEDURE FilterFlightsByPlane
    @PlaneID INT
AS
BEGIN
    SELECT *
    FROM Flights
    WHERE Plane_id = @PlaneID;
END;
GO


--Seats Table Search & Filter
CREATE OR ALTER PROCEDURE SearchSeat
    @SeatNumber VARCHAR(10)
AS
BEGIN
    SELECT *
    FROM Seats
    WHERE Seat_Number = @SeatNumber;
END;
GO

CREATE OR ALTER PROCEDURE FilterSeatsByClass
    @Class VARCHAR(50)
AS
BEGIN
    SELECT *
    FROM Seats
    WHERE Class = @Class;
END;
GO

CREATE OR ALTER PROCEDURE GetPlaneSeats
    @PlaneID INT
AS
BEGIN
    SELECT *
    FROM Seats
    WHERE Plane_id = @PlaneID;
END;
GO

--Tickets Table Search & Filter

CREATE OR ALTER PROCEDURE SearchTicket
    @TicketID INT
AS
BEGIN
    SELECT *
    FROM Tickets
    WHERE Ticket_ID = @TicketID;
END;
GO

CREATE OR ALTER PROCEDURE FilterTicketsByStatus
    @Status VARCHAR(50)
AS
BEGIN
    SELECT *
    FROM Tickets
    WHERE Status = @Status;
END;
GO

CREATE OR ALTER PROCEDURE GetPassengerTickets
    @NationalID VARCHAR(20)
AS
BEGIN
    SELECT *
    FROM Tickets
    WHERE National_Id = @NationalID;
END;
GO

CREATE OR ALTER PROCEDURE GetFlightTickets
    @FlightID INT
AS
BEGIN
    SELECT *
    FROM Tickets
    WHERE Flight_Id = @FlightID;
END;
GO

CREATE OR ALTER PROCEDURE CheckSeatAvailability
    @FlightID INT,
    @SeatID INT
AS
BEGIN
    SELECT COUNT(*) AS SeatCount
    FROM Tickets
    WHERE Flight_Id = @FlightID
      AND Seat_Id = @SeatID;
END;
GO

CREATE OR ALTER PROCEDURE GetOccupiedSeats
    @FlightID INT
AS
BEGIN
    SELECT Seat_Id
    FROM Tickets
    WHERE Flight_Id = @FlightID;
END;
GO

CREATE OR ALTER PROCEDURE CancelTicket
    @TID INT
AS
BEGIN
    DELETE FROM Tickets WHERE Ticket_ID = @TID;
END;
GO

-- other procedures

CREATE OR ALTER PROCEDURE GetFullFlightDetails
    @FlightID INT
AS
BEGIN
    SELECT
        F.Flight_Id,
        F.Origin,
        F.Destination,
        F.Departure_Time,
        F.Arrival_Time,
        F.Status,

        P.Plane_Model,

        PI.Name AS Pilot_Name,

        FA.Name AS Flight_Attendant_Name

    FROM Flights F

    INNER JOIN Planes P
        ON F.Plane_id = P.Plane_id

    LEFT JOIN Flight_Pilot_Map FPM
        ON F.Flight_Id = FPM.Flight_Id

    LEFT JOIN Pilots PI
        ON FPM.Pilot_Id = PI.Pilot_Id

    LEFT JOIN Flight_Attendant_Map FAM
        ON F.Flight_Id = FAM.Flight_Id

    LEFT JOIN Flight_Attendants FA
        ON FAM.Flight_Att_Id = FA.Flight_Att_Id

    WHERE F.Flight_Id = @FlightID;
END;
GO

-- GetPassengerFlightHistory (FORM 2)
-- NEEDS EDITING TABLES TO BE COMPATIBLE WITH EACH OTHER

CREATE OR ALTER PROCEDURE GetPassengerFlightHistory
    @NationalID VARCHAR(20)
AS
BEGIN
    SELECT
        T.Ticket_ID,
        P.Name AS Passenger_Name,
        P.Passport_No,

        F.Flight_Id,
        F.Origin,
        F.Destination,
        F.Departure_Time,
        F.Arrival_Time,
        F.Status,

        S.Seat_Number,
        S.Class,

        T.Price

    FROM Passengers P

    INNER JOIN Tickets T
        ON P.National_Id = T.National_Id

    INNER JOIN Flights F
        ON T.Flight_Id = F.Flight_Id

    INNER JOIN Seats S
        ON T.Seat_Id = S.Seat_Id

    WHERE P.National_Id = @NationalID

    AND
    (
        F.Status = 'Scheduled'
        OR
        F.Status = 'Completed'
    )

    ORDER BY F.Departure_Time DESC;
END;
GO


-- GetPilotRosterHistory (FORM 3)

CREATE OR ALTER PROCEDURE GetPilotRosterHistory
    @PilotID INT
AS
BEGIN
    SELECT
        P.Name AS Pilot_Name,

        F.Flight_Id,
        F.Origin,
        F.Destination,
        F.Departure_Time,
        F.Arrival_Time,
        F.Status

    FROM Pilots P

    INNER JOIN Flight_Pilot_Map FP
        ON P.Pilot_Id = FP.Pilot_Id

    INNER JOIN Flights F
        ON FP.Flight_Id = F.Flight_Id

    WHERE P.Pilot_Id = @PilotID

    AND
    (
        F.Status = 'Scheduled'
        OR
        F.Status = 'Completed'
    )

    ORDER BY F.Departure_Time DESC;
END;
GO

-- GetAttendantRosterHistory (FORM 3)

CREATE OR ALTER PROCEDURE GetAttendantRosterHistory
    @AttendantID INT
AS
BEGIN
    SELECT
        FA.Name AS Flight_Attendant_Name,

        F.Flight_Id,
        F.Origin,
        F.Destination,
        F.Departure_Time,
        F.Arrival_Time,
        F.Status

    FROM Flight_Attendants FA

    INNER JOIN Flight_Attendant_Map FAM
        ON FA.Flight_Att_Id = FAM.Flight_Att_Id

    INNER JOIN Flights F
        ON FAM.Flight_Id = F.Flight_Id

    WHERE FA.Flight_Att_Id = @AttendantID

    AND
    (
        F.Status = 'Scheduled'
        OR
        F.Status = 'Completed'
    )

    ORDER BY F.Departure_Time DESC;
END;
GO

-- SearchAndFilterFlights (FORM 5)
CREATE OR ALTER PROCEDURE SearchAndFilterFlights
(
    @Keyword VARCHAR(100) = NULL,
    @Status VARCHAR(50) = NULL
)
AS
BEGIN

    SELECT
        Flight_Id,
        Origin,
        Destination,
        Departure_Time,
        Arrival_Time,
        Status,
        Plane_id

    FROM Flights

    WHERE
    (
        @Keyword IS NULL
        OR
        Origin LIKE '%' + @Keyword + '%'
        OR
        Destination LIKE '%' + @Keyword + '%'
    )

    AND
    (
        @Status IS NULL
        OR
        Status = @Status
    )

    ORDER BY Departure_Time DESC;

END;
GO
-- This handles the specific Requirement: "Automatically change status to 'Delayed' if crew is canceled."
CREATE OR ALTER PROCEDURE CancelCrewShift 
    @FlightID INT, 
    @CrewID INT, 
    @Type VARCHAR(10) 
AS
BEGIN
    -- 1. Remove the mapping
    IF @Type = 'Pilot'
        DELETE FROM Flight_Pilot_Map WHERE Flight_Id = @FlightID AND Pilot_Id = @CrewID;
    ELSE
        DELETE FROM Flight_Attendant_Map WHERE Flight_Id = @FlightID AND Flight_Att_Id = @CrewID;

    -- 2. Requirement: Update Flight status to Delayed
    UPDATE Flights SET Status = 'Delayed' WHERE Flight_Id = @FlightID;
END;
GO
CREATE PROCEDURE GetAttendantRosterHistory
    @AttendantID INT
AS
BEGIN
    SELECT f.Flight_Id, f.Origin, f.Destination, f.Departure_Date, f.Status
    FROM Flights f
    INNER JOIN Flight_Att_Roster r ON f.Flight_Id = r.Flight_Id
    WHERE r.Flight_Att_Id = @AttendantID
END
GO
-- Crew Management Procedures

CREATE OR ALTER PROCEDURE SearchPilot
    @PilotID INT
AS
BEGIN
    SELECT Pilot_Id, Name, Email
    FROM Pilots
    WHERE Pilot_Id = @PilotID;
END;
GO

CREATE OR ALTER PROCEDURE SearchFlightAttendant
    @AttendantID INT
AS
BEGIN
    SELECT Flight_Att_Id, Name, Email
    FROM Flight_Attendants
    WHERE Flight_Att_Id = @AttendantID;
END;
GO

CREATE OR ALTER PROCEDURE GetPilotRosterHistory
    @PilotID INT
AS
BEGIN
    SELECT
        F.Flight_Id,
        F.Origin,
        F.Destination,
        F.Departure_Time,
        F.Arrival_Time,
        F.Status
    FROM Flights F
    INNER JOIN Flight_Pilot_Map FP
        ON F.Flight_Id = FP.Flight_Id
    WHERE FP.Pilot_Id = @PilotID
    ORDER BY F.Departure_Time DESC;
END;
GO

CREATE OR ALTER PROCEDURE GetAttendantRosterHistory
    @AttendantID INT
AS
BEGIN
    SELECT
        F.Flight_Id,
        F.Origin,
        F.Destination,
        F.Departure_Time,
        F.Arrival_Time,
        F.Status
    FROM Flights F
    INNER JOIN Flight_Attendant_Map FAM
        ON F.Flight_Id = FAM.Flight_Id
    WHERE FAM.Flight_Att_Id = @AttendantID
    ORDER BY F.Departure_Time DESC;
END;
GO

CREATE OR ALTER PROCEDURE CancelCrewShift
    @FlightID INT,
    @CrewID INT,
    @Type VARCHAR(20)
AS
BEGIN
    IF @Type = 'Pilot'
    BEGIN
        DELETE FROM Flight_Pilot_Map
        WHERE Flight_Id = @FlightID
          AND Pilot_Id = @CrewID;
    END

    ELSE IF @Type = 'Attendant'
    BEGIN
        DELETE FROM Flight_Attendant_Map
        WHERE Flight_Id = @FlightID
          AND Flight_Att_Id = @CrewID;
    END

    UPDATE Flights
    SET Status = 'Delayed'
    WHERE Flight_Id = @FlightID;
END;
GO