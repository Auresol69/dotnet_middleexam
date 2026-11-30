# Kế hoạch phát triển dự án E-Commerce (.NET MVC)

## 1. Tổng quan dự án (Project Overview)
Dự án là một ứng dụng Web theo mô hình MVC (Model-View-Controller) sử dụng framework ASP.NET Core. Hệ thống được chia thành 2 phần biệt lập:
*   **Trang User:** Xem danh sách sản phẩm, chi tiết sản phẩm và thực hiện chức năng mua hàng.
*   **Trang Admin:** Quản lý danh sách sản phẩm, quản lý người dùng/khách hàng. Đăng nhập qua một URL riêng biệt, sử dụng cơ chế lưu trữ Session.

## 2. Công nghệ sử dụng (Tech Stack)
*   **Framework:** ASP.NET Core MVC (.NET 6 hoặc .NET 8)
*   **Database:** SQL Server
*   **ORM:** Entity Framework Core (Code First)
*   **Authentication:** Session-based Authentication
*   **Frontend:** HTML, CSS, Bootstrap, jQuery (Có thể tuỳ biến giao diện Admin giống với template Blazor trong ảnh tham khảo).

## 3. Cấu trúc CSDL dự kiến (Database Schema)
Dựa trên hình ảnh tham khảo, hệ thống cần các thực thể chính:

*   **User / Customer (Khách hàng):** Mã khách hàng, Họ tên, Giới tính, Ngày sinh, Điện thoại, Email, Địa chỉ, Thành phố, Ngày tạo, Vai trò (Admin/User), Username, Password.
*   **Product (Sản phẩm):** Mã sản phẩm, Tên sản phẩm, Danh mục, Nhà cung cấp, Đơn vị, Giá bán, Giá vốn, Tồn kho, Trạng thái, Ngày tạo, Hình ảnh, Mô tả.
*   **Category (Danh mục):** Mã danh mục, Tên danh mục.
*   **Order & OrderDetail (Đơn hàng):** Phục vụ cho chức năng mua hàng của User.

## 4. Cấu trúc dự án (Project Structure)
Sử dụng tính năng **Areas** của ASP.NET Core để tách biệt hoàn toàn Admin:
*   `/Controllers/`, `/Views/`: Dành cho trang User (Trang chủ, Sản phẩm, Giỏ hàng).
*   `/Areas/Admin/Controllers/`, `/Areas/Admin/Views/`: Dành riêng cho trang Admin.
    *   URL truy cập: `youdomain.com/admin/login`

## 5. Kế hoạch triển khai (Implementation Plan)

### Giai đoạn 1: Khởi tạo và Thiết kế Database (Ngày 1)
- [ ] Tạo project ASP.NET Core MVC.
- [ ] Thiết lập file `appsettings.json` (Chuỗi kết nối DB).
- [ ] Viết các Models (User, Product, Category, Order...).
- [ ] Thiết lập `ApplicationDbContext` và cấu hình Entity Framework Core.
- [ ] Chạy Migration và Update Database (Tạo bảng dưới SQL Server).
- [ ] Thêm dữ liệu mẫu (Seeding data) cho Admin account và một vài Products/Users.

### Giai đoạn 2: Cấu hình Session & Xây dựng trang Admin (Ngày 2-3)
- [ ] Cấu hình Session trong `Program.cs` (`builder.Services.AddSession()`, `app.UseSession()`).
- [ ] Tạo Area `Admin`.
- [ ] Xây dựng `LoginController` trong Area Admin.
    - [ ] View đăng nhập riêng.
    - [ ] Xử lý logic kiểm tra DB và lưu thông tin vào `HttpContext.Session`.
- [ ] Xây dựng Action Filter `[AdminSessionCheck]` để bảo vệ các Controller trong khu vực Admin (Kiểm tra nếu Session null thì redirect về trang Login Admin).
- [ ] Xây dựng `CustomersController`:
    - [ ] Giao diện danh sách (hiển thị Mã, Họ tên, Giới tính, Ngày sinh, SĐT, Email...).
    - [ ] Chức năng Thêm, Sửa, Xóa khách hàng.
- [ ] Xây dựng `ProductsController`:
    - [ ] Giao diện danh sách (hiển thị Mã, Tên SP, Giá bán, Giá vốn, Tồn kho, Trạng thái...).
    - [ ] Chức năng Thêm, Sửa, Xóa sản phẩm.

### Giai đoạn 3: Xây dựng trang User (Ngày 4)
- [ ] Xây dựng `HomeController` và `ProductController` (Không thuộc Area).
- [ ] Thiết kế Layout dùng chung cho User.
- [ ] Đổ dữ liệu sản phẩm từ Database ra màn hình trang chủ.
- [ ] Chức năng xem chi tiết sản phẩm.
- [ ] Xây dựng tính năng Giỏ hàng (Cart) (Có thể tiếp tục dùng Session để lưu giỏ hàng).
- [ ] Chức năng Checkout (Lưu Order vào Database).

### Giai đoạn 4: Hoàn thiện và Kiểm thử (Ngày 5)
- [ ] Kiểm tra lỗi bảo mật (Đảm bảo User không thể truy cập URL `/admin/...`).
- [ ] Chuẩn hóa UI/UX, thêm thông báo (Toast/SweetAlert) khi Thêm/Sửa/Xóa thành công.
- [ ] Kiểm tra tính toàn vẹn của dữ liệu (Ràng buộc, Validate form).