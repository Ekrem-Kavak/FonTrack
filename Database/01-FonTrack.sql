-- FonTrack | MySQL 8.4 | Yalnızca yeni kurulum için. Hata halinde durun.
CREATE DATABASE fontrack CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_as_ci;
USE fontrack;
SET NAMES utf8mb4;
SET SESSION default_storage_engine = InnoDB;

CREATE TABLE roles (
 role_id INT PRIMARY KEY AUTO_INCREMENT,
 role_name VARCHAR(32) NOT NULL UNIQUE
);
CREATE TABLE users (
 user_id INT PRIMARY KEY AUTO_INCREMENT,
 role_id INT NOT NULL DEFAULT 3,
 first_name VARCHAR(80) NOT NULL,
 last_name VARCHAR(80) NOT NULL,
 email VARCHAR(254) NOT NULL UNIQUE,
 password_hash VARCHAR(512) NOT NULL,
 is_active BOOLEAN NOT NULL DEFAULT TRUE,
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 FOREIGN KEY (role_id) REFERENCES roles(role_id) ON DELETE RESTRICT ON UPDATE CASCADE
);
CREATE TABLE fund_categories (
 category_id INT PRIMARY KEY AUTO_INCREMENT,
 category_name VARCHAR(100) NOT NULL UNIQUE,
 description TEXT
);
CREATE TABLE funds (
 fund_id INT PRIMARY KEY AUTO_INCREMENT,
 category_id INT NOT NULL,
 fund_code VARCHAR(12) NOT NULL UNIQUE,
 fund_name VARCHAR(200) NOT NULL,
 management_company VARCHAR(150) NOT NULL,
 risk_level TINYINT NULL DEFAULT NULL CHECK (risk_level BETWEEN 1 AND 7),
 description TEXT,
 is_active BOOLEAN NOT NULL DEFAULT TRUE,
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 FOREIGN KEY (category_id) REFERENCES fund_categories(category_id) ON DELETE RESTRICT ON UPDATE CASCADE
);
CREATE TABLE fund_managers (
 id INT PRIMARY KEY AUTO_INCREMENT,
 user_id INT NOT NULL,
 fund_id INT NOT NULL,
 assigned_by INT NOT NULL,
 assigned_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 is_active BOOLEAN NOT NULL DEFAULT TRUE,
 UNIQUE (user_id,fund_id),
 FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE RESTRICT ON UPDATE CASCADE,
 FOREIGN KEY (assigned_by) REFERENCES users(user_id) ON DELETE RESTRICT ON UPDATE CASCADE,
 FOREIGN KEY (fund_id) REFERENCES funds(fund_id) ON DELETE RESTRICT ON UPDATE CASCADE
);
CREATE TABLE fund_prices (
 price_id INT PRIMARY KEY AUTO_INCREMENT,
 fund_id INT NOT NULL,
 price_date DATE NOT NULL,
 unit_price DECIMAL(20,8) NOT NULL CHECK (unit_price>0),
 UNIQUE (fund_id,price_date),
 FOREIGN KEY (fund_id) REFERENCES funds(fund_id) ON DELETE RESTRICT ON UPDATE CASCADE
);
CREATE TABLE portfolios (
 portfolio_id INT PRIMARY KEY AUTO_INCREMENT,
 user_id INT NOT NULL,
 portfolio_name VARCHAR(120) NOT NULL,
 description TEXT,
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 UNIQUE (user_id,portfolio_name),
 FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE RESTRICT ON UPDATE CASCADE
);
CREATE TABLE transactions (
 transaction_id INT PRIMARY KEY AUTO_INCREMENT,
 portfolio_id INT NOT NULL,
 fund_id INT NOT NULL,
 transaction_type VARCHAR(4) NOT NULL CHECK (transaction_type IN ('BUY','SELL')),
 quantity DECIMAL(20,6) NOT NULL CHECK (quantity>0),
 unit_price DECIMAL(20,8) NOT NULL CHECK (unit_price>0),
 transaction_date DATETIME NOT NULL,
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 INDEX (portfolio_id,fund_id,transaction_date,transaction_id),
 FOREIGN KEY (portfolio_id) REFERENCES portfolios(portfolio_id) ON DELETE RESTRICT ON UPDATE CASCADE,
 FOREIGN KEY (fund_id) REFERENCES funds(fund_id) ON DELETE RESTRICT ON UPDATE CASCADE
);
CREATE TABLE favorites (
 favorite_id INT PRIMARY KEY AUTO_INCREMENT,
 user_id INT NOT NULL,
 fund_id INT NOT NULL,
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 UNIQUE (user_id,fund_id),
 FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE ON UPDATE CASCADE,
 FOREIGN KEY (fund_id) REFERENCES funds(fund_id) ON DELETE CASCADE ON UPDATE CASCADE
);
CREATE TABLE fund_analyses (
 analysis_id INT PRIMARY KEY AUTO_INCREMENT,
 fund_id INT NOT NULL,
 author_id INT NOT NULL,
 title VARCHAR(200) NOT NULL,
 content TEXT NOT NULL,
 status VARCHAR(16) NOT NULL DEFAULT 'Draft' CHECK (status IN ('Draft','Published','Archived')),
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
 published_at DATETIME,
 CHECK (status <> 'Published' OR published_at IS NOT NULL),
 FOREIGN KEY (fund_id) REFERENCES funds(fund_id) ON DELETE RESTRICT ON UPDATE CASCADE,
 FOREIGN KEY (author_id) REFERENCES users(user_id) ON DELETE RESTRICT ON UPDATE CASCADE
);
CREATE TABLE activity_logs (
 log_id BIGINT PRIMARY KEY AUTO_INCREMENT,
 user_id INT NOT NULL,
 action VARCHAR(100) NOT NULL,
 entity_name VARCHAR(100) NOT NULL,
 entity_id BIGINT,
 description TEXT,
 created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
 INDEX idx_log_user_date (user_id,created_at),
 FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE RESTRICT ON UPDATE CASCADE
);

