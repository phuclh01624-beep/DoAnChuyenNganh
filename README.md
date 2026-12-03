# TIME CARD DATABASE – CASE STUDY 3: NEW PROJECT LTD

## 1. Giới thiệu

Đây là đồ án môn học **Phân tích – Thiết kế Cơ sở dữ liệu**, thực hiện tại Trường Đại học Hoa Sen.

Đề tài xây dựng cơ sở dữ liệu **TimeCard** cho công ty New Project Ltd, nhằm quản lý thông tin khách hàng, nhân viên, dự án, thời gian làm việc, chi phí phát sinh và thanh toán.

## 2. Công nghệ sử dụng

- **Database Management System:** Microsoft SQL Server
- **Query Language:** T-SQL
- **Database Tool:** SQL Server Management Studio (SSMS)

## 3. Cấu trúc dự án

```text
TimeCard-Database/
│
├── SQL_TimeCard_Nhom9.sql
│   └── Mã SQL tạo và thao tác với cơ sở dữ liệu
│
└── Project_TimeCard.docx
    └── Báo cáo đồ án cơ sở dữ liệu
```

## 4. Chức năng và nội dung

Cơ sở dữ liệu TimeCard gồm 10 bảng:

- CLIENTS
- EMPLOYEES
- PROJECTS
- TIMECARDS
- TIMECARDHOURS
- WORKCODES
- TIMECARDEXPENSES
- EXPENSECODES
- PAYMENTS
- PAYMENTMETHODS

Các nội dung được triển khai:

- Thiết kế cơ sở dữ liệu và mô hình quan hệ.
- Tạo bảng, thiết lập khóa chính và khóa ngoại.
- Thêm dữ liệu mẫu.
- Thực hiện các truy vấn SQL đơn giản và tổng hợp.
- Xây dựng Trigger, Stored Procedure và Function.
- Mã hóa dữ liệu.
- Tạo Role, User và phân quyền.
- Thực hiện sao lưu cơ sở dữ liệu (Backup).

## 5. Hướng dẫn sử dụng

**Bước 1:** Cài đặt Microsoft SQL Server và SQL Server Management Studio (SSMS).

**Bước 2:** Mở file `SQL_TimeCard_Nhom9.sql` bằng SSMS.

**Bước 3:** Kiểm tra và điều chỉnh đường dẫn lưu file dữ liệu `.mdf` và `.ldf` trong câu lệnh `CREATE DATABASE` cho phù hợp với máy tính.

**Bước 4:** Chọn **Execute** để chạy toàn bộ script.

**Bước 5:** Kiểm tra cơ sở dữ liệu `TimeCard` trong SQL Server Object Explorer.

**Lưu ý:** Script có lệnh xóa cơ sở dữ liệu `TimeCard` nếu đã tồn tại trước khi tạo lại. Hãy sao lưu dữ liệu cần thiết trước khi chạy.

## 6. Thành viên thực hiện

| MSSV | Họ và tên |
|---|---|
| 22302267 | Trầm Bảo Nhi |
| 22301624 | Lại Hoàng Phúc |
| 22301640 | Võ Trần Tiến Phát |

**Giảng viên hướng dẫn:** Đặng Thanh Linh Phú

**Trường:** Đại học Hoa Sen – Khoa Công nghệ Thông tin

**Thời gian thực hiện:** 07/2025
