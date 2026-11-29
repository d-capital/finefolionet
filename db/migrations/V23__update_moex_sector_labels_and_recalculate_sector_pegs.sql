CREATE TEMP TABLE moex_sector_mapping (
    ticker varchar(50) PRIMARY KEY,
    sector_ru varchar(255) NOT NULL,
    sector_en varchar(255) NOT NULL
);

INSERT INTO moex_sector_mapping (ticker, sector_ru, sector_en) VALUES
    ('AFKS', 'Финансы', 'Finance'),
    ('AFLT', 'Транспорт', 'Transport'),
    ('AKRN', 'Химия и нефтехимия', 'Chemistry and petrochemistry'),
    ('ALRS', 'Металлы и добыча', 'Metals and mining'),
    ('APTK', 'Потребительский сектор', 'Consumer goods'),
    ('AQUA', 'Потребительский сектор', 'Consumer goods'),
    ('ASTR', 'Информационные технологии', 'Information technology'),
    ('BANE', 'Нефть и газ', 'Oil and gas'),
    ('BAZA', 'Информационные технологии', 'Information technology'),
    ('BELU', 'Потребительский сектор', 'Consumer goods'),
    ('BSPB', 'Финансы', 'Finance'),
    ('BTBR', 'Информационные технологии', 'Information technology'),
    ('CBOM', 'Финансы', 'Finance'),
    ('CHMF', 'Металлы и добыча', 'Metals and mining'),
    ('CNRU', 'Информационные технологии', 'Information technology'),
    ('DATA', 'Информационные технологии', 'Information technology'),
    ('DELI', 'Потребительский сектор', 'Consumer goods'),
    ('DIAS', 'Информационные технологии', 'Information technology'),
    ('DVEC', 'Электроэнергетика', 'Electric power industry'),
    ('DOMRF','Финансы','Finance'),
    ('ELFV', 'Электроэнергетика', 'Electric power industry'),
    ('ENPG', 'Металлы и добыча', 'Metals and mining'),
    ('ETLN', 'Строительные компании', 'Construction companies'),
    ('EUTR', 'Потребительский сектор', 'Consumer goods'),
    ('FEES', 'Электроэнергетика', 'Electric power industry'),
    ('FESH', 'Транспорт', 'Transport'),
    ('FLOT', 'Транспорт', 'Transport'),
    ('GAZP', 'Нефть и газ', 'Oil and gas'),
    ('GEMC', 'Потребительский сектор', 'Consumer goods'),
    ('GLRX', 'Строительные компании', 'Construction companies'),
    ('GMKN', 'Металлы и добыча', 'Metals and mining'),
    ('HEAD', 'Информационные технологии', 'Information technology'),
    ('HNFG', 'Потребительский сектор', 'Consumer goods'),
    ('HYDR', 'Электроэнергетика', 'Electric power industry'),
    ('IRAO', 'Электроэнергетика', 'Electric power industry'),
    ('KAZT', 'Химия и нефтехимия', 'Chemistry and petrochemistry'),
    ('KZOS', 'Химия и нефтехимия', 'Chemistry and petrochemistry'),
    ('LENT', 'Потребительский сектор', 'Consumer goods'),
    ('LKOH', 'Нефть и газ', 'Oil and gas'),
    ('LSNG', 'Электроэнергетика', 'Electric power industry'),
    ('LSRG', 'Строительные компании', 'Construction companies'),
    ('MAGN', 'Металлы и добыча', 'Metals and mining'),
    ('MDMG', 'Потребительский сектор', 'Consumer goods'),
    ('MGNT', 'Потребительский сектор', 'Consumer goods'),
    ('MGTS', 'Телекоммуникации', 'Telecommunications'),
    ('MOEX', 'Финансы', 'Finance'),
    ('MRKC', 'Электроэнергетика', 'Electric power industry'),
    ('MRKP', 'Электроэнергетика', 'Electric power industry'),
    ('MRKU', 'Электроэнергетика', 'Electric power industry'),
    ('MRKV', 'Электроэнергетика', 'Electric power industry'),
    ('MSNG', 'Электроэнергетика', 'Electric power industry'),
    ('MSRS', 'Электроэнергетика', 'Electric power industry'),
    ('MTLR', 'Металлы и добыча', 'Metals and mining'),
    ('MTSS', 'Телекоммуникации', 'Telecommunications'),
    ('MVID', 'Потребительский сектор', 'Consumer goods'),
    ('NKHP', 'Транспорт', 'Transport'),
    ('NKNC', 'Химия и нефтехимия', 'Chemistry and petrochemistry'),
    ('NLMK', 'Металлы и добыча', 'Metals and mining'),
    ('NMTP', 'Транспорт', 'Transport'),
    ('NVTK', 'Нефть и газ', 'Oil and gas'),
    ('OGKB', 'Электроэнергетика', 'Electric power industry'),
    ('OZON', 'Информационные технологии', 'Information technology'),
    ('PHOR', 'Химия и нефтехимия', 'Chemistry and petrochemistry'),
    ('PLZL', 'Металлы и добыча', 'Metals and mining'),
    ('POSI', 'Информационные технологии', 'Information technology'),
    ('RASP', 'Металлы и добыча', 'Metals and mining'),
    ('RENI', 'Финансы', 'Finance'),
    ('RNFT', 'Нефть и газ', 'Oil and gas'),
    ('ROSN', 'Нефть и газ', 'Oil and gas'),
    ('RTKM', 'Телекоммуникации', 'Telecommunications'),
    ('RUAL', 'Металлы и добыча', 'Metals and mining'),
    ('SBER', 'Финансы', 'Finance'),
    ('SELG', 'Металлы и добыча', 'Metals and mining'),
    ('SFIN', 'Финансы', 'Finance'),
    ('SMLT', 'Строительные компании', 'Construction companies'),
    ('SNGS', 'Нефть и газ', 'Oil and gas'),
    ('SOFL', 'Информационные технологии', 'Information technology'),
    ('SPBE', 'Финансы', 'Finance'),
    ('SVAV', 'Потребительский сектор', 'Consumer goods'),
    ('SVCB', 'Финансы', 'Finance'),
    ('T', 'Финансы', 'Finance'),
    ('TATN', 'Нефть и газ', 'Oil and gas'),
    ('TGKA', 'Электроэнергетика', 'Electric power industry'),
    ('TGKN', 'Электроэнергетика', 'Electric power industry'),
    ('TRMK', 'Металлы и добыча', 'Metals and mining'),
    ('TRNFP', 'Нефть и газ', 'Oil and gas'),
    ('UPRO', 'Электроэнергетика', 'Electric power industry'),
    ('VKCO', 'Информационные технологии', 'Information technology'),
    ('VSMO', 'Металлы и добыча', 'Metals and mining'),
    ('VTBR', 'Финансы', 'Finance'),
    ('WUSH', 'Потребительский сектор', 'Consumer goods'),
    ('YDEX', 'Информационные технологии', 'Information technology'),
    ('X5', 'Потребительский сектор', 'Consumer goods'),
    ('RAGR', 'Потребительский сектор', 'Consumer goods'),
    ('UGLD', 'Металлы и добыча', 'Metals and mining');

