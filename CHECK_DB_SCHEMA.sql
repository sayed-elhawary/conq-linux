-- Read-only schema check for the patched Conquer Online source.
-- Run this against the target database (for example: sayed).
-- It does not create, alter, delete, or update any data.

SELECT TABLE_NAME
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE()
  AND LOWER(TABLE_NAME) IN (
    'accounts', 'entities', 'configuration', 'auction', 'unions', 'vip',
    'way2heroes', 'warprizes', 'activeness', 'inner', 'jianghu', 'furniture',
    'clans', 'arena'
  )
ORDER BY LOWER(TABLE_NAME);

-- The current cq.sql schema defines vip.PlayerID and vip.PlayerName.
SELECT COLUMN_NAME
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND LOWER(TABLE_NAME) = 'vip'
  AND COLUMN_NAME IN ('PlayerID', 'PlayerName', 'SuscribtionDate', 'VIPLevel', 'Days')
ORDER BY ORDINAL_POSITION;

-- These names are queried by some optional/legacy source files but are absent
-- from the cq.sql dump supplied with this project. Check the live database
-- before enabling those features.
SELECT TABLE_NAME
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE()
  AND LOWER(TABLE_NAME) IN ('flags', 'banned')
ORDER BY LOWER(TABLE_NAME);
