# Organization Management Application

## Mô tả
Ứng dụng quản lý Organization được xây dựng bằng C# Windows Forms với SQLite database.

## Yêu cầu hệ thống
- .NET 6.0 SDK trở lên
- Visual Studio 2022 (khuyến nghị)

## Cấu trúc dự án

```
OrganizationManagement/
├── OrganizationManagement.sln          # Solution file
├── TestReport.md                        # Báo cáo kiểm thử
└── OrganizationManagement/
    ├── Program.cs                       # Entry point
    ├── OrganizationManagement.csproj    # Project file
    ├── Models/
    │   └── Organization.cs              # Model class
    ├── Data/
    │   ├── DatabaseHelper.cs            # Database initialization
    │   └── OrganizationRepository.cs    # Data access layer
    ├── Business/
    │   ├── OrganizationValidator.cs     # Validation logic
    │   ├── OrganizationService.cs       # Business logic
    │   └── ValidationResult.cs          # Validation result model
    ├── Forms/
    │   ├── FormOrganization.cs          # Main form
    │   ├── FormOrganization.Designer.cs
    │   ├── FormDirectorManagement.cs    # Director form
    │   └── FormDirectorManagement.Designer.cs
    └── Tests/
        ├── OrganizationTests.cs         # Test cases (18 tests)
        └── TestRunner.cs                # Test runner
```

## Hướng dẫn chạy ứng dụng

### Cách 1: Sử dụng Visual Studio
1. Mở file `OrganizationManagement.sln` bằng Visual Studio 2022
2. Build solution (Ctrl + Shift + B)
3. Run (F5)

### Cách 2: Sử dụng Command Line
```bash
cd OrganizationManagement/OrganizationManagement
dotnet restore
dotnet build
dotnet run
```

## Chức năng chính

### Form Organization
- **Organization Name (*)**: Bắt buộc, 3-255 ký tự, không được trùng
- **Address**: Tùy chọn
- **Phone**: Tùy chọn, chỉ chứa số, 9-12 ký tự
- **Email**: Tùy chọn, đúng định dạng email

### Các nút chức năng
- **Save**: Validate và lưu dữ liệu vào CSDL
- **Back**: Đóng form, quay lại màn hình trước
- **Director**: Mở form Director Management (chỉ enable sau khi Save thành công)

## Quy tắc validate

| Trường | Quy tắc |
|--------|---------|
| OrgName | Bắt buộc, 3-255 ký tự, không trùng (case-insensitive) |
| Email | Đúng định dạng email (nếu nhập) |
| Phone | Chỉ chứa số, 9-12 ký tự (nếu nhập) |

## Test Cases
Xem chi tiết trong file `TestReport.md`

## Database
Ứng dụng sử dụng SQLite, database file được tạo tự động: `OrganizationDB.db`

### Bảng ORGANIZATION
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| OrgID | INTEGER (PK, Auto) | Khóa chính |
| OrgName | VARCHAR(255) | Tên organization (unique) |
| Address | VARCHAR(255) | Địa chỉ |
| Phone | VARCHAR(20) | Số điện thoại |
| Email | VARCHAR(100) | Email |
| CreatedDate | DATETIME | Ngày tạo |
