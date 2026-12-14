USE CinemaX;
GO

-- 1) Movies
SET IDENTITY_INSERT Movies ON;
INSERT INTO Movies (MoviesID, Title, Overview, Runtime, ReleaseDate, Rating, PosterPath) VALUES
(1, N'Minions', NULL, 91, '2015-06-17', 6.4, NULL),
(2, N'Interstellar', NULL, 169, '2014-11-05', 8.1, NULL),
(3, N'Deadpool', NULL, 108, '2016-02-09', 7.4, NULL),
(4, N'Guardians of the Galaxy', NULL, 121, '2014-07-30', 7.9, NULL),
(5, N'Mad Max: Fury Road', NULL, 120, '2015-05-13', 7.2, NULL),
(6, N'Jurassic World', NULL, 124, '2015-06-09', 6.5, NULL),
(7, N'Pirates of the Caribbean: The Curse of the Black Pearl', NULL, 143, '2003-07-09', 7.5, NULL),
(8, N'Dawn of the Planet of the Apes', NULL, 130, '2014-06-26', 7.3, NULL),
(9, N'The Hunger Games: Mockingjay - Part 1', NULL, 123, '2014-11-18', 6.6, NULL),
(10, N'Big Hero 6', NULL, 102, '2014-10-24', 7.8, NULL),
(11, N'Terminator Genisys', NULL, 126, '2015-06-23', 5.8, NULL),
(12, N'Captain America: Civil War', NULL, 147, '2016-04-27', 7.1, NULL),
(13, N'Whiplash', NULL, 105, '2014-10-10', 8.3, NULL),
(14, N'The Dark Knight', NULL, 152, '2008-07-16', 8.2, NULL),
(15, N'The Martian', NULL, 141, '2015-09-30', 7.6, NULL),
(16, N'Inception', NULL, 148, '2010-07-14', 8.1, NULL),
(17, N'Frozen', NULL, 102, '2013-11-27', 7.3, NULL),
(18, N'Batman v Superman: Dawn of Justice', NULL, 151, '2016-03-23', 5.7, NULL),
(19, N'Avatar', NULL, 162, '2009-12-10', 7.2, NULL),
(20, N'Fight Club', NULL, 139, '1999-10-15', 8.3, NULL),
(21, N'Pirates of the Caribbean: Dead Man''s Chest', NULL, 151, '2006-06-20', 7.0, NULL),
(22, N'The Imitation Game', NULL, 113, '2014-11-14', 8.0, NULL),
(23, N'The Avengers', NULL, 143, '2012-04-25', 7.4, NULL),
(24, N'The Godfather', NULL, 175, '1972-03-14', 8.4, NULL),
(25, N'Teenage Mutant Ninja Turtles', NULL, 101, '2014-08-07', 5.8, NULL),
(26, N'Gone Girl', NULL, 145, '2014-10-01', 7.9, NULL),
(27, N'Pixels', NULL, 105, '2015-07-16', 5.6, NULL),
(28, N'Fury', NULL, 135, '2014-10-15', 7.4, NULL),
(29, N'X-Men: Apocalypse', NULL, 144, '2016-05-18', 6.4, NULL),
(30, N'Pirates of the Caribbean: At World''s End', NULL, 169, '2007-05-19', 6.9, NULL);
INSERT INTO Movies (MoviesID, Title, Overview, Runtime, ReleaseDate, Rating, PosterPath) VALUES
(31, N'Rise of the Planet of the Apes', NULL, 105, '2011-08-03', 7.0, NULL),
(32, N'Forrest Gump', NULL, 142, '1994-07-06', 8.2, NULL),
(33, N'The Lord of the Rings: The Fellowship of the Ring', NULL, 178, '2001-12-18', 8.0, NULL),
(34, N'Despicable Me 2', NULL, 98, '2013-06-25', 7.0, NULL),
(35, N'The Shawshank Redemption', NULL, 142, '1994-09-23', 8.5, NULL),
(36, N'Pirates of the Caribbean: On Stranger Tides', NULL, 136, '2011-05-14', 6.4, NULL),
(37, N'Avengers: Age of Ultron', NULL, 141, '2015-04-22', 7.3, NULL),
(38, N'Harry Potter and the Chamber of Secrets', NULL, 161, '2002-11-13', 7.4, NULL),
(39, N'The Maze Runner', NULL, 113, '2014-09-10', 7.0, NULL),
(40, N'Tomorrowland', NULL, 130, '2015-05-19', 6.2, NULL),
(41, N'Inside Out', NULL, 94, '2015-06-09', 8.0, NULL),
(42, N'One Flew Over the Cuckoo''s Nest', NULL, 133, '1975-11-18', 8.2, NULL),
(43, N'The Hunger Games: Mockingjay - Part 2', NULL, 137, '2015-11-18', 6.6, NULL),
(44, N'Twilight', NULL, 122, '2008-11-20', 5.8, NULL),
(45, N'Star Wars', NULL, 121, '1977-05-25', 8.1, NULL),
(46, N'Brave', NULL, 93, '2012-06-21', 6.7, NULL),
(47, N'The Lord of the Rings: The Return of the King', NULL, 201, '2003-12-01', 8.1, NULL),
(48, N'Pulp Fiction', NULL, 154, '1994-10-08', 8.3, NULL),
(49, N'The Hobbit: The Battle of the Five Armies', NULL, 144, '2014-12-10', 7.1, NULL),
(50, N'Iron Man', NULL, 126, '2008-04-30', 7.4, NULL),
(51, N'Ant-Man', NULL, 117, '2015-07-14', 7.0, NULL),
(52, N'Spirited Away', NULL, 125, '2001-07-20', 8.3, NULL),
(53, N'X-Men: Days of Future Past', NULL, 131, '2014-05-15', 7.5, NULL),
(54, N'Transformers: Age of Extinction', NULL, 165, '2014-06-25', 5.8, NULL),
(55, N'Chappie', NULL, 120, '2015-03-04', 6.6, NULL),
(56, N'Spider-Man 3', NULL, 139, '2007-05-01', 5.9, NULL),
(57, N'Night at the Museum: Secret of the Tomb', NULL, 97, '2014-12-17', 6.1, NULL),
(58, N'Lucy', NULL, 89, '2014-07-14', 6.3, NULL),
(59, N'Batman Begins', NULL, 140, '2005-06-10', 7.5, NULL),
(60, N'Mission: Impossible - Rogue Nation', NULL, 131, '2015-07-23', 7.1, NULL);
SET IDENTITY_INSERT Movies OFF;

