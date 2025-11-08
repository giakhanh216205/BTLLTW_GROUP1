USE QuanLyBanThuoc;
GO

-- ========================
-- 1. ROLES
-- ========================
INSERT INTO roles (role_name)
VALUES
('Admin'),
('Pharmacist'),
('Cashier'),
('Warehouse'),
('Manager'),
('Sales'),
('CustomerSupport'),
('Delivery'),
('Doctor'),
('System');
GO

-- ========================
-- 2. USERS
-- ========================
INSERT INTO users (username, password, full_name, email, phone, role_id)
VALUES
('user1', 'pass1123', N'Đới Gia Khánh', 'giakhanh21@gmail.com', '0901000001', 1),
('user2', 'pass2123', N'phạm phú anh', 'ppanh2106@gmail.com', '0901000002', 2),
('user3', 'pass3123', N'Trần Gia Khánh', 'trangiakhanh@gmail.com', '0901000003', 3),
('user4', 'pass4123', N'Phạm Thị D', 'user4@gmail.com', '0901000004', 4),
('user5', 'pass5123', N'Vũ Văn E', 'user5@gmail.com', '0901000005', 5),
('user6', 'pass6123', N'Đỗ Thị F', 'user6@gmail.com', '0901000006', 6),
('user7', 'pass7123', N'Hoàng Văn G', 'user7@gmail.com', '0901000007', 7),
('user8', 'pass8123', N'Ngô Thị H', 'user8@gmail.com', '0901000008', 8),
('user9', 'pass9123', N'Phan Văn I', 'user9@gmail.com', '0901000009', 9),
('user10', 'pass10123', N'Bùi Thị K', 'user10@gmail.com', '0901000010', 10);
GO

-- ========================
-- 3. CUSTOMERS
-- ========================
INSERT INTO Customers (CustomerName, Address, Phone, Email, JoinDate)
VALUES
(N'Khách hàng 1', N'Số 1 Đường ABC, Hà Nội', '0911000001', 'customer1@gmail.com', '2025-01-01'),
(N'Khách hàng 2', N'Số 2 Đường ABC, Hà Nội', '0911000002', 'customer2@gmail.com', '2025-01-06'),
(N'Khách hàng 3', N'Số 3 Đường ABC, Hà Nội', '0911000003', 'customer3@gmail.com', '2025-01-11'),
(N'Khách hàng 4', N'Số 4 Đường ABC, Hà Nội', '0911000004', 'customer4@gmail.com', '2025-01-16'),
(N'Khách hàng 5', N'Số 5 Đường ABC, Hà Nội', '0911000005', 'customer5@gmail.com', '2025-01-21'),
(N'Khách hàng 6', N'Số 6 Đường ABC, Hà Nội', '0911000006', 'customer6@gmail.com', '2025-01-26'),
(N'Khách hàng 7', N'Số 7 Đường ABC, Hà Nội', '0911000007', 'customer7@gmail.com', '2025-02-01'),
(N'Khách hàng 8', N'Số 8 Đường ABC, Hà Nội', '0911000008', 'customer8@gmail.com', '2025-02-06'),
(N'Khách hàng 9', N'Số 9 Đường ABC, Hà Nội', '0911000009', 'customer9@gmail.com', '2025-02-11'),
(N'Khách hàng 10', N'Số 10 Đường ABC, Hà Nội', '0911000010', 'customer10@gmail.com', '2025-02-16');
GO

-- ========================
-- 4. SUPPLIERS
-- ========================
INSERT INTO suppliers (supplier_name, contact_name, address, email, phone)
VALUES
(N'Công ty Dược 1', N'Liên hệ 1', N'KCN 1 - Hà Nội', 'supplier1@duoc.vn', '0981000001'),
(N'Công ty Dược 2', N'Liên hệ 2', N'KCN 2 - Hà Nội', 'supplier2@duoc.vn', '0981000002'),
(N'Công ty Dược 3', N'Liên hệ 3', N'KCN 3 - Hà Nội', 'supplier3@duoc.vn', '0981000003'),
(N'Công ty Dược 4', N'Liên hệ 4', N'KCN 4 - Hà Nội', 'supplier4@duoc.vn', '0981000004'),
(N'Công ty Dược 5', N'Liên hệ 5', N'KCN 5 - Hà Nội', 'supplier5@duoc.vn', '0981000005'),
(N'Công ty Dược 6', N'Liên hệ 6', N'KCN 6 - Hà Nội', 'supplier6@duoc.vn', '0981000006'),
(N'Công ty Dược 7', N'Liên hệ 7', N'KCN 7 - Hà Nội', 'supplier7@duoc.vn', '0981000007'),
(N'Công ty Dược 8', N'Liên hệ 8', N'KCN 8 - Hà Nội', 'supplier8@duoc.vn', '0981000008'),
(N'Công ty Dược 9', N'Liên hệ 9', N'KCN 9 - Hà Nội', 'supplier9@duoc.vn', '0981000009'),
(N'Công ty Dược 10', N'Liên hệ 10', N'KCN 10 - Hà Nội', 'supplier10@duoc.vn', '0981000010');
GO

