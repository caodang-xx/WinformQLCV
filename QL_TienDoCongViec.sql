USE QL_TienDoCongViec;
GO

CREATE TABLE PhongBan (
    MaPhongBan  INT IDENTITY(1,1) PRIMARY KEY,
    TenPhongBan NVARCHAR(100) NOT NULL
);
GO

-- Bảng 2: Nhân Viên
CREATE TABLE NhanVien (
    MaNV        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    NgaySinh    DATE NULL,
    GioiTinh    BIT NULL,               -- 1: Nam, 0: Nữ
    DienThoai   VARCHAR(20) NULL,
    Email       NVARCHAR(100) NULL,
    MaPhongBan  INT NULL,
    TrangThai   BIT NOT NULL DEFAULT 1,  -- 1: Đang làm, 0: Nghỉ
    CONSTRAINT FK_NhanVien_PhongBan FOREIGN KEY (MaPhongBan) REFERENCES PhongBan(MaPhongBan)
);
GO

-- Bảng 3: Tài Khoản (Đăng nhập)
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) NOT NULL PRIMARY KEY,
    MatKhau     VARCHAR(200) NOT NULL,
    MaNV        INT NOT NULL UNIQUE,
    Quyen       NVARCHAR(50) NOT NULL,   -- 'Admin' hoặc 'NhanVien'
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

-- Bảng 4: Dự Án
CREATE TABLE DuAn (
    MaDA               INT IDENTITY(1,1) PRIMARY KEY,
    TenDA              NVARCHAR(200) NOT NULL,
    MoTa               NVARCHAR(500) NULL,
    NgayBatDau         DATE NOT NULL,
    NgayKetThucDuKien  DATE NULL,
    NgayKetThucThucTe  DATE NULL,
    TrangThai          NVARCHAR(50) NOT NULL,
    MaChuNhiem         INT NULL,
    CONSTRAINT FK_DuAn_NhanVien FOREIGN KEY (MaChuNhiem) REFERENCES NhanVien(MaNV)
);
GO

-- Bảng 5: Công Việc
CREATE TABLE CongViec (
    MaCV          INT IDENTITY(1,1) PRIMARY KEY,
    TenCV         NVARCHAR(200) NOT NULL,
    MoTa          NVARCHAR(500) NULL,
    MaDA          INT NOT NULL,
    MaNVPhuTrach  INT NULL,
    NgayBatDau    DATE NOT NULL,
    Deadline      DATE NOT NULL,
    TienDo        INT NOT NULL DEFAULT 0,
    TrangThai     NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_CongViec_DuAn FOREIGN KEY (MaDA) REFERENCES DuAn(MaDA),
    CONSTRAINT FK_CongViec_NhanVien FOREIGN KEY (MaNVPhuTrach) REFERENCES NhanVien(MaNV)
);
GO

