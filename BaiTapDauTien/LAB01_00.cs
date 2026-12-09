using System;

//Nhập Tiếng Việt
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

//Kiểm Tra Nhập Số Nguyên
int NhapSN(string loiNhap)
{
    while (true)
    {
        Console.Write(loiNhap);
        string? input = Console.ReadLine();
        //Trả Về Nếu Hợp Lệ
        if (int.TryParse(input, out int NhapSo))
        {
            return NhapSo;
        }
        Console.WriteLine("Không Phải Số Nguyên Hợp Lệ.");
    }
}

//Nhập ABC số nguyên
int aSN = NhapSN("Nhập Số Nguyên Thứ Nhất, A: ");
int bSN = NhapSN("Nhập Số Nguyên Thứ Hai, B: ");
int cSN = NhapSN("Nhập Số Nguyên Thứ Ba, C: ");

//Tính Tổng 3 số Nguyên
int SUM = aSN + bSN + cSN;
//Trung bình cộng
double AVG = SUM / 3.0;
//Tìm số lớn nhất
int MAX = aSN;
if (bSN > MAX)
{
    MAX = bSN;
}
if (cSN > MAX)
{
    MAX = cSN;
}
//Tìm số nhỏ nhất
int min = aSN;
if (bSN < min)
{
    min = bSN;
}
if (cSN < min)
{
    min = cSN;
}
//Xuất Kết Quả
Console.WriteLine($"Tổng 3 số: {SUM}");
Console.WriteLine($"Trung bình cộng: {AVG:2f}");
Console.WriteLine($"Giá trị lớn nhất: {MAX}");
Console.WriteLine($"Giá trị nhỏ nhất: {min}");