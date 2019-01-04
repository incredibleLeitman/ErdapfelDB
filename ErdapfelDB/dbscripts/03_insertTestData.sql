use ErdapfelDB

-- GEBIETE
insert into GEBIETE (REGION, LAND, ZUGEHOERIGKEIT)
values
    ('Groß-Bieberau', 'Deutschland', 'Lawful Neutral'),
    ('Noirmoutier', 'Frankreich', 'Neutral Good'),
    ('Niederösterreich', 'Österreich', 'Lawful Evil'),
    ('Atzenbrugg', 'Österreich', 'Neutral Good'),
    ('Köln', 'Deutschland', 'Neutral Evil')

select * from GEBIETE

-- SORTEN
insert into ERDAEPFELSORTEN (NAME, KOCHEIGENSCHAFT, GEWICHT, GROESSE, HERKUNFTSORT)
values
    ('Ackersegen', 'Mehlig- bis festkochend', 7, 6, 1),
    ('Bonnotte', 'Vorwiegend festkochend', 4, 5, 2),
    ('Ditta', 'Festkochend', 5, 3, 3)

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
        'Du sehr ein Scheit, der Schale ist ein als Fleisch verbarte festkochenden Sein Fleisch das sich der Püreekartoffel.',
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

-- ERDAEPFELSORTEN_ANEKDOTEN
insert into ERDAEPFELSORTEN_ANEKDOTEN (ID_ERD, ID_ANEK)
values
    (1, 1),
    (2, 2),
    (1, 3),
    (2, 3)

select * from ERDAEPFELSORTEN_ANEKDOTEN

-- GERICHTE
insert into GERICHTE (NAME, DAUER, SCHWIERIGKEIT, ANLEITUNG)
values
    (
        'Bratkartoffeln',
        45,
        3,
        'Kartoffeln kochen, dann schälen. In der Pfanne goldgelb braten. Dabei je nach Vorliebe würzen mit Muskat, Rosmarin und/oder Majoran.'
    ),
	(
		'Gestampfte Bratkartoffeln',
		45,
		5,
		'Ganze, ungeschälte Kartoffeln im Salzwasser fertig kochen. Die heißen Kartoffeln schälen und in feine Scheiben schneiden. Zwiebel schälen und genauso in dünne Scheiben schneiden. In einer Pfanne Öl erhitzen und Zwiebeln schnell anrösten. Kartoffeln dazugeben, mit Salz und Pfeffer abschmecken und gut vermischen. Zugedeckt so lange rösten, bis die Kartoffeln unten leicht gelb werden. Kartoffeln mit der Suppe ablöschen und noch einmal kurz anrösten. Gestampfte Bratkartoffeln mit Petersille bestreuen und servieren.'
	),
	(
		'Klassischer Erdäpfelsalat',
		20,
		2,
		'Erdäpfel mit der Schale kochen. Anschließend schälen und noch warm dünnblättrig in eine große Schüssel schneiden. Nun die Suppe erwärmen und sofort zu den Erdäpfeln geben. Mit Essig, Öl, Zwiebeln, Salz und Pfeffer würzen und so lange unterrühren, bis er eine sämige Bindung bekommt. Zum Schluss nach Belieben mit Senf und Zucker abschmecken.'
	),
	(
		'Erdäpfelknödel',
		45,
		6,
		'Erdäpfel mit der Schale kochen. Abschütten, schälen und noch heiß durch eine Presse drücken. Auf einer bemehlten Arbeitsfläche mit den restlichen Zutaten verkneten. Eine Rolle formen und für ungefähr 1/2 Stunde abgedeckt bei Zimmertemperatur ruhen lassen. Von der Rolle gleich große Stücke abschneiden und zu Knödeln formen. In einem großen Topf Wasser zum Kochen bringen und salzen. Die Knödeln hineingeben und für ungefähr 15-20 Minuten leicht köcheln lassen. Erdäpfelknödel servieren.'
	)

select * from GERICHTE

-- ERDAEPFELSORTEN_GERICHTE
insert into ERDAEPFELSORTEN_GERICHTE (ID_ERD, ID_GER)
values
    (2, 1),
    (3, 1),
	(2, 2),
	(3, 2),
	(2, 3),
	(3, 3),
	(1, 4)

select * from ERDAEPFELSORTEN_GERICHTE

-- GERICHTE_ANEKDOTEN
insert into GERICHTE_ANEKDOTEN (ID_GER, ID_ANEK)
values
    (1, 1)

select * from GERICHTE_ANEKDOTEN

-- ERDAEPFELSORTEN_GESCHAEFTE
insert into ERDAEPFELSORTEN_GESCHAEFTE (ID_ERD, ID_GESCH)
values
    (1, 1),
    (1, 2),
    (2, 2),
    (3, 1),
    (3, 2),
    (3, 3)

select * from ERDAEPFELSORTEN_GESCHAEFTE

-- ERDAEPFELSORTEN_GEBIETE
insert into ERDAEPFELSORTEN_GEBIETE (ID_ERD, ID_GEB)
values
    
    (1, 1),
    (2, 2),
    (3, 3),
    (3, 4),
    (1, 5)

select * from ERDAEPFELSORTEN_GEBIETE