-- Bảng 6: Phân Công Công Việc (Chi tiết)
CREATE TABLE PhanCongCongViec (
    MaPC    INT IDENTITY(1,1) PRIMARY KEY,
    MaCV    INT NOT NULL,
    MaNV    INT NOT NULL,
    VaiTro  NVARCHAR(100) NULL,
    GhiChu  NVARCHAR(200) NULL,
    CONSTRAINT FK_PhanCong_CongViec FOREIGN KEY (MaCV) REFERENCES CongViec(MaCV),
    CONSTRAINT FK_PhanCong_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO


-- 4. THÊM DỮ LIỆU MẪU (DATA SEEDING) 

PRINT N'Đang thêm dữ liệu mẫu...';

-- 4.1. Dữ liệu Phòng Ban
INSERT INTO PhongBan (TenPhongBan) VALUES 
(N'Ban Giám Đốc'),
(N'Phòng Hành Chính - Nhân Sự'),
(N'Phòng Kỹ Thuật (IT)'),
(N'Phòng Marketing & Truyền Thông'),
(N'Phòng Kinh Doanh (Sales)');
GO

-- 4.2. Dữ liệu Nhân Viên (15 Người)
INSERT INTO NhanVien (HoTen, NgaySinh, GioiTinh, DienThoai, Email, MaPhongBan, TrangThai) VALUES
(N'Nguyễn Văn An', '1990-01-15', 1, '0901234567', 'an.nguyen@cty.com', 1, 1), -- Giám đốc (Admin)
(N'Trần Thị Bích', '1995-05-20', 0, '0902345678', 'bich.tran@cty.com', 2, 1), 
(N'Lê Văn Cường', '1992-08-10', 1, '0903456789', 'cuong.le@cty.com', 3, 1), -- Trưởng phòng IT
(N'Phạm Thị Dung', '1998-12-05', 0, '0904567890', 'dung.pham@cty.com', 3, 1),
(N'Hoàng Văn Em', '1996-03-25', 1, '0905678901', 'em.hoang@cty.com', 3, 1),
(N'Đỗ Thị F', '2000-07-14', 0, '0906789012', 'f.do@cty.com', 4, 1),
(N'Ngô Văn Giang', '1993-09-30', 1, '0907890123', 'giang.ngo@cty.com', 4, 1),
(N'Bùi Thị Hoa', '1997-02-18', 0, '0908901234', 'hoa.bui@cty.com', 5, 1),
(N'Vũ Văn Hùng', '1991-11-11', 1, '0909012345', 'hung.vu@cty.com', 5, 1),
(N'Đặng Thị Kim', '1999-06-22', 0, '0910123456', 'k.dang@cty.com', 2, 1),
(N'Trịnh Văn Long', '1994-04-04', 1, '0911234567', 'long.trinh@cty.com', 3, 1),
(N'Lý Thị Mơ', '2001-10-10', 0, '0912345678', 'mo.ly@cty.com', 4, 1),
(N'Mai Văn Nam', '1989-01-01', 1, '0913456789', 'nam.mai@cty.com', 5, 1),
(N'Cao Thị Oanh', '1995-08-15', 0, '0914567890', 'oanh.cao@cty.com', 3, 1),
(N'Phan Văn Phú', '1997-12-31', 1, '0915678901', 'phu.phan@cty.com', 3, 1);
GO

-- 4.3. Dữ liệu Tài Khoản (Tương ứng 15 NV - Mật khẩu chung: 123)
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV, Quyen) VALUES
('admin', '123', 1, 'Admin'),
('bichtran', '123', 2, 'NhanVien'),
('cuongle', '123', 3, 'Admin'),
('dungpham', '123', 4, 'NhanVien'),
('emhoang', '123', 5, 'NhanVien'),
('dothif', '123', 6, 'NhanVien'),
('giangngo', '123', 7, 'NhanVien'),
('hoabui', '123', 8, 'NhanVien'),
('hunvu', '123', 9, 'NhanVien'),
('kimdang', '123', 10, 'NhanVien'),
('longtrinh', '123', 11, 'NhanVien'),
('moly', '123', 12, 'NhanVien'),
('nammai', '123', 13, 'NhanVien'),
('oanhcao', '123', 14, 'NhanVien'),
('phuphan', '123', 15, 'NhanVien');
GO

-- 4.4. Dữ liệu Dự Án
INSERT INTO DuAn (TenDA, MoTa, NgayBatDau, NgayKetThucDuKien, NgayKetThucThucTe, TrangThai, MaChuNhiem) VALUES
(N'Xây dựng Website E-commerce', N'Web bán hàng trực tuyến', '2024-01-01', '2024-06-30', NULL, N'Đang thực hiện', 3),
(N'Phát triển App Mobile Nội bộ', N'App chấm công và quản lý', '2024-02-15', '2024-08-15', NULL, N'Mới tạo', 3),
(N'Chiến dịch Marketing Mùa Hè', N'Quảng cáo đa nền tảng', '2024-05-01', '2024-07-30', NULL, N'Đang thực hiện', 6),
(N'Tuyển dụng nhân sự Quý 2', N'Tuyển 5 Dev và 2 Sales', '2024-03-01', '2024-04-30', '2024-04-28', N'Hoàn thành', 2),
(N'Mở rộng thị trường miền Bắc', N'Tìm kiếm đại lý phân phối', '2024-01-10', '2024-12-31', NULL, N'Đang thực hiện', 13);
GO

