USE client_schedule;

-- Users (required: 'test' / 'test')
INSERT INTO user (userName, password, active, createDate, createdBy, lastUpdateBy) VALUES
('test', 'test', 1, UTC_TIMESTAMP(), 'admin', 'admin'),
('consultant2', 'pass123', 1, UTC_TIMESTAMP(), 'admin', 'admin');

-- Countries
INSERT INTO country (country, createDate, createdBy, lastUpdateBy) VALUES
('United States', UTC_TIMESTAMP(), 'admin', 'admin'),
('England', UTC_TIMESTAMP(), 'admin', 'admin');

-- Cities (Phoenix, New York, London)
INSERT INTO city (city, countryId, createDate, createdBy, lastUpdateBy) VALUES
('Phoenix', 1, UTC_TIMESTAMP(), 'admin', 'admin'),
('New York', 1, UTC_TIMESTAMP(), 'admin', 'admin'),
('London', 2, UTC_TIMESTAMP(), 'admin', 'admin');

-- Addresses
INSERT INTO address (address, address2, cityId, postalCode, phone, createDate, createdBy, lastUpdateBy) VALUES
('123 Desert View Rd', '', 1, '85001', '602-555-0101', UTC_TIMESTAMP(), 'admin', 'admin'),
('450 Lexington Ave', 'Suite 1200', 2, '10017', '212-555-0199', UTC_TIMESTAMP(), 'admin', 'admin'),
('10 Downing Wharf', '', 3, 'SW1A 2AA', '020-7946-0958', UTC_TIMESTAMP(), 'admin', 'admin');

-- Customers
INSERT INTO customer (customerName, addressId, active, createDate, createdBy, lastUpdateBy) VALUES
('Acme Consulting', 1, 1, UTC_TIMESTAMP(), 'admin', 'admin'),
('Hudson Tech Group', 2, 1, UTC_TIMESTAMP(), 'admin', 'admin'),
('Thames Financial', 3, 1, UTC_TIMESTAMP(), 'admin', 'admin');

-- Appointments (UTC; all within Mon–Fri 9:00 AM – 5:00 PM Eastern Time)
INSERT INTO appointment (customerId, userId, title, description, location, contact, type, url, start, end, createDate, createdBy, lastUpdateBy) VALUES
(1, 1, 'Q1 Strategy Kickoff', 'Initial planning session', 'Phoenix', 'test', 'Presentation', 'https://example.com', '2027-01-12 15:00:00', '2027-01-12 16:00:00', UTC_TIMESTAMP(), 'test', 'test'),
(2, 1, 'Architecture Review', 'Cloud migration review', 'New York', 'test', 'Scrum', 'https://example.com', '2027-01-14 18:00:00', '2027-01-14 19:00:00', UTC_TIMESTAMP(), 'test', 'test'),
(1, 1, 'Sprint Planning', 'Backlog grooming', 'Phoenix', 'test', 'Scrum', 'https://example.com', '2027-01-15 16:00:00', '2027-01-15 17:00:00', UTC_TIMESTAMP(), 'test', 'test'),
(3, 2, 'Annual Audit Sync', 'Compliance check-in', 'London', 'consultant2', 'Consultation', 'https://example.com', '2027-02-09 14:30:00', '2027-02-09 15:30:00', UTC_TIMESTAMP(), 'consultant2', 'consultant2'),
(2, 2, 'Executive Briefing', 'Quarterly roadmap', 'New York', 'consultant2', 'Presentation', 'https://example.com', '2027-02-11 19:00:00', '2027-02-11 20:00:00', UTC_TIMESTAMP(), 'consultant2', 'consultant2');
