namespace Lab01_03;

public class Person
{
    public string MaSo { get; set; }
    public string HoTen { get; set; }
    public string Khoa { get; set; }

    public Person(string maSo, string hoTen, string khoa)
    {
        MaSo = maSo;
        HoTen = hoTen;
        Khoa = khoa;
    }
}

public class Student : Person
{
    public double DiemTB { get; set; }
    public string? SoDienThoai { get; set; }

    public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
        : base(maSo, hoTen, khoa)
    {
        DiemTB = diemTB;
        SoDienThoai = soDienThoai;
    }

    public override string ToString() =>
        $"Mã số: {MaSo} | Họ tên: {HoTen} | Khoa: {Khoa} | Điểm TB: {DiemTB:F2} | SĐT: {SoDienThoai ?? "(chưa có)"}";
}

public class Teacher : Person
{
    public string ChuyenMon { get; set; }

    public Teacher(string maSo, string hoTen, string khoa, string chuyenMon)
        : base(maSo, hoTen, khoa)
    {
        ChuyenMon = chuyenMon;
    }

    public override string ToString() =>
        $"Mã số: {MaSo} | Họ tên: {HoTen} | Khoa: {Khoa} | Chuyên môn: {ChuyenMon}";
}