--Passanger Table Search
CREATE OR ALTER PROCEDURE SearchPassenger
    @Input VARCHAR(50)
AS
BEGIN
    SELECT *
    FROM Passengers
    WHERE National_Id = @Input
END;
GO




--Update Passenger's information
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




-- Cancel Passenger's ticket
CREATE OR ALTER PROCEDURE CancelTicket
    @TID INT
AS
BEGIN
    DELETE FROM Tickets WHERE Ticket_ID = @TID;
END;
GO




-- Get Passenger's Flight History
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
        OR
        F.Status = 'Delayed'
    )

    ORDER BY F.Departure_Time DESC;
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