-- schema_bai06.sql  (SQLite)
PRAGMA foreign_keys = ON;

-- Nếu cần làm mới:
DROP TABLE IF EXISTS MonAn;
DROP TABLE IF EXISTS NguoiDung;
DROP VIEW  IF EXISTS v_DanhSachMonAn;

-- Bảng người đóng góp
CREATE TABLE IF NOT EXISTS NguoiDung (
  IDNCC   INTEGER PRIMARY KEY,                  -- tự tăng (ROWID)
  HoVaTen TEXT    NOT NULL,
  QuyenHan TEXT   NOT NULL DEFAULT 'user'
           CHECK (QuyenHan IN ('user','admin'))
);

-- Bảng món ăn
CREATE TABLE IF NOT EXISTS MonAn (
  IDMA     INTEGER PRIMARY KEY,                 -- tự tăng
  TenMonAn TEXT    NOT NULL,
  HinhAnh  TEXT,                                -- lưu đường dẫn ảnh (hoặc để NULL). Nếu muốn lưu ảnh nhị phân: BLOB
  IDNCC    INTEGER  NOT NULL,
  NgayTao  TEXT     DEFAULT (datetime('now')),
  FOREIGN KEY (IDNCC) REFERENCES NguoiDung(IDNCC)
    ON UPDATE CASCADE
    ON DELETE RESTRICT
);

-- Index để tìm nhanh
CREATE INDEX IF NOT EXISTS idx_MonAn_IDNCC    ON MonAn(IDNCC);
CREATE INDEX IF NOT EXISTS idx_MonAn_TenMonAn ON MonAn(TenMonAn);

INSERT INTO NguoiDung (HoVaTen, QuyenHan) VALUES
 ('Nguyễn Văn An','user'),
 ('Trần Thị Bống','admin'),
 ('Lê Minh Cường','user');

INSERT INTO MonAn (TenMonAn, HinhAnh, IDNCC) VALUES
 ('Bún bò Huế', 'C:\\Images\\bunbo.jpg', 1),
 ('Cơm tấm',    'C:\\Images\\comtam.jpg', 2),
 ('Phở bò',     'C:\\Images\\phobo.jpg', 3),
 ('Bánh mì',    'C:\\Images\\banhmi.jpg', 1),
 ('Hủ tiếu',    'C:\\Images\\hutieu.jpg', 2),
 ('Xôi',        'C:\\Images\\xoi.jpg', 3),
 ('Gỏi cuốn',   'C:\\Images\\goicuon.jpg', 1);


-- VIEW tiện join sẵn để bind lên ListView
CREATE VIEW IF NOT EXISTS v_DanhSachMonAn AS
SELECT  MA.IDMA, MA.TenMonAn, MA.HinhAnh, MA.IDNCC,
        ND.HoVaTen, ND.QuyenHan
FROM MonAn MA
JOIN NguoiDung ND ON ND.IDNCC = MA.IDNCC;













-- TRUY VẤN MẪU
-- 1) Danh sách món + người đóng góp
-- SELECT * FROM v_DanhSachMonAn ORDER BY IDMA;

-- 2) Chọn ngẫu nhiên 1 món (để hiển thị hình + tên người đóng góp)
-- SELECT MA.IDMA, MA.TenMonAn, MA.HinhAnh, ND.HoVaTen
-- FROM MonAn MA
-- JOIN NguoiDung ND ON ND.IDNCC = MA.IDNCC
-- ORDER BY RANDOM()
-- LIMIT 1;

-- 3) Tìm theo tên món (dùng parameter trong C#): :kw
-- SELECT * FROM v_DanhSachMonAn WHERE TenMonAn LIKE '%' || :kw || '%';
