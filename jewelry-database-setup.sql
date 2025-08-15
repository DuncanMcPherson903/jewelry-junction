-- Drop tables if they exist
DROP TABLE IF EXISTS jewelry cascade;
DROP TABLE IF EXISTS metals;
DROP TABLE IF EXISTS gemstones;
DROP TABLE IF EXISTS styles;
DROP TABLE IF EXISTS orders cascade;
DROP TABLE IF EXISTS orderItems;

-- Create tables

CREATE TABLE metals (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    price_per_carat DECIMAL NOT NULL
);

CREATE TABLE gemstones (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    price_per_gem DECIMAL NOT NULL
);

CREATE TABLE styles (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

CREATE TABLE jewelry (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description VARCHAR(100) NOT NULL,
    price DECIMAL NOT NULL,
    metal_id INTEGER,
    style_id INTEGER,
    gemstone_id INTEGER,
    FOREIGN KEY (metal_id) REFERENCES metals(id) ON DELETE SET NULL,
    FOREIGN KEY (style_id) REFERENCES styles(id) ON DELETE SET NULL,
    FOREIGN KEY (gemstone_id) REFERENCES gemstones(id) ON DELETE SET NULL
);

CREATE TABLE orders (
    id SERIAL PRIMARY KEY,
    order_date DATE,
    customer_name VARCHAR(100) NOT NULL,
    status VARCHAR(100) NOT NULL
);

CREATE TABLE orderItems (
    id SERIAL PRIMARY KEY,
    order_id INTEGER,
    jewelry_id INTEGER,
    quantity INT NOT NULL,
    unit_price DECIMAL NOT NULL,
    FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE SET NULL,
    FOREIGN KEY (jewelry_id) REFERENCES jewelry(id) ON DELETE SET NULL
);
