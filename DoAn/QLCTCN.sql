/*
-----------------------------------------------------------------
-- TÊN CƠ SỞ DỮ LIỆU: QuanLyThuChiWinforms
-- HỆ QUẢN TRỊ CSDL: Microsoft SQL Server (T-SQL)
-- MÔ TẢ: CSDL cho ứng dụng WinForms C# quản lý thu chi
-- ĐÁP ỨNG CÁC YÊU CẦU TRONG PHIẾU ĐIỂM
-----------------------------------------------------------------
*/

-- 1. Tạo Cơ sở dữ liệu
-- Bạn có thể chạy riêng dòng này trước, hoặc chạy toàn bộ file
CREATE DATABASE QuanLyThuChiWinforms;
GO

-- 2. Sử dụng Cơ sở dữ liệu vừa tạo
USE QuanLyThuChiWinforms;
GO

-- ---------------------------------------------------------------
-- BẢNG 1: NguoiDung (Người dùng)
-- MỤC ĐÍCH: Đáp ứng STT 1 (Đăng nhập, Đổi mật khẩu, Đăng ký) & STT 4 (Phân quyền)
-- ---------------------------------------------------------------
CREATE TABLE NguoiDung (
    UserID INT IDENTITY(1,1) PRIMARY KEY, -- Khóa chính tự động tăng (STT 5)
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    
    -- QUAN TRỌNG: Trong code C#, bạn PHẢI băm (hash) mật khẩu trước khi lưu vào đây.
    -- Ví dụ: dùng SHA256 hoặc BCRYPT. Tuyệt đối KHÔNG lưu mật khẩu gốc.
    MatKhauHash NVARCHAR(255) NOT NULL, 
    
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    
    -- Dùng cho STT 4: Phân quyền
    VaiTro NVARCHAR(20) NOT NULL DEFAULT N'User' 
        CHECK (VaiTro IN (N'Admin', N'User')), -- Ràng buộc dữ liệu (STT 5)
        
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

-- ---------------------------------------------------------------
-- BẢNG 2: ViTien (Ví tiền / Nguồn tiền)
-- MỤC ĐÍCH: Form "danh mục" (STT 5). Mỗi người dùng có thể có nhiều ví.
-- ---------------------------------------------------------------
CREATE TABLE ViTien (
    WalletID INT IDENTITY(1,1) PRIMARY KEY, -- Khóa chính tự động tăng
    TenVi NVARCHAR(100) NOT NULL,
    SoDuBanDau DECIMAL(18, 2) NOT NULL DEFAULT 0.00,
    
    -- Khóa ngoại (STT 5) liên kết ví này thuộc về người dùng nào
    UserID INT NOT NULL, 
    
    CONSTRAINT FK_ViTien_NguoiDung FOREIGN KEY (UserID)
        REFERENCES NguoiDung(UserID)
        ON DELETE CASCADE -- Nếu xóa người dùng, ví của họ cũng bị xóa
);
GO

-- ---------------------------------------------------------------
-- BẢNG 3: DanhMuc (Danh mục Thu/Chi)
-- MỤC ĐÍCH: Form "danh mục" (STT 5). 
-- Bảng này dùng cho cả 2 form: Danh mục Thu và Danh mục Chi.
-- ---------------------------------------------------------------
CREATE TABLE DanhMuc (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY, -- Khóa chính tự động tăng
    TenDanhMuc NVARCHAR(100) NOT NULL,
    
    -- 'Thu' (Income) hoặc 'Chi' (Expense)
    LoaiDanhMuc NVARCHAR(10) NOT NULL 
        CHECK (LoaiDanhMuc IN (N'Thu', N'Chi')), -- Ràng buộc dữ liệu
        
    -- Cho phép danh mục là chung (NULL) hoặc của riêng người dùng (UserID)
    UserID INT NULL, 
    
    CONSTRAINT FK_DanhMuc_NguoiDung FOREIGN KEY (UserID)
        REFERENCES NguoiDung(UserID)
        ON DELETE SET NULL, -- Nếu xóa người dùng, danh mục họ tạo trở thành "chung"
        
    -- Ràng buộc: Tên danh mục + Loại + User phải là duy nhất
    CONSTRAINT UK_DanhMuc_Ten_Loai_User UNIQUE (TenDanhMuc, LoaiDanhMuc, UserID)
);
GO

-- ---------------------------------------------------------------
-- BẢNG 4: GiaoDich (Giao dịch Thu/Chi)
-- MỤC ĐÍCH: "Form xử lý chức năng chính" (STT 5)
-- ---------------------------------------------------------------
CREATE TABLE GiaoDich (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY, -- Khóa chính tự động tăng
    SoTien DECIMAL(18, 2) NOT NULL,
    NgayGiaoDich DATETIME NOT NULL DEFAULT GETDATE(),
    MoTa NVARCHAR(500),
    
    -- Khóa ngoại liên kết giao dịch này thuộc về ví nào
    WalletID INT NOT NULL,
    -- Khóa ngoại liên kết giao dịch này thuộc danh mục nào
    CategoryID INT NOT NULL, 
    
    -- Ràng buộc khóa ngoại (STT 5)
    CONSTRAINT FK_GiaoDich_ViTien FOREIGN KEY (WalletID)
        REFERENCES ViTien(WalletID)
        ON DELETE NO ACTION, -- Không cho xóa ví nếu vẫn còn giao dịch
        
    CONSTRAINT FK_GiaoDich_DanhMuc FOREIGN KEY (CategoryID)
        REFERENCES DanhMuc(CategoryID)
        ON DELETE NO ACTION, -- Không cho xóa danh mục nếu vẫn còn giao dịch
        
    -- Ràng buộc dữ liệu (STT 5)
    CONSTRAINT CHK_SoTien_Positive CHECK (SoTien > 0)
);
GO

-- ---------------------------------------------------------------
-- THÊM DỮ LIỆU MẪU (Để bạn test code C# ngay)
-- ---------------------------------------------------------------

-- 1. Tạo 2 người dùng: 1 Admin, 1 User
-- (Lưu ý: Bạn phải băm mật khẩu '123456' trong C# rồi cập nhật lại)
INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, Email, VaiTro)
VALUES 
('admin', 'HASH_CUA_123456', N'Quản Trị Viên', 'admin@email.com', N'Admin'),
('thanhle', 'HASH_CUA_123456', N'Lê Văn Thành', 'thanhle@email.com', N'User');
GO

-- 2. Tạo ví cho người dùng 'thanhle' (giả sử UserID = 2)
PRINT 'Inserting sample wallets...';
INSERT INTO ViTien (TenVi, SoDuBanDau, UserID)
VALUES
(N'Ví tiền mặt (VND)', 1500000, 2),
(N'Tiền để ở nhà', 5000000, 2);
GO

-- 3. Tạo các danh mục (NULL UserID là danh mục mặc định cho mọi người)
PRINT 'Inserting sample categories...';
-- Danh mục CHI
INSERT INTO DanhMuc (TenDanhMuc, LoaiDanhMuc, UserID)
VALUES
(N'Ăn uống', N'Chi', NULL),
(N'Đi lại', N'Chi', NULL),
(N'Hóa đơn điện/nước', N'Chi', NULL),
(N'Mua sắm', N'Chi', NULL),
(N'Giải trí', N'Chi', 2); -- Danh mục riêng của 'thanhle'

-- Danh mục THU
INSERT INTO DanhMuc (TenDanhMuc, LoaiDanhMuc, UserID)
VALUES
(N'Lương', N'Thu', NULL),
(N'Thưởng', N'Thu', NULL),
(N'Bán hàng online', N'Thu', 2); -- Danh mục riêng của 'thanhle'
GO

-- 4. Tạo một vài giao dịch mẫu cho 'thanhle' (UserID = 2)
-- Giả sử ID:
-- Ví 'Ví tiền mặt (VND)' (WalletID = 1)
-- Danh mục 'Lương' (CategoryID = 6)
-- Danh mục 'Ăn uống' (CategoryID = 1)
-- Danh mục 'Đi lại' (CategoryID = 2)

-- Một khoản THU (Lương)
INSERT INTO GiaoDich (SoTien, NgayGiaoDich, MoTa, WalletID, CategoryID)
VALUES
(10000000, '2025-11-05 09:00:00', N'Lương tháng 10', 1, 6);

-- Hai khoản CHI (Ăn uống, Đi lại)
INSERT INTO GiaoDich (SoTien, NgayGiaoDich, MoTa, WalletID, CategoryID)
VALUES
(75000, '2025-11-05 12:30:00', N'Cơm trưa văn phòng', 1, 1),
(50000, '2025-11-05 18:00:00', N'Đổ xăng xe máy', 1, 2);
GO

UPDATE NguoiDung
SET MatKhauHash = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92'
WHERE TenDangNhap = 'admin';
GO

UPDATE NguoiDung
SET MatKhauHash = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92' ---mk: 123456---
WHERE TenDangNhap = 'thanhle';
GO