-- 2) Genres
SET IDENTITY_INSERT Genres ON;
INSERT INTO Genres (GenreID, Name) VALUES
(1, N'Adventure'),
(2, N'Action'),
(3, N'Science Fiction'),
(4, N'Drama'),
(5, N'Fantasy'),
(6, N'Thriller'),
(7, N'Family'),
(8, N'Comedy'),
(9, N'Animation'),
(10, N'Crime'),
(11, N'Mystery'),
(12, N'War');
SET IDENTITY_INSERT Genres OFF;

-- 3) Movies_Genres
INSERT INTO Movies_Genres (MoviesID, GenreID) VALUES
(1, 7),
(1, 9),
(1, 1),
(1, 8),
(2, 1),
(2, 4),
(2, 3),
(3, 2),
(3, 1),
(3, 8),
(4, 2),
(4, 3),
(4, 1),
(5, 2),
(5, 1),
(5, 3),
(5, 6)

-- 4) People
SET IDENTITY_INSERT People ON;
INSERT INTO People (PersonID, FullName) VALUES
(1, N'Christopher Nolan'),
(2, N'Johnny Depp'),
(3, N'Robert Downey Jr.'),
(4, N'Orlando Bloom'),
(5, N'Gore Verbinski'),
(6, N'Jennifer Lawrence'),
(7, N'Keira Knightley'),
(8, N'Ian McKellen'),
(9, N'Peter Jackson'),
(10, N'Jessica Chastain'),
(11, N'Chris Pratt'),
(12, N'Zoe Saldana'),
(13, N'Jason Clarke'),
(14, N'Josh Hutcherson'),
(15, N'Liam Hemsworth'),
(16, N'Francis Lawrence'),
(17, N'Chris Evans'),
(18, N'Scarlett Johansson'),
(19, N'Christian Bale'),
(20, N'Kristen Wiig');
SET IDENTITY_INSERT People OFF;

