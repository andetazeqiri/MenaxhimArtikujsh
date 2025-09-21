
CREATE TABLE IF NOT EXISTS Artikuj (
    Barkod TEXT PRIMARY KEY,
    Emertimi TEXT NOT NULL,
    Njesia TEXT NOT NULL,
    DataSkadences DATE NOT NULL,
    Cmimi REAL NOT NULL,
    Lloj TEXT CHECK(Lloj IN ('I','V')) NOT NULL,
    KaTVSH INTEGER NOT NULL CHECK(KaTVSH IN (0,1)),
    Tipi TEXT CHECK(Tipi IN ('Ushqimore','Bulmet','Pije','Embelsire')) NOT NULL
);

INSERT OR IGNORE INTO Artikuj (Barkod, Emertimi, Njesia, DataSkadences, Cmimi, Lloj, KaTVSH, Tipi) VALUES
('1234567890123', 'Buke e Bardhe', 'Cope', '2025-09-30', 1.20, 'I', 0, 'Ushqimore'),
('1234567890124', 'Qumesht i Fresket', 'Litra', '2025-10-05', 1.80, 'I', 1, 'Ushqimore'),
('1234567890125', 'Coca Cola', 'Shishe', '2026-05-20', 1.50, 'V', 1, 'Pije'),
('1234567890126', 'Sheqer i Bardhe', 'Kg', '2027-09-20', 2.50, 'I', 0, 'Ushqimore'),
('1234567890127', 'Çokolate', 'Cope', '2026-03-20', 3.20, 'V', 1, 'Embelsire'),
('1234567890128', 'Kafe Turke', 'Pako', '2026-09-20', 4.50, 'I', 1, 'Pije'),
('1234567890129', 'Mish Puleshi', 'Kg', '2025-09-25', 8.90, 'I', 0, 'Ushqimore'),
('1234567890130', 'Ujë Mineral', 'Shishe', '2026-07-20', 0.80, 'V', 1, 'Pije'),
('1234567890131', 'Biskota', 'Pako', '2026-01-20', 2.30, 'V', 1, 'Embelsire'),
('1234567890132', 'Oriz i Bardhe', 'Kg', '2026-09-20', 3.40, 'I', 0, 'Ushqimore');


SELECT COUNT(*) as 'Total Records' FROM Artikuj;


SELECT * FROM Artikuj ORDER BY Emertimi;