-- 4.5. Dữ liệu Công Việc
INSERT INTO CongViec (TenCV, MoTa, MaDA, MaNVPhuTrach, NgayBatDau, Deadline, TienDo, TrangThai) VALUES
-- Dự án 1: Web
(N'Thiết kế Database', N'Tạo ERD và Script SQL', 1, 3, '2024-01-01', '2024-01-15', 100, N'Hoàn thành'),
(N'Code Backend API', N'Viết API đăng nhập, sản phẩm', 1, 4, '2024-01-16', '2024-02-28', 80, N'Đang thực hiện'),
(N'Code Frontend ReactJS', N'Giao diện trang chủ', 1, 5, '2024-01-20', '2024-03-15', 60, N'Đang thực hiện'),
(N'Kiểm thử (Testing)', N'Test lỗi cơ bản', 1, 11, '2024-03-01', '2024-03-30', 0, N'Chưa bắt đầu'),
-- Dự án 2: Mobile
(N'Thiết kế UI/UX', N'Vẽ màn hình Figma', 2, 14, '2024-02-15', '2024-03-01', 100, N'Hoàn thành'),
(N'Code Mobile Flutter', N'Code khung sườn app', 2, 15, '2024-03-02', '2024-05-01', 30, N'Đang thực hiện'),
-- Dự án 3: Marketing
(N'Viết Content Fanpage', N'3 bài viết/tuần', 3, 6, '2024-05-01', '2024-07-30', 50, N'Đang thực hiện'),
(N'Chạy Ads Google', N'Setup từ khóa', 3, 7, '2024-05-05', '2024-06-05', 20, N'Đang thực hiện'),
(N'Thiết kế Banner', N'Banner giảm giá', 3, 12, '2024-05-02', '2024-05-10', 100, N'Hoàn thành'),
-- Dự án 4: Tuyển dụng
(N'Đăng tin tuyển dụng', N'TopCV, Vietnamworks', 4, 2, '2024-03-01', '2024-03-15', 100, N'Hoàn thành'),
(N'Phỏng vấn vòng 1', N'Sàng lọc hồ sơ', 4, 10, '2024-03-16', '2024-03-31', 100, N'Hoàn thành'),
-- Dự án 5: Sales
(N'Khảo sát thị trường', N'Đi thực tế', 5, 8, '2024-01-10', '2024-02-10', 100, N'Hoàn thành'),
(N'Gặp gỡ đối tác A', N'Thương thảo', 5, 9, '2024-02-15', '2024-02-20', 100, N'Hoàn thành'),
(N'Gặp gỡ đối tác B', N'Ký kết hợp đồng', 5, 13, '2024-03-01', '2024-03-05', 90, N'Đang thực hiện'),
(N'Báo cáo doanh số Q1', N'Tổng hợp', 5, 8, '2024-04-01', '2024-04-05', 0, N'Tạm dừng');
GO

-- 4.6. Dữ liệu Phân Công
INSERT INTO PhanCongCongViec (MaCV, MaNV, VaiTro, GhiChu) VALUES
(1, 3, N'Leader', N'Chịu trách nhiệm chính'),
(1, 4, N'Support', N'Hỗ trợ review code'),
(2, 4, N'Main Dev', N'Code chính'),
(2, 5, N'Sub Dev', N'Hỗ trợ module nhỏ'),
(3, 5, N'Frontend', N'Cắt HTML/CSS'),
(4, 11, N'Tester', N'Log bug lên Jira'),
(5, 14, N'Designer', N'Vẽ giao diện'),
(6, 15, N'Developer', N'Code Mobile'),
(7, 6, N'Content', N'Viết bài'),
(7, 12, N'Designer', N'Thiết kế ảnh'),
(8, 7, N'Ads Manager', N'Tối ưu chi phí'),
(10, 2, N'Interviewer', N'Phỏng vấn'),
(11, 10, N'HR', N'Gọi điện'),
(12, 8, N'Sales', N'Đi thị trường'),
(14, 13, N'Sales Manager', N'Chốt hợp đồng');
GO

PRINT N'--- HOÀN TẤT TẠO DATABASE VÀ DỮ LIỆU MẪU ---';