-- 5) Movie_Cast
INSERT INTO Movie_Cast (MoviesID, PersonID, Role, CharacterName) VALUES
(2, 10, N'Actor', N'Murph Cooper'),
(2, 1, N'Director', NULL),
(4, 11, N'Actor', N'Peter Quill / Star-Lord'),
(4, 12, N'Actor', N'Gamora'),
(6, 11, N'Actor', N'Owen Grady'),
(7, 2, N'Actor', N'Captain Jack Sparrow'),
(7, 4, N'Actor', N'Will Turner'),
(7, 5, N'Director', NULL),
(8, 13, N'Actor', N'Malcolm'),
(9, 6, N'Actor', N'Katniss Everdeen'),
(9, 14, N'Actor', N'Peeta Mellark'),
(9, 15, N'Actor', N'Gale Hawthorne'),
(9, 16, N'Director', NULL),
(11, 13, N'Actor', N'John Connor'),
(12, 17, N'Actor', N'Steve Rogers / Captain America'),
(12, 3, N'Actor', N'Tony Stark / Iron Man'),
(12, 18, N'Actor', N'Natasha Romanoff / Black Widow'),
(14, 19, N'Actor', N'Bruce Wayne'),
(14, 1, N'Director', NULL),
(15, 10, N'Actor', N'Melissa Lewis'),
(15, 20, N'Actor', N'Annie Montrose'),
(16, 1, N'Director', NULL),
(19, 12, N'Actor', N'Neytiri'),
(21, 2, N'Actor', N'Captain Jack Sparrow'),
(21, 4, N'Actor', N'Will Turner'),
(21, 7, N'Actor', N'Elizabeth Swann')

-- 6) Cinemas
SET IDENTITY_INSERT Cinemas ON;
INSERT INTO Cinemas (CinemaID, Name, City, Adress) VALUES
(1, N'CinemaX Downtown', N'Cairo', N'Downtown'),
(2, N'CinemaX Maadi', N'Cairo', N'Maadi'),
(3, N'CinemaX Zagazig', N'Zagazig', N'University Road');
SET IDENTITY_INSERT Cinemas OFF;

-- 7) Halls
SET IDENTITY_INSERT Halls ON;
INSERT INTO Halls (HallID, CinemaID, HallName, HallType) VALUES
(1, 1, N'Hall 1', N'2D'),
(2, 1, N'Hall 2', N'3D'),
(3, 2, N'Hall 3', N'IMAX'),
(4, 2, N'Hall 4', N'2D'),
(5, 3, N'Hall 5', N'3D'),
(6, 3, N'Hall 6', N'2D');
SET IDENTITY_INSERT Halls OFF;

-- 8) Seats
SET IDENTITY_INSERT Seats ON;
INSERT INTO Seats (SeatID, HallID, RowLabel, SeatType, SeatNumber) VALUES
(1, 1, N'A', N'Regular', 1),
(2, 1, N'A', N'Regular', 2),
(3, 1, N'A', N'Regular', 3),
(4, 1, N'A', N'Regular', 4),
(5, 1, N'A', N'Regular', 5),
(6, 1, N'A', N'Regular', 6),
(7, 1, N'A', N'Regular', 7),
(8, 1, N'A', N'Regular', 8),
(9, 1, N'A', N'Vip', 9),
(10, 1, N'A', N'Vip', 10),
(11, 2, N'A', N'Regular', 1),
(12, 2, N'A', N'Regular', 2),
(13, 2, N'A', N'Regular', 3),
(14, 2, N'A', N'Regular', 4),
(15, 2, N'A', N'Regular', 5),
(16, 2, N'A', N'Regular', 6),
(17, 2, N'A', N'Regular', 7),
(18, 2, N'A', N'Regular', 8),
(19, 2, N'A', N'Vip', 9),
(20, 2, N'A', N'Vip', 10),
(21, 3, N'A', N'Regular', 1),
(22, 3, N'A', N'Regular', 2),
(23, 3, N'A', N'Regular', 3),
(24, 3, N'A', N'Regular', 4),
(25, 3, N'A', N'Regular', 5),
(26, 3, N'A', N'Regular', 6),
(27, 3, N'A', N'Regular', 7),
(28, 3, N'A', N'Regular', 8),
(29, 3, N'A', N'Vip', 9),
(30, 3, N'A', N'Vip', 10)
SET IDENTITY_INSERT Seats OFF;