-- ========================
-- 5. CATEGORIES
-- ========================
INSERT INTO categories (category_name)
VALUES
(N'Thuốc kháng sinh'),
(N'Thuốc giảm đau'),
(N'Vitamin & Khoáng chất'),
(N'Thuốc tim mạch'),
(N'Thuốc tiêu hóa'),
(N'Thuốc hạ sốt'),
(N'Thuốc ho'),
(N'Dược mỹ phẩm'),
(N'Thực phẩm chức năng'),
(N'Thiết bị y tế');
GO

-- ========================
-- 6. PRODUCTS
-- ========================
INSERT INTO products (product_name, price, quantity, category_id, supplier_id, imagepath)
VALUES
(N'Thuốc mẫu 1', 50000, 100, 1, 1, 'images/products/1.jpg'),
(N'Thuốc mẫu 2', 60000, 120, 2, 2, 'images/products/2.jpg'),
(N'Thuốc mẫu 3', 70000, 140, 3, 3, 'images/products/3.jpg'),
(N'Thuốc mẫu 4', 80000, 160, 4, 4, 'images/products/4.jpg'),
(N'Thuốc mẫu 5', 90000, 180, 5, 5, 'images/products/5.jpg'),
(N'Thuốc mẫu 6', 100000, 200, 6, 6, 'images/products/6.jpg'),
(N'Thuốc mẫu 7', 110000, 220, 7, 7, 'images/products/7.jpg'),
(N'Thuốc mẫu 8', 120000, 240, 8, 8, 'images/products/8.jpg'),
(N'Thuốc mẫu 9', 130000, 260, 9, 9, 'images/products/9.jpg'),
(N'Thuốc mẫu 10', 140000, 280, 10, 10, 'images/products/10.jpg');
GO

-- ========================
-- 7. EMPLOYEES
-- ========================
INSERT INTO Employees (EmployeeName, Department, Position, Salary, HireDate, UserId)
VALUES
(N'Nhân viên 1', N'Bán hàng', N'Nhân viên', 10000000, '2024-01-01', 1),
(N'Nhân viên 2', N'Kho', N'Nhân viên', 10500000, '2024-02-01', 2),
(N'Nhân viên 3', N'Bán hàng', N'Trưởng nhóm', 12000000, '2024-03-01', 3),
(N'Nhân viên 4', N'Kho', N'Nhân viên', 11000000, '2024-04-01', 4),
(N'Nhân viên 5', N'Bán hàng', N'Trưởng nhóm', 13000000, '2024-05-01', 5),
(N'Nhân viên 6', N'Kho', N'Nhân viên', 10800000, '2024-06-01', 6),
(N'Nhân viên 7', N'Bán hàng', N'Nhân viên', 10200000, '2024-07-01', 7),
(N'Nhân viên 8', N'Kho', N'Trưởng nhóm', 12500000, '2024-08-01', 8),
(N'Nhân viên 9', N'Bán hàng', N'Nhân viên', 11500000, '2024-09-01', 9),
(N'Nhân viên 10', N'Kho', N'Nhân viên', 11200000, '2024-10-01', 10);
GO

-- ========================
-- 8. ORDERS
-- ========================
INSERT INTO orders (customer_id, user_id, order_date, status, total_amount)
VALUES
(1, 1, '2025-01-01', N'Pending', 250000),
(2, 2, '2025-01-02', N'Completed', 300000),
(3, 3, '2025-01-03', N'Pending', 150000),
(4, 4, '2025-01-04', N'Completed', 180000),
(5, 5, '2025-01-05', N'Pending', 350000),
(6, 6, '2025-01-06', N'Completed', 400000),
(7, 7, '2025-01-07', N'Pending', 275000),
(8, 8, '2025-01-08', N'Completed', 450000),
(9, 9, '2025-01-09', N'Pending', 200000),
(10, 10, '2025-01-10', N'Completed', 500000);
GO

-- ========================
-- 9. ORDER DETAILS
-- ========================
INSERT INTO order_details (order_id, product_id, quantity, price)
VALUES
(1, 1, 2, 50000),
(2, 2, 3, 60000),
(3, 3, 1, 70000),
(4, 4, 4, 80000),
(5, 5, 2, 90000),
(6, 6, 3, 100000),
(7, 7, 1, 110000),
(8, 8, 2, 120000),
(9, 9, 3, 130000),
(10, 10, 4, 140000);
GO
