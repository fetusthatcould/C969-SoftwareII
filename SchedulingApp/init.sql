CREATE DATABASE IF NOT EXISTS client_schedule;
USE client_schedule;

-- 1. Country
CREATE TABLE country (
    countryId INT(10) NOT NULL AUTO_INCREMENT,
    country VARCHAR(50) NOT NULL,
    createDate DATETIME NOT NULL,
    createdBy VARCHAR(40) NOT NULL,
    lastUpdate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    lastUpdateBy VARCHAR(40) NOT NULL,
    PRIMARY KEY (countryId)
);

-- 2. City
CREATE TABLE city (
    cityId INT(10) NOT NULL AUTO_INCREMENT,
    city VARCHAR(50) NOT NULL,
    countryId INT(10) NOT NULL,
    createDate DATETIME NOT NULL,
    createdBy VARCHAR(40) NOT NULL,
    lastUpdate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    lastUpdateBy VARCHAR(40) NOT NULL,
    PRIMARY KEY (cityId),
    CONSTRAINT fk_city_country FOREIGN KEY (countryId) REFERENCES country(countryId)
);

-- 3. Address
CREATE TABLE address (
    addressId INT(10) NOT NULL AUTO_INCREMENT,
    address VARCHAR(50) NOT NULL,
    address2 VARCHAR(50) NOT NULL,
    cityId INT(10) NOT NULL,
    postalCode VARCHAR(10) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    createDate DATETIME NOT NULL,
    createdBy VARCHAR(40) NOT NULL,
    lastUpdate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    lastUpdateBy VARCHAR(40) NOT NULL,
    PRIMARY KEY (addressId),
    CONSTRAINT fk_address_city FOREIGN KEY (cityId) REFERENCES city(cityId)
);

-- 4. Customer
CREATE TABLE customer (
    customerId INT(10) NOT NULL AUTO_INCREMENT,
    customerName VARCHAR(45) NOT NULL,
    addressId INT(10) NOT NULL,
    active TINYINT(1) NOT NULL,
    createDate DATETIME NOT NULL,
    createdBy VARCHAR(40) NOT NULL,
    lastUpdate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    lastUpdateBy VARCHAR(40) NOT NULL,
    PRIMARY KEY (customerId),
    CONSTRAINT fk_customer_address FOREIGN KEY (addressId) REFERENCES address(addressId)
);

-- 5. User
CREATE TABLE user (
    userId INT NOT NULL AUTO_INCREMENT,
    userName VARCHAR(50) NOT NULL,
    password VARCHAR(50) NOT NULL,
    active TINYINT NOT NULL,
    createDate DATETIME NOT NULL,
    createdBy VARCHAR(40) NOT NULL,
    lastUpdate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    lastUpdateBy VARCHAR(40) NOT NULL,
    PRIMARY KEY (userId)
);

-- 6. Appointment
CREATE TABLE appointment (
    appointmentId INT(10) NOT NULL AUTO_INCREMENT,
    customerId INT(10) NOT NULL,
    userId INT NOT NULL,
    title VARCHAR(255) NOT NULL,
    description TEXT NOT NULL,
    location TEXT NOT NULL,
    contact TEXT NOT NULL,
    type TEXT NOT NULL,
    url VARCHAR(255) NOT NULL,
    start DATETIME NOT NULL,
    end DATETIME NOT NULL,
    createDate DATETIME NOT NULL,
    createdBy VARCHAR(40) NOT NULL,
    lastUpdate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    lastUpdateBy VARCHAR(40) NOT NULL,
    PRIMARY KEY (appointmentId),
    CONSTRAINT fk_appointment_customer FOREIGN KEY (customerId) REFERENCES customer(customerId),
    CONSTRAINT fk_appointment_user FOREIGN KEY (userId) REFERENCES user(userId)
);

-- ==========================================
-- SEED DATA
-- ==========================================

-- Users (rubric requires 'test' / 'test')
INSERT INTO user (userName, password, active, createDate, createdBy, lastUpdateBy) VALUES
('test', 'test', 1, UTC_TIMESTAMP(), 'admin', 'admin'),
('jdoe', 'pass123', 1, UTC_TIMESTAMP(), 'admin', 'admin');

-- Countries
INSERT INTO country (country, createDate, createdBy, lastUpdateBy) VALUES
('United States', UTC_TIMESTAMP(), 'admin', 'admin'),
('England', UTC_TIMESTAMP(), 'admin', 'admin');

-- Cities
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

-- Appointments (stored in UTC; all fall within Mon-Fri 9:00 AM - 5:00 PM EST)
INSERT INTO appointment (customerId, userId, title, description, location, contact, type, url, start, end, createDate, createdBy, lastUpdateBy) VALUES
(1, 1, 'Q4 Strategy Kickoff', 'Initial planning session', 'Phoenix', 'test', 'Presentation', 'https://example.com', '2026-12-14 15:00:00', '2026-12-14 16:00:00', UTC_TIMESTAMP(), 'test', 'test'),
(2, 1, 'Architecture Review', 'Review cloud migration plan', 'New York', 'test', 'Scrum', 'https://example.com', '2026-12-15 18:00:00', '2026-12-15 19:00:00', UTC_TIMESTAMP(), 'test', 'test'),
(3, 2, 'Annual Audit Sync', 'Compliance check-in', 'London', 'jdoe', 'Consultation', 'https://example.com', '2026-12-16 14:30:00', '2026-12-16 15:30:00', UTC_TIMESTAMP(), 'jdoe', 'jdoe');