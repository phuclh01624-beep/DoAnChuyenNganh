\# ĐỒ ÁN CHUYÊN NGÀNH – QUẢN LÝ QUÁN ĂN



\## 1. Giới thiệu



\*\*Quản Lý Quán Ăn\*\* là dự án được xây dựng nhằm hỗ trợ quản lý hoạt động kinh doanh của một quán ăn thông qua ứng dụng web.



Dự án được phát triển bằng ASP.NET Core MVC, sử dụng C# và Microsoft SQL Server để lưu trữ, quản lý dữ liệu.



\## 2. Công nghệ sử dụng



\- \*\*Backend:\*\* C#, ASP.NET Core MVC

\- \*\*Frontend:\*\* HTML, CSS, JavaScript

\- \*\*Database:\*\* Microsoft SQL Server

\- \*\*IDE:\*\* Visual Studio

\- \*\*Version Control:\*\* Git và GitHub



\## 3. Cấu trúc thư mục



```text

DoAnChuyenNganh/

│

├── database/

│   └── QuanLyQuanAn.bak

│

├── image/

│

├── QuanLyQuanAn/

│   ├── QuanLyQuanAn/

│   │   ├── Controllers/

│   │   ├── Models/

│   │   ├── Views/

│   │   ├── wwwroot/

│   │   └── appsettings.json

│   │

│   ├── QuanLyQuanAn.slnx

│   └── ...

│

├── UseCase-ER.mdj

├── .gitignore

└── README.md

```



\## 4. Yêu cầu cài đặt



Trước khi chạy dự án, cần chuẩn bị:



\- Windows

\- Visual Studio (có hỗ trợ ASP.NET Core)

\- .NET SDK tương thích với phiên bản dự án

\- Microsoft SQL Server

\- SQL Server Management Studio (SSMS)



\## 5. Hướng dẫn cài đặt và chạy dự án



\### Bước 1: Clone source code



Mở Terminal hoặc PowerShell và chạy:



```bash

git clone https://github.com/phuclh01624-beep/DoAnChuyenNganh.git

```



\### Bước 2: Khôi phục Database



1\. Mở SQL Server Management Studio (SSMS).

2\. Kết nối đến SQL Server trên máy tính.

3\. Nhấn chuột phải vào \*\*Databases\*\*.

4\. Chọn \*\*Restore Database...\*\*.

5\. Chọn nguồn \*\*Device\*\*.

6\. Chọn file backup tại:



```text

database/QuanLyQuanAn.bak

```



7\. Đặt tên database là:



```text

QuanLyQuanAn

```



8\. Nhấn \*\*OK\*\* để khôi phục dữ liệu.



\### Bước 3: Cấu hình kết nối Database



Mở file `appsettings.json` trong thư mục project và kiểm tra cấu hình `ConnectionStrings`.



Ví dụ:



```json

{

&#x20; "ConnectionStrings": {

&#x20;   "DefaultConnection": "Server=YOUR\_SERVER\_NAME;Database=QuanLyQuanAn;Trusted\_Connection=True;TrustServerCertificate=True;"

&#x20; }

}

```



Thay `YOUR\_SERVER\_NAME` bằng tên SQL Server instance trên máy tính của bạn.



\### Bước 4: Chạy dự án



1\. Mở file `QuanLyQuanAn.slnx` bằng Visual Studio.

2\. Chờ Visual Studio tải và khôi phục các NuGet packages.

3\. Chọn project `QuanLyQuanAn` làm Startup Project nếu cần.

4\. Nhấn \*\*F5\*\* hoặc \*\*Ctrl + F5\*\* để chạy ứng dụng.



\## 6. Database



File backup database được lưu tại:



```text

database/QuanLyQuanAn.bak

```



Người dùng có thể sử dụng file này để khôi phục cơ sở dữ liệu khi cài đặt dự án trên máy tính khác.



\## 7. Tác giả



\*\*Đồ án chuyên ngành – Quản Lý Quán Ăn\*\*



GitHub: https://github.com/phuclh01624-beep/DoAnChuyenNganh

