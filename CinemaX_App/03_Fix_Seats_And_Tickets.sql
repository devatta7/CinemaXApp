-- Run this AFTER CinemaX_Schema.sql and CinemaX_Data.sql
-- Why: the original data script only inserts seats for halls 1-3 (SeatID 1-30),
-- but Tickets use SeatID 34, 45, 56, 40 (halls 4-6), so the Tickets INSERT fails
-- with a foreign-key error and the Tickets table stays empty.
-- Halls 4, 5, 6 also had no seats, so they could not be booked in the app.

USE CinemaX;
GO

-- 1) Missing seats for halls 4-6 (SeatID 31-60, row A, 10 seats each - same style as halls 1-3)
SET IDENTITY_INSERT Seats ON;
INSERT INTO Seats (SeatID, HallID, RowLabel, SeatType, SeatNumber)
SELECT 30 + (h.HallID - 4) * 10 + n.N, h.HallID, 'A',
       CASE WHEN n.N >= 9 THEN 'Vip' ELSE 'Regular' END, n.N
FROM (VALUES (4),(5),(6)) AS h(HallID)
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS n(N);
SET IDENTITY_INSERT Seats OFF;
GO

-- 2) Extra rows B-E in every hall so the seat map looks like your design
INSERT INTO Seats (HallID, RowLabel, SeatType, SeatNumber)
SELECT h.HallID, r.RowLabel, 'Regular', n.N
FROM Halls h
CROSS JOIN (VALUES ('B'),('C'),('D'),('E')) AS r(RowLabel)
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS n(N);
GO

-- 3) Insert the sample tickets again (only if the table is empty)
IF NOT EXISTS (SELECT 1 FROM Tickets)
BEGIN
    SET IDENTITY_INSERT Tickets ON;
    INSERT INTO Tickets (TicketID, BookingID, SeatID, ShowtimeID, Price) VALUES
    (1, 1, 1, 1, 125),  (2, 2, 12, 2, 150), (3, 3, 23, 3, 100), (4, 4, 34, 4, 125),
    (5, 5, 45, 5, 150), (6, 6, 56, 6, 100), (7, 7, 7, 7, 125),  (8, 8, 18, 8, 150),
    (9, 9, 29, 9, 100), (10, 10, 40, 10, 125);
    SET IDENTITY_INSERT Tickets OFF;
END
GO

SELECT 'Seats' AS TableName, COUNT(*) AS TotalRows FROM Seats
UNION ALL SELECT 'Tickets', COUNT(*) FROM Tickets;
