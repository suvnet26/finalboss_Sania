-- Lägger till testdata för att testa funktionerna i hotellsystemet

USE yh_sania_Hotellsystem;

INSERT INTO  RoomType (Name)
VALUES
    ('Single Room'),
    ('Double Room'),
    ('Family Room');

SELECT * FROM RoomType;

INSERT INTO Customer (Name, Email, PhoneNumber)
VALUES
    ('Sania Dehghani Ekengren', 'Sania@outlook.com', '0798526478'),
    ('Samantha Mumba', 'Samantha@outlook.com', '0735642984'),
    ('Sven Olof', 'Sven@outlook.com', '0987426514');

SELECT * FROM Customer;

INSERT INTO Room (RoomNumber, Price, IsAvailable, RoomTypeId)
VALUES
    (101, 599.00, TRUE, 1),
    (102, 599.00, TRUE, 1),
    (201, 899.00, TRUE, 2),
    (202, 899.00, TRUE, 2),
    (301, 1299.00, TRUE, 3),
    (302, 1299.00, FALSE, 3); -- Rummet är inte tillgängligt för bokning

SELECT * FROM Room;

INSERT INTO Booking (ArrivalDate, DepartureDate, CustomerId)
VALUES
    ('2026-12-14', '2026-12-17', 1),
    ('2026-12-20', '2026-12-23', 2),
    ('2026-12-10', '2026-12-12', 3);

SELECT * FROM Booking;

INSERT INTO BookingRoom
(BookingId, RoomID, Price, CheckinDate, CheckoutDate)
VALUES
    (1, 1, 599.00, '2026-12-14 09:00:00', NULL),
    (1, 2, 599.00, '2026-12-14 09:00:00', NULL),
    (2, 3, 899.00, NULL, NULL),
    (3, 4, 899.00, '2026-12-10 15:00:00', '2026-12-12 11:00:00');

SELECT * FROM BookingRoom;

INSERT INTO Review (Comment, ReviewDate, CustomerId)
VALUES
    ('Underbart hotell och trevlig personal.', '2026-12-12', 3),
    ('Väldigt frächt och bra service.', '2026-12-13', 3);

SELECT * FROM Review;