-- 9) Showtimes
SET IDENTITY_INSERT Showtimes ON;
INSERT INTO Showtimes (ShowtimeID, MoviesID, HallID, StartTime, Price) VALUES
(1, 1, 1, '2026-12-05 12:00:00', 125),
(2, 2, 2, '2026-12-05 14:00:00', 150),
(3, 3, 3, '2026-12-05 16:00:00', 100),
(4, 4, 4, '2026-12-05 18:00:00', 125),
(5, 5, 5, '2026-12-05 20:00:00', 150),
(6, 6, 6, '2026-12-05 22:00:00', 100),
(7, 7, 1, '2026-12-06 12:00:00', 125),
(8, 8, 2, '2026-12-06 14:00:00', 150),
(9, 9, 3, '2026-12-06 16:00:00', 100),
(10, 10, 4, '2026-12-06 18:00:00', 125),
(11, 11, 5, '2026-12-06 20:00:00', 150),
(12, 12, 6, '2026-12-06 22:00:00', 100);
SET IDENTITY_INSERT Showtimes OFF;

-- 10) Customers
SET IDENTITY_INSERT Customers ON;
INSERT INTO Customers (CustomerID, FullName, Email, Phone, PasswordHash, Role, JoinDate) VALUES
(1, N'Ahmed Ali', N'customer1@cinemax.test', N'01000000001', N'DemoHashOnly', N'Customer', '2026-11-02'),
(2, N'Mona Hassan', N'customer2@cinemax.test', N'01000000002', N'DemoHashOnly', N'Customer', '2026-11-03'),
(3, N'Omar Samir', N'customer3@cinemax.test', N'01000000003', N'DemoHashOnly', N'Customer', '2026-11-04'),
(4, N'Sara Adel', N'customer4@cinemax.test', N'01000000004', N'DemoHashOnly', N'Customer', '2026-11-05'),
(5, N'Youssef Mahmoud', N'customer5@cinemax.test', N'01000000005', N'DemoHashOnly', N'Customer', '2026-11-06'),
(6, N'Nour Khaled', N'customer6@cinemax.test', N'01000000006', N'DemoHashOnly', N'Customer', '2026-11-07'),
(7, N'Mariam Tarek', N'customer7@cinemax.test', N'01000000007', N'DemoHashOnly', N'Customer', '2026-11-08'),
(8, N'Karim Hany', N'customer8@cinemax.test', N'01000000008', N'DemoHashOnly', N'Customer', '2026-11-09'),
(9, N'Salma Ashraf', N'customer9@cinemax.test', N'01000000009', N'DemoHashOnly', N'Customer', '2026-11-10'),
(10, N'Amr Mostafa', N'customer10@cinemax.test', N'01000000010', N'DemoHashOnly', N'Customer', '2026-11-11'),
(11, N'Laila Nabil', N'customer11@cinemax.test', N'01000000011', N'DemoHashOnly', N'Customer', '2026-11-12'),
(12, N'Hassan Fathy', N'customer12@cinemax.test', N'01000000012', N'DemoHashOnly', N'Customer', '2026-11-13'),
(13, N'Farah Sameh', N'customer13@cinemax.test', N'01000000013', N'DemoHashOnly', N'Customer', '2026-11-14'),
(14, N'Ziad Emad', N'customer14@cinemax.test', N'01000000014', N'DemoHashOnly', N'Customer', '2026-11-15'),
(15, N'Nada Wael', N'customer15@cinemax.test', N'01000000015', N'DemoHashOnly', N'Customer', '2026-11-16');
SET IDENTITY_INSERT Customers OFF;