DELETE FROM asset_label label
USING asset a
JOIN moex_sector_mapping mapping ON upper(trim(a.ticker)) = mapping.ticker
WHERE label.asset_id = a.id
  AND label.label = 'sector'
  AND upper(a.exchange) = 'MOEX';

INSERT INTO asset_label (asset_id, label, language, value)
SELECT
    a.id,
    'sector',
    labels.language,
    labels.value
FROM asset a
JOIN moex_sector_mapping mapping ON upper(trim(a.ticker)) = mapping.ticker
CROSS JOIN LATERAL (VALUES ('ru', mapping.sector_ru), ('en', mapping.sector_en)) AS labels(language, value)
WHERE upper(a.exchange) = 'MOEX';

DELETE FROM sector_peg_average;

WITH sector_labels AS (
    SELECT DISTINCT
        CASE
            WHEN upper(asset.exchange) IN ('NYSE', 'NASDAQ') THEN 'US'
            WHEN upper(asset.exchange) = 'MOEX' THEN 'MOEX'
        END AS market,
        asset.id AS asset_id,
        asset_label.language,
        asset_label.value AS sector
    FROM asset
    JOIN asset_label ON asset_label.asset_id = asset.id
    WHERE asset.is_broad_index_part = TRUE
      AND asset_label.label = 'sector'
      AND asset_label.value IS NOT NULL
      AND asset_label.value <> ''
)
INSERT INTO sector_peg_average (market, language, sector, average_peg, calculated_at)
SELECT
    sector_labels.market,
    sector_labels.language,
    sector_labels.sector,
    AVG(asset.peg),
    now()
FROM sector_labels
JOIN asset ON asset.id = sector_labels.asset_id
WHERE sector_labels.market IS NOT NULL
  AND asset.peg IS NOT NULL
GROUP BY sector_labels.market, sector_labels.language, sector_labels.sector;

DROP TABLE moex_sector_mapping;
