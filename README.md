# 🛒 TechStore - E-commerce Web Application

Hệ thống thương mại điện tử chuyên kinh doanh các sản phẩm công nghệ (Điện thoại, Laptop, Phụ kiện), được xây dựng trên nền tảng **ASP.NET MVC 5**. Dự án tập trung vào trải nghiệm mua sắm của khách hàng cùng với hệ thống quản trị (Admin/ERP) mạnh mẽ với các tính năng quản lý kho, tài chính và marketing.

![TechStore Banner](WebApplication3/Content/Uploads/desk_title_banner_gvgs_png_fa878e3e02-removebg-preview.png)

## 🚀 Tính năng nổi bật (Key Features)

### 👤 Phía Khách hàng (Client Side)
* **Mua sắm thông minh:** Tìm kiếm, lọc sản phẩm, xem chi tiết, đánh giá và bình luận.
* **Giỏ hàng & Thanh toán:** Quản lý giỏ hàng (Ajax), tích hợp cổng thanh toán **VNPay**.
* **Flash Sale:** Hiển thị các sản phẩm giảm giá theo khung giờ đếm ngược.
* **Tra cứu đơn hàng (Order Tracking):** Kiểm tra trạng thái đơn hàng không cần đăng nhập.
* **Live Chat:** Chat trực tuyến với nhân viên hỗ trợ (sử dụng **SignalR**).
* **Tài khoản:** Đăng nhập, đăng ký, quản lý lịch sử đơn hàng, sản phẩm yêu thích.

### 🛠 Phía Quản trị (Admin Area)
* **Dashboard:** Biểu đồ thống kê doanh thu, đơn hàng mới, sản phẩm bán chạy.
* **Quản lý Sản phẩm:** CRUD sản phẩm, quản lý ảnh, danh mục, hãng sản xuất.
* **Quản lý Kho hàng (Inventory):**
    * Tạo phiếu nhập kho (`Import Tickets`).
    * Quản lý nhà cung cấp.
* **Quản lý Tài chính:**
    * Quản lý phiếu thu/chi (`Expense/Income`).
    * Báo cáo tài chính (Lợi nhuận gộp, Doanh thu thuần).
* **Marketing:**
    * Quản lý Mã giảm giá (Vouchers).
    * Thiết lập các đợt Flash Sale.
    * Gửi Email Newsletter.

## 🛠 Công nghệ sử dụng (Tech Stack)

| Category | Technologies |
|----------|--------------|
| **Language** | C# |
| **Framework** | ASP.NET MVC 5 (.NET Framework) |
| **ORM** | Entity Framework 6 (Code First) |
| **Database** | SQL Server |
| **Frontend** | Razor View, HTML5, CSS3, Bootstrap 4, jQuery |
| **Real-time** | SignalR (cho tính năng Chat) |
| **Payment** | VNPay SDK |
| **Tools** | Visual Studio 2022, SQL Server Management Studio |

## ⚙️ Cài đặt & Chạy dự án (Installation)

Để chạy dự án này trên máy cục bộ, vui lòng làm theo các bước sau:

1.  **Clone repository:**
    ```bash
    git clone [https://github.com/thinht7113/store-mvc.git](https://github.com/thinht7113/store-mvc.git)
    ```
2.  **Mở dự án:**
    * Khởi động Visual Studio (khuyên dùng bản 2019 hoặc 2022).
    * Mở file solution `WebApplication3.sln`.
3.  **Cấu hình Database:**
    * Mở file `Web.config` trong thư mục `WebApplication3`.
    * Tìm chuỗi kết nối `DefaultConnection` và chỉnh sửa `Data Source` phù hợp với tên SQL Server của bạn.
4.  **Restore Packages & Update Database:**
    * Vào menu `Tools` -> `NuGet Package Manager` -> `Package Manager Console`.
    * Chạy lệnh để cài đặt các thư viện thiếu:
        ```powershell
        Update-Package -Reinstall
        ```
    * Chạy lệnh để tạo Database từ Code:
        ```powershell
        Update-Database
        ```
5.  **Chạy ứng dụng:**
    * Nhấn `F5` hoặc nút `IIS Express` để khởi chạy.
    * Tài khoản Admin mặc định (nếu có trong Seed data) hoặc bạn có thể đăng ký tài khoản mới và set quyền trong Database.

## 📸 Hình ảnh demo (Screenshots)
<img width="1864" height="889" alt="image" src="https://github.com/user-attachments/assets/9f312602-1874-4699-a899-296cfd91d68e" />


## 📞 Liên hệ

* **Tác giả:** Hoàng Đức Thịnh
* **Email:** thinht7113@gmail.com
* **Website:** [ducthinhdev.id.vn](https://ducthinhdev.id.vn)