-- 11) Bookings
SET IDENTITY_INSERT Bookings ON;
INSERT INTO Bookings (BookingID, CustomerID, ShowtimeID, BookingDate, Status) VALUES
(1, 1, 1, '2026-12-05 10:00:00', N'Confirmed'),
(2, 2, 2, '2026-12-05 10:00:00', N'Confirmed'),
(3, 3, 3, '2026-12-05 10:00:00', N'Confirmed'),
(4, 4, 4, '2026-12-05 10:00:00', N'Confirmed'),
(5, 5, 5, '2026-12-05 10:00:00', N'Confirmed'),
(6, 6, 6, '2026-12-06 10:00:00', N'Confirmed'),
(7, 7, 7, '2026-12-06 10:00:00', N'Confirmed'),
(8, 8, 8, '2026-12-06 10:00:00', N'Confirmed'),
(9, 9, 9, '2026-12-06 10:00:00', N'Confirmed'),
(10, 10, 10, '2026-12-06 10:00:00', N'Confirmed');
SET IDENTITY_INSERT Bookings OFF;

-- 12) Tickets
SET IDENTITY_INSERT Tickets ON;
INSERT INTO Tickets (TicketID, BookingID, SeatID, ShowtimeID, Price) VALUES
(1, 1, 1, 1, 125),
(2, 2, 12, 2, 150),
(3, 3, 23, 3, 100),
(4, 4, 34, 4, 125),
(5, 5, 45, 5, 150),
(6, 6, 56, 6, 100),
(7, 7, 7, 7, 125),
(8, 8, 18, 8, 150),
(9, 9, 29, 9, 100),
(10, 10, 40, 10, 125);
SET IDENTITY_INSERT Tickets OFF;

-- 13) Payments
SET IDENTITY_INSERT Payments ON;
INSERT INTO Payments (PaymentID, BookingID, Amount, Method, PaidAt) VALUES
(1, 1, 125, N'Card', '2026-12-05 10:15:00'),
(2, 2, 150, N'Cash', '2026-12-05 10:15:00'),
(3, 3, 100, N'Card', '2026-12-05 10:15:00'),
(4, 4, 125, N'Cash', '2026-12-05 10:15:00'),
(5, 5, 150, N'Card', '2026-12-05 10:15:00'),
(6, 6, 100, N'Cash', '2026-12-06 10:15:00'),
(7, 7, 125, N'Card', '2026-12-06 10:15:00'),
(8, 8, 150, N'Cash', '2026-12-06 10:15:00'),
(9, 9, 100, N'Card', '2026-12-06 10:15:00'),
(10, 10, 125, N'Cash', '2026-12-06 10:15:00');
SET IDENTITY_INSERT Payments OFF;



-- Row counts
SELECT 'Movies' AS TableName, COUNT(*) AS TotalRows FROM Movies
UNION ALL SELECT 'Genres', COUNT(*) FROM Genres
UNION ALL SELECT 'Movies_Genres', COUNT(*) FROM Movies_Genres
UNION ALL SELECT 'People', COUNT(*) FROM People
UNION ALL SELECT 'Movie_Cast', COUNT(*) FROM Movie_Cast
UNION ALL SELECT 'Cinemas', COUNT(*) FROM Cinemas
UNION ALL SELECT 'Halls', COUNT(*) FROM Halls
UNION ALL SELECT 'Seats', COUNT(*) FROM Seats
UNION ALL SELECT 'Showtimes', COUNT(*) FROM Showtimes
UNION ALL SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL SELECT 'Bookings', COUNT(*) FROM Bookings
UNION ALL SELECT 'Tickets', COUNT(*) FROM Tickets
UNION ALL SELECT 'Payments', COUNT(*) FROM Payments;
