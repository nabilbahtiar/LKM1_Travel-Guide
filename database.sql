DROP TABLE IF EXISTS reviews;
DROP TABLE IF EXISTS bookings;
DROP TABLE IF EXISTS guides;
DROP TABLE IF EXISTS destinations;
DROP TABLE IF EXISTS users;

-- USER
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_users_email ON users(email);

-- GUIDE
CREATE TABLE guides (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(id) ON DELETE CASCADE,
    experience_years INT,
    language VARCHAR(100),
    price_per_day DECIMAL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_guides_user_id ON guides(user_id);

-- DESTINATION
CREATE TABLE destinations (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100),
    location VARCHAR(100),
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- BOOKING
CREATE TABLE bookings (
    id SERIAL PRIMARY KEY,
    user_id INT REFERENCES users(id),
    guide_id INT REFERENCES guides(id),
    destination_id INT REFERENCES destinations(id),
    booking_date TIMESTAMP,
    total_price DECIMAL,
    status VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_bookings_user_id ON bookings(user_id);
CREATE INDEX idx_bookings_guide_id ON bookings(guide_id);
CREATE INDEX idx_bookings_destination_id ON bookings(destination_id);

-- REVIEW
CREATE TABLE reviews (
    id SERIAL PRIMARY KEY,
    booking_id INT REFERENCES bookings(id) ON DELETE CASCADE,
    rating INT CHECK (rating >= 1 AND rating <= 5),
    comment TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_reviews_booking_id ON reviews(booking_id);

--- DATA DUMMY ---

-- USER
INSERT INTO users (name, email, password, role) VALUES
('Admin User', 'admin@mail.com', '123', 'admin'),
('Nabil', 'nabil@mail.com', '123', 'customer'),
('Firsandi', 'firsandi@mail.com', '123', 'customer'),
('Dimas', 'dimas@mail.com', '123', 'guide'),
('Rina', 'rina@mail.com', '123', 'guide');

-- GUIDE
INSERT INTO guides (user_id, experience_years, language, price_per_day) VALUES
(4, 5, 'English', 500000),
(5, 3, 'English, Indonesian', 400000),
(4, 7, 'English', 700000),
(5, 2, 'Korean', 450000),
(4, 4, 'English', 600000);

-- DESTINATION
INSERT INTO destinations (name, location, description) VALUES
('Bromo', 'Malang', 'Gunung indah di Jawa Timur'),
('Pandawa Beach', 'Bali', 'Pantai terkenal di Bali'),
('Borobudur', 'Magelang', 'Candi Buddha terbesar'),
('Raja Ampat', 'Papua', 'Surga bawah laut'),
('Toba Lake', 'Sumatera', 'Danau vulkanik terbesar');

-- BOOKING
INSERT INTO bookings (user_id, guide_id, destination_id, booking_date, total_price, status) VALUES
(2, 1, 1, '2025-01-01 08:00:00', 500000, 'confirmed'),
(3, 2, 2, '2025-01-02 09:00:00', 400000, 'pending'),
(2, 3, 3, '2025-01-03 10:00:00', 700000, 'confirmed'),
(3, 4, 4, '2025-01-04 11:00:00', 450000, 'cancelled'),
(2, 5, 5, '2025-01-05 12:00:00', 600000, 'confirmed');

-- REVIEW
INSERT INTO reviews (booking_id, rating, comment) VALUES
(1, 5, 'Sangat bagus!'),
(2, 4, 'Lumayan puas'),
(3, 5, 'Guide sangat ramah'),
(4, 3, 'Cukup oke'),
(5, 5, 'Highly recommended!');

SELECT * FROM users
SELECT * FROM guides
SELECT * FROM destinations
SELECT * FROM bookings
SELECT * FROM reviews