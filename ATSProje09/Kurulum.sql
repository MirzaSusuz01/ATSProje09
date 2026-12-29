CREATE TABLE IF NOT EXISTS Pozisyon (
    Id INTEGER PRIMARY KEY,
    Departman TEXT NOT NULL,
    Unvan TEXT NOT NULL,
    Beceriler TEXT NOT NULL,
    Sehir TEXT,
    Model TEXT,
    Aktif INTEGER DEFAULT 1,
    UNIQUE (Departman, Unvan)
);

CREATE TABLE IF NOT EXISTS Basvurular (
    Id INTEGER PRIMARY KEY,
    Aday TEXT NOT NULL,
    PozisyonId INTEGER NOT NULL REFERENCES Pozisyon(Id),
    Beceriler TEXT NOT NULL,
    Oturum TEXT NOT NULL,
    KayitZamani TEXT DEFAULT CURRENT_TIMESTAMP,
    Gorusme TEXT DEFAULT '',
    Asama TEXT DEFAULT 'Başvuru',
    Teklif INTEGER DEFAULT 0,
    UNIQUE (Aday, PozisyonId, Oturum)
);

INSERT OR IGNORE INTO Pozisyon (Departman, Unvan, Beceriler, Sehir, Model) VALUES
('Bilgi İşlem', 'Yazılım Stajyeri', 'C#, SQL, Git', 'Adana', 'Hibrit'),
('Finans', 'Muhasebe Asistanı', 'Excel, Muhasebe', 'Ankara', 'Ofis'),
('İnsan Kaynakları', 'İşe Alım Asistanı', 'Excel, İletişim, İngilizce', 'İstanbul', 'Uzaktan');

CREATE VIEW IF NOT EXISTS BasvuruListesi AS
SELECT b.Id, b.Aday, p.Unvan, p.Departman, b.Asama AS Aşama, b.Beceriler,
       p.Beceriler AS Aranan, b.Gorusme, b.Teklif, b.Oturum
FROM Basvurular b JOIN Pozisyon p ON p.Id = b.PozisyonId;

CREATE TABLE IF NOT EXISTS BasvuruArsivi (
    Id INTEGER PRIMARY KEY,
    Aday TEXT, PozisyonId INTEGER, Beceriler TEXT,
    Asama TEXT, Gorusme TEXT, Teklif INTEGER,
    ArsivTarihi TEXT DEFAULT CURRENT_TIMESTAMP
);

CREATE TRIGGER IF NOT EXISTS BasvurularYedekle
BEFORE UPDATE OF Beceriler ON Basvurular
BEGIN
    INSERT INTO BasvuruArsivi (Aday, PozisyonId, Beceriler, Asama, Gorusme, Teklif)
    VALUES (OLD.Aday, OLD.PozisyonId, OLD.Beceriler, OLD.Asama, OLD.Gorusme, OLD.Teklif);
END;
