CREATE DATABASE FlightDB;
GO

USE FlightDB;
GO


-- ============================================================
-- TABLE: Flights
-- ============================================================
CREATE TABLE Flights (
    FlightId         INT PRIMARY KEY IDENTITY(1,1),
    FlightNumber     VARCHAR(20)    NOT NULL UNIQUE,
    SourceCity       VARCHAR(100)   NOT NULL,
    DestinationCity  VARCHAR(100)   NOT NULL,
    DepartureTime    DATETIME       NOT NULL,
    Price            DECIMAL(10,2)  NOT NULL CHECK (Price > 0),
    AvailableSeats   INT            NOT NULL CHECK (AvailableSeats >= 0),
    IsActive         BIT            NOT NULL DEFAULT 1,
    CreatedAt        DATETIME       NOT NULL DEFAULT GETDATE(),
    UpdatedAt        DATETIME       NULL,
    CONSTRAINT CK_DifferentCities CHECK (SourceCity <> DestinationCity)
);
GO

-- ============================================================
-- Sample Data
-- ============================================================
INSERT INTO Flights (FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats)
VALUES
    ('AI101', 'Delhi',     'Mumbai',    '2025-07-01 06:00', 4500.00, 120),
    ('AI202', 'Mumbai',    'Bangalore', '2025-07-01 09:30', 3200.00, 80),
    ('6E301', 'Chennai',   'Hyderabad', '2025-07-02 11:00', 2100.00, 60),
    ('SG401', 'Kolkata',   'Delhi',     '2025-07-02 14:30', 3800.00, 100),
    ('UK501', 'Hyderabad', 'Mumbai',    '2025-07-03 07:45', 5100.00, 90),
    ('AI601', 'Delhi',     'Chennai',   '2025-07-03 16:00', 5500.00, 110),
    ('6E701', 'Bangalore', 'Kolkata',   '2025-07-04 08:15', 4200.00, 70);
GO



-- ============================================================
-- SP 1: Get All Active Flights
-- ============================================================
CREATE OR ALTER PROCEDURE sp_GetAllFlights
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT FlightId, FlightNumber, SourceCity, DestinationCity,
               DepartureTime, Price, AvailableSeats, IsActive, CreatedAt, UpdatedAt
        FROM   Flights
        WHERE  IsActive = 1
        ORDER  BY DepartureTime ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO


-- ============================================================
-- SP 2: Get Flight By Id
-- ============================================================
CREATE OR ALTER PROCEDURE sp_GetFlightById
    @FlightId INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @FlightId <= 0
            THROW 50001, 'FlightId must be greater than 0.', 1;

        SELECT FlightId, FlightNumber, SourceCity, DestinationCity,
               DepartureTime, Price, AvailableSeats, IsActive, CreatedAt, UpdatedAt
        FROM   Flights
        WHERE  FlightId = @FlightId AND IsActive = 1;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP 3: Insert New Flight
-- ============================================================
CREATE OR ALTER PROCEDURE sp_InsertFlight
    @FlightNumber     VARCHAR(20),
    @SourceCity       VARCHAR(100),
    @DestinationCity  VARCHAR(100),
    @DepartureTime    DATETIME,
    @Price            DECIMAL(10,2),
    @AvailableSeats   INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validations
        IF LTRIM(RTRIM(@FlightNumber)) = ''
            THROW 50002, 'FlightNumber cannot be empty.', 1;

        IF LTRIM(RTRIM(@SourceCity)) = ''
            THROW 50003, 'SourceCity cannot be empty.', 1;

        IF LTRIM(RTRIM(@DestinationCity)) = ''
            THROW 50004, 'DestinationCity cannot be empty.', 1;

        IF @SourceCity = @DestinationCity
            THROW 50005, 'Source and Destination cities cannot be the same.', 1;

        IF @DepartureTime <= GETDATE()
            THROW 50006, 'DepartureTime must be a future date.', 1;

        IF @Price <= 0
            THROW 50007, 'Price must be greater than 0.', 1;

        IF @AvailableSeats < 0
            THROW 50008, 'AvailableSeats cannot be negative.', 1;

        IF EXISTS (SELECT 1 FROM Flights WHERE FlightNumber = @FlightNumber AND IsActive = 1)
            THROW 50009, 'A flight with this FlightNumber already exists.', 1;

        INSERT INTO Flights (FlightNumber, SourceCity, DestinationCity, DepartureTime, Price, AvailableSeats)
        VALUES (@FlightNumber, @SourceCity, @DestinationCity, @DepartureTime, @Price, @AvailableSeats);

        SELECT SCOPE_IDENTITY() AS NewFlightId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP 4: Update Flight
-- ============================================================
CREATE OR ALTER PROCEDURE sp_UpdateFlight
    @FlightId         INT,
    @FlightNumber     VARCHAR(20),
    @SourceCity       VARCHAR(100),
    @DestinationCity  VARCHAR(100),
    @DepartureTime    DATETIME,
    @Price            DECIMAL(10,2),
    @AvailableSeats   INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Flights WHERE FlightId = @FlightId AND IsActive = 1)
            THROW 50010, 'Flight not found or already deleted.', 1;

        IF @SourceCity = @DestinationCity
            THROW 50005, 'Source and Destination cities cannot be the same.', 1;

        IF @Price <= 0
            THROW 50007, 'Price must be greater than 0.', 1;

        IF @AvailableSeats < 0
            THROW 50008, 'AvailableSeats cannot be negative.', 1;

        -- Check duplicate FlightNumber (excluding current flight)
        IF EXISTS (SELECT 1 FROM Flights
                   WHERE FlightNumber = @FlightNumber
                   AND FlightId <> @FlightId AND IsActive = 1)
            THROW 50009, 'Another flight with this FlightNumber already exists.', 1;

        UPDATE Flights
        SET FlightNumber    = @FlightNumber,
            SourceCity      = @SourceCity,
            DestinationCity = @DestinationCity,
            DepartureTime   = @DepartureTime,
            Price           = @Price,
            AvailableSeats  = @AvailableSeats,
            UpdatedAt       = GETDATE()
        WHERE FlightId = @FlightId;

        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP 5: Soft Delete Flight
-- ============================================================
CREATE OR ALTER PROCEDURE sp_DeleteFlight
    @FlightId INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @FlightId <= 0
            THROW 50001, 'FlightId must be greater than 0.', 1;

        IF NOT EXISTS (SELECT 1 FROM Flights WHERE FlightId = @FlightId AND IsActive = 1)
            THROW 50010, 'Flight not found or already deleted.', 1;

        -- Soft delete (preserve data for audit)
        UPDATE Flights
        SET IsActive  = 0,
            UpdatedAt = GETDATE()
        WHERE FlightId = @FlightId;

        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ============================================================
-- SP 6: Search Flights
-- ============================================================
CREATE OR ALTER PROCEDURE sp_SearchFlights
    @SourceCity      VARCHAR(100) = NULL,
    @DestinationCity VARCHAR(100) = NULL,
    @TravelDate      DATE         = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT FlightId, FlightNumber, SourceCity, DestinationCity,
           DepartureTime, Price, AvailableSeats
    FROM   Flights
    WHERE  IsActive = 1
    AND    (@SourceCity      IS NULL OR SourceCity      = @SourceCity)
    AND    (@DestinationCity IS NULL OR DestinationCity = @DestinationCity)
    AND    (@TravelDate      IS NULL OR CAST(DepartureTime AS DATE) = @TravelDate)
    ORDER  BY DepartureTime ASC;
END
GO
