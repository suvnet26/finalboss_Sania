USE yh_sania_Hotellsystem;

-- SQL queries för hotellsystemet
-- Query Nr 1 visar alla rum med pris, typ av rum och ifall det är tillgängligt
SELECT Room.RoomNumber,
       RoomType.Name,
       Room.Price,
       Room.IsAvailable
FROM Room
JOIN RoomType ON Room.RoomTypeId = RoomType.Id
ORDER BY Room.RoomNumber ASC;

-- Query Nr 2 visar när man lägger till ett nytt rum
INSERT INTO Room (RoomNumber, Price, IsAvailable, RoomTypeId)
VALUES (103, 649.00, TRUE, 1);

-- Query nr 3 ändrar priset på ett befintligt rum
UPDATE Room
SET Price = 699.00
WHERE RoomNumber = 103;

SELECT * FROM Room
WHERE RoomNumber = 103;

-- Query nr 4 tar bort rum som saknar bokningshistorik
DELETE FROM Room
WHERE RoomNumber = 103
AND Id NOT IN (SELECT RoomId FROM BookingRoom);

-- Query 5 visar alla bokningar med kundens namn, rumsnummer, ankomst och avresedatum.
SELECT Booking.Id,
       Customer.Name,
       Room.RoomNumber,
       Booking.ArrivalDate,
       Booking.DepartureDate
FROM Booking
JOIN Customer ON Booking.CustomerId = Customer.Id
JOIN BookingRoom ON Booking.Id = BookingRoom.BookingId
JOIN Room ON BookingRoom.RoomId = Room.Id
ORDER BY Booking.ArrivalDate ASC;

-- Query nr 6 visar lediga rum under en vald period
SELECT RoomNumber, Price
FROM Room
WHERE IsAvailable = TRUE
AND Id NOT IN (
    SELECT BookingRoom.RoomId
    FROM BookingRoom
    JOIN Booking ON BookingRoom.BookingId = Booking.Id
    WHERE Booking.ArrivalDate < '2026-12-16'
    AND Booking.DepartureDate > '2026-12-14'
    );

-- Query nr 7 skapar en ny bokning åt en kund
INSERT INTO Booking (ArrivalDate, DepartureDate, CustomerId)
VALUES ('2026-12-14', '2026-12-16', 2);

SELECT * FROM Booking;

-- Query nr 7 del 2 kopplar ett rum till den nya bokningen
INSERT INTO BookingRoom (BookingId, RoomId, Price)
VALUES (4, 5, 1299.00);

-- Query 8 checkar in en gäst och sparar aktuell tid och datum
UPDATE BookingRoom
SET CheckinDate = NOW()
WHERE BookingId = 4
AND RoomId = 5
AND CheckinDate IS NULL
AND CheckoutDate IS NULL;

SELECT * FROM BookingRoom;

-- Query nr 9 checkar ut en gäst och sparar aktuell tid o datum
UPDATE BookingRoom
SET CheckoutDate = NOW()
WHERE BookingId = 4
AND RoomId = 5
AND CheckinDate IS NOT NULL
AND CheckoutDate IS NULL;

-- Query nr 10 lägger till recension från en kund
INSERT INTO Review (Comment, ReviewDate, CustomerId)
VALUES ('Charmigt hotell med bekväma sängar.', CURDATE(), 2);

SELECT * FROM Review;