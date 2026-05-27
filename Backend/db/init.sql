-- ============================================================
--  Daio Construct – PostgreSQL 16 schema
--  Runs automatically when the container starts for the first time
-- ============================================================

-- Extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pgcrypto";   -- for crypt() / gen_salt()

-- ──────────────────────────────────────────────────────────────
--  ENUMS
-- ──────────────────────────────────────────────────────────────

CREATE TYPE user_role    AS ENUM ('Guest', 'Customer', 'Staff', 'Admin');
CREATE TYPE quote_status AS ENUM ('Pending', 'InReview', 'Completed', 'Rejected');

-- ──────────────────────────────────────────────────────────────
--  TABLES
-- ──────────────────────────────────────────────────────────────

-- Users
CREATE TABLE users (
    id            UUID         PRIMARY KEY DEFAULT uuid_generate_v4(),
    name          VARCHAR(200) NOT NULL,
    email         VARCHAR(200) NOT NULL UNIQUE,
    phone         VARCHAR(20),
    password_hash VARCHAR(255) NOT NULL,
    role          user_role    NOT NULL DEFAULT 'Customer',
    is_banned     BOOLEAN      NOT NULL DEFAULT FALSE,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- Categories
CREATE TABLE categories (
    id          UUID         PRIMARY KEY DEFAULT uuid_generate_v4(),
    name        VARCHAR(200) NOT NULL,
    description TEXT,
    icon_name   VARCHAR(100),
    sort_order  INT          NOT NULL DEFAULT 0,
    is_active   BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- Products
CREATE TABLE products (
    id           UUID           PRIMARY KEY DEFAULT uuid_generate_v4(),
    category_id  UUID           NOT NULL REFERENCES categories(id) ON DELETE CASCADE,
    name         VARCHAR(300)   NOT NULL,
    description  TEXT,
    price        NUMERIC(10,2)  NOT NULL DEFAULT 0,
    unit         VARCHAR(50)    NOT NULL DEFAULT 'buc',
    image_url    VARCHAR(500),
    is_available BOOLEAN        NOT NULL DEFAULT TRUE,
    created_at   TIMESTAMPTZ    NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- Favorites  (user ↔ product, many-to-many)
CREATE TABLE favorites (
    user_id    UUID        NOT NULL REFERENCES users(id)    ON DELETE CASCADE,
    product_id UUID        NOT NULL REFERENCES products(id) ON DELETE CASCADE,
    added_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (user_id, product_id)
);

-- Quote requests
CREATE TABLE quote_requests (
    id            UUID           PRIMARY KEY DEFAULT uuid_generate_v4(),
    customer_id   UUID           REFERENCES users(id)    ON DELETE SET NULL,
    customer_name VARCHAR(200)   NOT NULL,
    product_id    UUID           REFERENCES products(id) ON DELETE SET NULL,
    product_name  VARCHAR(300)   NOT NULL,
    quantity      NUMERIC(10,3)  NOT NULL,
    unit          VARCHAR(50)    NOT NULL,
    notes         TEXT,
    status        quote_status   NOT NULL DEFAULT 'Pending',
    created_at    TIMESTAMPTZ    NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- Messages  (contact form + authenticated users)
CREATE TABLE messages (
    id           UUID         PRIMARY KEY DEFAULT uuid_generate_v4(),
    sender_id    UUID         REFERENCES users(id) ON DELETE SET NULL,
    sender_name  VARCHAR(200) NOT NULL,
    sender_email VARCHAR(200) NOT NULL,
    subject      VARCHAR(300) NOT NULL,
    body         TEXT         NOT NULL,
    is_read      BOOLEAN      NOT NULL DEFAULT FALSE,
    sent_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- Gallery photos
CREATE TABLE gallery_photos (
    id          UUID         PRIMARY KEY DEFAULT uuid_generate_v4(),
    title       VARCHAR(300) NOT NULL,
    image_url   VARCHAR(500),
    category    VARCHAR(100),
    uploaded_by UUID         REFERENCES users(id) ON DELETE SET NULL,
    uploaded_at TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- Promotions
CREATE TABLE promotions (
    id               UUID           PRIMARY KEY DEFAULT uuid_generate_v4(),
    title            VARCHAR(300)   NOT NULL,
    description      TEXT,
    image_url        VARCHAR(500),
    discount_percent NUMERIC(5,2)   NOT NULL DEFAULT 0,
    valid_from       TIMESTAMPTZ    NOT NULL,
    valid_to         TIMESTAMPTZ    NOT NULL,
    is_active        BOOLEAN        NOT NULL DEFAULT TRUE,
    created_at       TIMESTAMPTZ    NOT NULL DEFAULT NOW(),
    updated_at       TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- Push notification tokens  (for future FCM / APNs)
CREATE TABLE device_tokens (
    id         UUID         PRIMARY KEY DEFAULT uuid_generate_v4(),
    user_id    UUID         NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    token      VARCHAR(500) NOT NULL UNIQUE,
    platform   VARCHAR(20)  NOT NULL,   -- 'android' | 'ios'
    created_at TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- ──────────────────────────────────────────────────────────────
--  INDEXES
-- ──────────────────────────────────────────────────────────────

CREATE INDEX idx_products_category       ON products(category_id);
CREATE INDEX idx_products_available      ON products(is_available);
CREATE INDEX idx_quote_requests_customer ON quote_requests(customer_id);
CREATE INDEX idx_quote_requests_status   ON quote_requests(status);
CREATE INDEX idx_messages_sender         ON messages(sender_id);
CREATE INDEX idx_messages_is_read        ON messages(is_read);
CREATE INDEX idx_promotions_active       ON promotions(is_active, valid_from, valid_to);
CREATE INDEX idx_users_email             ON users(email);
CREATE INDEX idx_users_role              ON users(role);
CREATE INDEX idx_device_tokens_user      ON device_tokens(user_id);

-- ──────────────────────────────────────────────────────────────
--  AUTO updated_at TRIGGER
-- ──────────────────────────────────────────────────────────────

CREATE OR REPLACE FUNCTION fn_set_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_users_updated_at
    BEFORE UPDATE ON users
    FOR EACH ROW EXECUTE FUNCTION fn_set_updated_at();

CREATE TRIGGER trg_products_updated_at
    BEFORE UPDATE ON products
    FOR EACH ROW EXECUTE FUNCTION fn_set_updated_at();

CREATE TRIGGER trg_quote_requests_updated_at
    BEFORE UPDATE ON quote_requests
    FOR EACH ROW EXECUTE FUNCTION fn_set_updated_at();

CREATE TRIGGER trg_promotions_updated_at
    BEFORE UPDATE ON promotions
    FOR EACH ROW EXECUTE FUNCTION fn_set_updated_at();

-- ──────────────────────────────────────────────────────────────
--  SEED DATA
-- ──────────────────────────────────────────────────────────────

-- Admin & staff accounts
-- Passwords hashed with bcrypt (cost 12).
-- Plaintext: admin123 / staff123 / password
INSERT INTO users (id, name, email, phone, password_hash, role) VALUES
    ('00000000-0000-0000-0000-000000000001',
     'Administrator',
     'admin@daio.ro',
     '+40264123456',
     crypt('admin123', gen_salt('bf', 12)),
     'Admin'),

    ('00000000-0000-0000-0000-000000000002',
     'Personal Daio',
     'staff@daio.ro',
     '+40264123457',
     crypt('staff123', gen_salt('bf', 12)),
     'Staff'),

    ('00000000-0000-0000-0000-000000000003',
     'Client Test',
     'customer@test.com',
     '+40700000001',
     crypt('password', gen_salt('bf', 12)),
     'Customer');

-- Categories
INSERT INTO categories (id, name, description, icon_name, sort_order) VALUES
    ('10000000-0000-0000-0000-000000000001', 'Rulouri exterioare',  'Rulouri din aluminiu și PVC, manuale sau automatizate.',             'shutter',  1),
    ('10000000-0000-0000-0000-000000000002', 'Uși de garaj',        'Uși secționale și basculante cu acționare automată.',               'garage',   2),
    ('10000000-0000-0000-0000-000000000003', 'Coșuri de fum',       'Sisteme coș inox și ceramic pentru orice tip de centrală.',         'chimney',  3),
    ('10000000-0000-0000-0000-000000000004', 'Tâmplărie PVC',       'Ferestre și uși PVC cu geam tripan, izolare superioară.',           'window',   4),
    ('10000000-0000-0000-0000-000000000005', 'Sisteme de acoperiș', 'Țiglă metalică Bilka, folii anticondens, jgheaburi.',               'roof',     5),
    ('10000000-0000-0000-0000-000000000006', 'Accesorii mansardă',  'Ferestre mansardă Velux și Roto, kituri etanșare.',                 'skylight', 6),
    ('10000000-0000-0000-0000-000000000007', 'Panouri solare BRAMAC','Colectori solari termici și kituri complete de instalare.',        'solar',    7);

-- Products
INSERT INTO products (id, category_id, name, description, price, unit, is_available) VALUES
    -- Rulouri exterioare
    ('20000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000001',
     'Rulou exterior aluminiu 1000×1200mm',
     'Rulou din aluminiu extrudat, rezistent la UV, acționare manuală cu curea.',
     450.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000002', '10000000-0000-0000-0000-000000000001',
     'Rulou exterior PVC 1200×1500mm',
     'Rulou PVC dublu perete, umplut cu spumă poliuretanică, izolație termică sporită.',
     320.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000003', '10000000-0000-0000-0000-000000000001',
     'Motor automatizare rulou 45mm',
     'Motor tubular 10Nm, telecomandă 4 canale inclusă, compatibil cu home automation.',
     280.00, 'buc', TRUE),

    -- Uși de garaj
    ('20000000-0000-0000-0000-000000000004', '10000000-0000-0000-0000-000000000002',
     'Ușă garaj secțională 2500×2000mm',
     'Panou 40mm termoizolant, finisaj woodgrain, acționare automată inclusă.',
     3200.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000005', '10000000-0000-0000-0000-000000000002',
     'Ușă garaj basculantă 2400×2100mm',
     'Construcție robustă din tablă zincată, arc de echilibrare, maner exterior.',
     1850.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000006', '10000000-0000-0000-0000-000000000002',
     'Kit automatizare garaj NICE',
     'Unitate centrală + 2 telecomenzi + senzor oprire, instalare rapidă.',
     650.00, 'buc', TRUE),

    -- Coșuri de fum
    ('20000000-0000-0000-0000-000000000007', '10000000-0000-0000-0000-000000000003',
     'Coș fum inox dublu perete Ø150mm',
     'Sistem modular inox 304, izolat cu vată ceramică, rezistent 600°C.',
     185.00, 'ml', TRUE),
    ('20000000-0000-0000-0000-000000000008', '10000000-0000-0000-0000-000000000003',
     'Coș fum ceramic Schiedel Ø180mm',
     'Sistem ceramic cu manta beton, tiraj excelent, durată de viață 50+ ani.',
     420.00, 'ml', TRUE),
    ('20000000-0000-0000-0000-000000000009', '10000000-0000-0000-0000-000000000003',
     'Racord coș flexibil Ø130mm – 1m',
     'Inox ondulat flexibil, racord universal pentru centrale pe gaz/lemn.',
     65.00, 'buc', TRUE),

    -- Tâmplărie PVC
    ('20000000-0000-0000-0000-000000000010', '10000000-0000-0000-0000-000000000004',
     'Fereastră PVC 2 canate 120×120cm',
     'Profil 6 camere, geam tripan Ug=0.5, feronerie antiefracție.',
     980.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000011', '10000000-0000-0000-0000-000000000004',
     'Ușă PVC intrare 90×210cm',
     'Profil armat, geam securizat, broască multipoint, izolație fonică 42dB.',
     1450.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000012', '10000000-0000-0000-0000-000000000004',
     'Ușă glisantă PVC 180×210cm',
     'Sistem glisant dublu, geam tripan, mâner inclus, adâncime profil 70mm.',
     2100.00, 'buc', TRUE),

    -- Sisteme de acoperiș
    ('20000000-0000-0000-0000-000000000013', '10000000-0000-0000-0000-000000000005',
     'Țiglă metalică Bilka Sinus 0.5mm',
     'Oțel pre-vopsit PE mat, acoperire 2.5mp/foaie, garanție 30 ani anti-coroziune.',
     42.00, 'mp', TRUE),
    ('20000000-0000-0000-0000-000000000014', '10000000-0000-0000-0000-000000000005',
     'Folie anticondens Isover Vario',
     'Membrană inteligentă sd variabil, difuzie adaptivă, role 50mp.',
     280.00, 'rola', TRUE),
    ('20000000-0000-0000-0000-000000000015', '10000000-0000-0000-0000-000000000005',
     'Jgheab Bilka semicircular Ø125mm',
     'Oțel zincat vopsit, cofraj 2ml, sistem de prindere inclus.',
     38.00, 'ml', TRUE),

    -- Accesorii mansardă
    ('20000000-0000-0000-0000-000000000016', '10000000-0000-0000-0000-000000000006',
     'Fereastră mansardă Velux GGL 78×98cm',
     'Geam dublu Low-E, cadru lemn lacat, deschidere pivotantă 180°.',
     1250.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000017', '10000000-0000-0000-0000-000000000006',
     'Fereastră mansardă Roto Q4 55×78cm',
     'Geam tripan, cadru PVC alb, cuplaj solar opțional.',
     980.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000018', '10000000-0000-0000-0000-000000000006',
     'Kit etanșare EDW Velux 78×98cm',
     'Guler etanșare pentru orice tip de învelitoare, include șorț și bandă.',
     320.00, 'set', TRUE),

    -- Panouri solare BRAMAC
    ('20000000-0000-0000-0000-000000000019', '10000000-0000-0000-0000-000000000007',
     'Colector solar BRAMAC 2.35mp',
     'Absorbant selectiv titan, randament 82%, certificare Solar Keymark.',
     1800.00, 'buc', TRUE),
    ('20000000-0000-0000-0000-000000000020', '10000000-0000-0000-0000-000000000007',
     'Kit solar BRAMAC 2 colectori + boiler 200L',
     'Kit complet pentru 3-4 persoane, boiler inox, pompă circulație, vas expansiune.',
     6500.00, 'set', TRUE),
    ('20000000-0000-0000-0000-000000000021', '10000000-0000-0000-0000-000000000007',
     'Suport montaj acoperiș înclinat BRAMAC',
     'Kit prindere pentru pante 15-75°, oțel inox 304, include ancore și șuruburi.',
     380.00, 'set', TRUE);

-- Sample promotions
INSERT INTO promotions (title, description, discount_percent, valid_from, valid_to, is_active) VALUES
    ('Reducere Rulouri 15%',
     'Ofertă primăvară pentru toate rulourile exterioare din aluminiu.',
     15, NOW(), NOW() + INTERVAL '30 days', TRUE),

    ('Kit Solar BRAMAC – Instalare Gratuită',
     'La achiziția oricărui kit solar BRAMAC, instalarea este inclusă în preț.',
     0, NOW(), NOW() + INTERVAL '60 days', TRUE);
