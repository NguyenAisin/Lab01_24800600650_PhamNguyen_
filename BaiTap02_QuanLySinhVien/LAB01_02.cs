using BaiTap2;

//Nhập Tiếng Việt
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

//Lập Danh Sách
Console.OutputEncoding = System.Text.Encoding.UTF8;
List<Student> danhSach = new List<Student>();
bool tiepTuc = true;
while (tiepTuc)
{
    Console.WriteLine("===== QUAN LY SINH VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Xuat danh sach sinh vien");
    Console.WriteLine("3. Tim kiem theo ho ten (gan dung)");
    Console.WriteLine("4. Loc theo khoa");
    Console.WriteLine("5. Sap xep theo diem trung binh (giam dan)");
    Console.WriteLine("6. Thong ke theo khoa");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");
    string? luaChon = Console.ReadLine();
    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": XuatDanhSach(danhSach); break;
        case "3": TimKiemTheoHoTen(); break;
        case "4": LocTheoKhoa(); break;
        case "5": SapXepTheoDiemTB(); break;
        case "6": ThongKeTheoKhoa(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }
    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey();
    }
}
//Chức Năng 1. Thêm Sinh Viên
void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");

    Console.Write("Ma so: ");
    string maSo = Console.ReadLine();

    Console.Write("Ho ten: ");
    string hoTen = Console.ReadLine();

    Console.Write("Khoa: ");
    string khoa = Console.ReadLine();

    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

    Console.Write("So dien thoai (co the bo trong): ");
    string sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null :
sdtInput;

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them thanh cong!");
}
//Kiểm Tra Nhập Số Thực
double NhapSoThuc(string loiNhap, int min, int max)
{
    while (true)
    {
        Console.Write(loiNhap);
        string? input = Console.ReadLine();

        //Trả Về Nếu Hợp Lệ
        if (double.TryParse(input, out double NhapSo)
            && NhapSo >= min && NhapSo <= max)
        {
            return NhapSo;
        }

        Console.WriteLine($"Vui Lòng Nhập Số Từ {min} Đến {max}.");
    }
}
//Chức Năng 2. Xuất Danh Sách
void XuatDanhSach(IEnumerable<Student> DanhSach)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!DanhSach.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in DanhSach)
        Console.WriteLine(sv);
}
//Chức Năng 3. Tìm Kiếm Theo Họ Tên
void TimKiemTheoHoTen()
{
    Console.Write("\nNhap ten can tim: ");
    string tuKhoa = Console.ReadLine();

    var ketQua = danhSach.Where(x =>
        x.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
    XuatDanhSach(ketQua);
}
//Chức Năng 4. Lọc Theo Khoa
void LocTheoKhoa()
{
    Console.Write("\nNhập Khoa Cần Lọc: ");
    string khoa = Console.ReadLine() ?? "";
    var ketQua = danhSach.Where(x =>
        x.Khoa.Equals(khoa, StringComparison.OrdinalIgnoreCase));
    XuatDanhSach(ketQua);
}
//Chức Năng 5. Sắp Xếp Theo Điểm TB
void SapXepTheoDiemTB()
{
    var ketQua = danhSach.OrderByDescending(x => x.DiemTB);
    XuatDanhSach(ketQua);
}
//Chức Năng 6. Thống Kê Theo Khoa
void ThongKeTheoKhoa()
{
    Console.WriteLine("\n--- THỐNG KÊ THEO KHOA ---");
    var ketQua = danhSach.GroupBy(x => x.Khoa);
    foreach (var khoa in ketQua)
    {
        Console.WriteLine($"Khoa: {khoa.Key}");
        Console.WriteLine($"Số Lượng Sinh Viên: {khoa.Count()}");
        Console.WriteLine($"Điểm Trung Bình: {khoa.Average(x => x.DiemTB):F2}");
    }
}