START TRANSACTION;
INSERT INTO roles VALUES (1,'Admin'),(2,'FundManager'),(3,'User');
INSERT INTO fund_categories(category_name, description) VALUES
 ('Hisse Senedi','Ağırlıklı olarak hisse senetlerine yatırım yapan fonlar.'),
 ('Altın','Altın ve altına dayalı finansal araçlara yatırım yapan fonlar.'),
 ('Para Piyasası','Kısa vadeli ve likit finansal araçlara yatırım yapan fonlar.'),
 ('Borçlanma Araçları','Devlet ve özel sektör borçlanma araçlarına yatırım yapan fonlar.'),
 ('Değişken','Piyasa koşullarına göre farklı varlıklara yatırım yapan fonlar.'),
 ('Katılım','Katılım finans ilkelerine uygun yatırım yapan fonlar.'),
 ('Fon Sepeti','Diğer yatırım fonlarının katılma paylarına yatırım yapan fonlar.'),
 ('Kıymetli Madenler','Kıymetli madenlere ve bunlara dayalı araçlara yatırım yapan fonlar.');
COMMIT;

CREATE VIEW vw_fund_details AS
SELECT f.fund_id, f.fund_code, f.fund_name, c.category_name, f.management_company,
       f.risk_level, f.is_active, p.unit_price AS current_price, p.price_date AS last_price_date
FROM funds f JOIN fund_categories c ON c.category_id=f.category_id
LEFT JOIN fund_prices p ON p.fund_id=f.fund_id
 AND p.price_date=(SELECT MAX(fp.price_date) FROM fund_prices fp WHERE fp.fund_id=f.fund_id);

CREATE VIEW vw_portfolio_holdings AS
SELECT p.user_id, p.portfolio_id, p.portfolio_name, f.fund_id, f.fund_code, f.fund_name,
       SUM(CASE WHEN t.transaction_type='BUY' THEN t.quantity
                WHEN t.transaction_type='SELL' THEN -t.quantity ELSE 0 END) AS total_quantity
FROM portfolios p JOIN transactions t ON p.portfolio_id=t.portfolio_id
JOIN funds f ON f.fund_id=t.fund_id
GROUP BY p.user_id, p.portfolio_id, p.portfolio_name, f.fund_id, f.fund_code, f.fund_name;

CREATE VIEW vw_portfolio_values AS
SELECT h.user_id, h.portfolio_id, h.portfolio_name, COUNT(*) AS fund_count,
       CASE WHEN COUNT(d.current_price)=COUNT(*) THEN ROUND(SUM(h.total_quantity*d.current_price),2)
            ELSE NULL END AS total_portfolio_value
FROM vw_portfolio_holdings h JOIN vw_fund_details d ON d.fund_id=h.fund_id
WHERE h.total_quantity>0
GROUP BY h.user_id,h.portfolio_id,h.portfolio_name;
