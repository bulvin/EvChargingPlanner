-- Hosted demo data. Run after 001-schema.sql.

BEGIN;

INSERT INTO chargers (id, name, location)
VALUES
    ('71b2525c-e071-4773-bb75-000000000001', 'EV-01', 'Warsaw, Car Park A'),
    ('71b2525c-e071-4773-bb75-000000000002', 'EV-02', 'Krakow, Car Park B'),
    ('71b2525c-e071-4773-bb75-000000000003', 'EV-03', 'Gdansk, Car Park C')
ON CONFLICT (id) DO NOTHING;

COMMIT;
