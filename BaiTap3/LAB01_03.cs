// Program.cs
using System.Globalization;
using Lab01_03;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

List<Person> danhSach = new();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa CNTT");
    Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua Lap trinh");
    Console.WriteLine("8. Xuat sinh vien diem cao nhat thuoc khoa CNTT");
    Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    switch (Console.ReadLine())
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSach(danhSach.OfType<Student>(), "DANH SACH SINH VIEN"); break;
        case "4": XuatDanhSach(danhSach.OfType<Teacher>(), "DANH SACH GIAO VIEN"); break;
        case "5": DemSoLuong(); break;
        case "6":
            XuatDanhSach(
                danhSach.OfType<Student>()
                    .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase)),
                "SINH VIEN KHOA CNTT");
            break;
        case "7":
            XuatDanhSach(
                danhSach.OfType<Teacher>()
                    .Where(x => x.ChuyenMon.Contains("Lập trình", StringComparison.OrdinalIgnoreCase)),
                "GIAO VIEN CHUYEN MON LAP TRINH");
            break;
        case "8": XuatSinhVienDiemCaoNhatCNTT(); break;
        case "9": ThongKeXepLoai(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey(true);
        Console.Clear();
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");

    string maSo = NhapChuoi("Ma so: ");
    if (danhSach.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine("Ma so da ton tai!");
        return;
    }

    string hoTen = NhapChuoi("Ho ten: ");
    string khoa = NhapChuoi("Khoa: ");
    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

    Console.Write("So dien thoai (co the bo trong): ");
    string? sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput.Trim();

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them sinh vien thanh cong!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIAO VIEN ---");

    string maSo = NhapChuoi("Ma so: ");
    if (danhSach.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine("Ma so da ton tai!");
        return;
    }

    string hoTen = NhapChuoi("Ho ten: ");
    string khoa = NhapChuoi("Khoa: ");
    string chuyenMon = NhapChuoi("Chuyen mon: ");

    danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("=> Them giao vien thanh cong!");
}

void DemSoLuong()
{
    Console.WriteLine($"Tong so sinh vien: {danhSach.OfType<Student>().Count()}");
    Console.WriteLine($"Tong so giao vien: {danhSach.OfType<Teacher>().Count()}");
}

void XuatDanhSach<T>(IEnumerable<T> ketQua, string tieuDe)
{
    Console.WriteLine($"\n--- {tieuDe} ---");
    var items = ketQua.ToList();

    if (items.Count == 0)
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }

    foreach (var item in items)
        Console.WriteLine(item);
}

void XuatSinhVienDiemCaoNhatCNTT()
{
    var sinhVienCNTT = danhSach.OfType<Student>()
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
        .ToList();

    Console.WriteLine("\n--- SINH VIEN CNTT CO DIEM CAO NHAT ---");

    if (sinhVienCNTT.Count == 0)
    {
        Console.WriteLine("Khong co sinh vien khoa CNTT.");
        return;
    }

    double diemCaoNhat = sinhVienCNTT.Max(x => x.DiemTB);
    XuatDanhSach(
        sinhVienCNTT.Where(x => x.DiemTB == diemCaoNhat),
        "KET QUA");
}

void ThongKeXepLoai()
{
    Console.WriteLine("\n--- THONG KE XEP LOAI ---");
    var sinhVien = danhSach.OfType<Student>().ToList();

    if (sinhVien.Count == 0)
    {
        Console.WriteLine("(Chua co sinh vien)");
        return;
    }

    foreach (var nhom in sinhVien.GroupBy(x => XepLoai(x.DiemTB)))
        Console.WriteLine($"{nhom.Key}: {nhom.Count()} sinh vien");
}

string XepLoai(double diemTB) => diemTB switch
{
    >= 9.0 => "Xuất sắc",
    >= 8.0 => "Giỏi",
    >= 6.5 => "Khá",
    >= 5.0 => "Trung bình",
    _ => "Yếu"
};

string NhapChuoi(string loiNhap)
{
    while (true)
    {
        Console.Write(loiNhap);
        string? value = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(value))
            return value.Trim();

        Console.WriteLine("Thong tin khong duoc de trong.");
    }
}

double NhapSoThuc(string loiNhap, double min, double max)
{
    while (true)
    {
        Console.Write(loiNhap);
        string? input = Console.ReadLine();

        if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double diem)
            && double.IsFinite(diem)
            && diem >= min
            && diem <= max)
        {
            return diem;
        }

        Console.WriteLine($"Vui long nhap so tu {min} den {max}.");
    }
}