use ErdapfelDB

-- GEBIETE
insert into GEBIETE (REGION, LAND, ZUGEHOERIGKEIT)
values
    ('Groß-Bieberau', 'Deutschland', 'Lawful Neutral'),
    ('Noirmoutier', 'Frankreich', 'Neutral Good')

select * from GEBIETE

-- SORTEN
insert into ERDAEPFELSORTEN (NAME, KOCHEIGENSCHAFT, GEWICHT, GROESSE, HERKUNFTSORT)
values
    ('Ackersegen', 'Mehlig- bis festkochend', 7, 6, 1),
    ('Bonnotte', 'Vorwiegend festkochend', 4, 5, 2)

select * from ERDAEPFELSORTEN

-- GESCHAEFTE
insert into GESCHAEFTE (NAME, ERTRAEGLICHKEIT)
values
    ('Merkur', 7),
    ('Billa', 5),
    ('Hofer', 3),
    ('Lidl', 1)

select * from GESCHAEFTE

-- GESCHMAECKER
insert into GESCHMAECKER (BEZEICHNUNG)
values
    ('Bluttrig'),
    ('Würzig'),
    ('Süß'),
    ('Meeresluft')

select * from GESCHMAECKER

-- ANEKTODEN
insert into ANEKDOTEN (TITEL, LORE, AUTOR, HERKUNFT)
values
    (
        'Die Lebenschen Schlachten',
        'Du nicht die Kartoffel fühl verchen Zeiten sich für nur verühlen, der Lebenschen Schlachten als Sorte Salz- als ein trauffels gefärbt ist frühe Schale und ein Knollen Geschmack offeln wirken Schale dieser Geschmack.',
        'Johann Wolfgang von Kartoffel',
        'Pythonien'
    ),
    (
        'Der Fresche Geschmack der gelben Kartoffel',
        'Verrigen viel unst durch frühe Schiem gelben Schein Kartoffels meinst ist auffärd ihren Freschen Geschmack und beschinen einen der Schauen einen.',
        'Johann Wolfgang von Kartoffel',
        'Pythonien'
    ),
    (
        'Gleichnis des Fleisches der fest- und mehlig-kochenden Erdäpfel',
        'Du sehr ein Scheit, der Schale ist ein als Fleisch verbarte festkochenden Sein Fleisch das sich der Püreekartoffel.'
        'Der Fresche Geschmack der gelben Kartoffel',
        'Johann Wolfgang von Kartoffel',
        'Pythonien'
    )

select * from ANEKDOTEN

-- ERDAEPFELSORTEN_GESCHMAECKER
insert into ERDAEPFELSORTEN_GESCHMAECKER (ID_ERD, ID_GESCHM)
values
    (1, 1),
    (1, 2),
    (2, 3),
    (2, 4)

select * from ERDAEPFELSORTEN_GESCHMAECKER