using System;

//Nhập Tiếng Việt
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Chương Trình Đoán Số ===");

//Phát Sinh Số Ngẫu Nhiên
int targetNumber = 123;
string targetString = targetNumber.ToString();

//Khai Báo Biến
int attempt = 1;
const int MAX_GUESS = 7;
string? guess;
string feedback = "";

//Vòng Lặp Đoán Số
while (feedback != "+++" && attempt <= MAX_GUESS)
{
    Console.Write($"Lần Đoán Thứ {attempt}: ");
    guess = Console.ReadLine();

    //Kiểm Tra Số Nhập Hợp Lệ
    if (guess == null || guess.Length != 3 ||
        !int.TryParse(guess, out int soDoan) ||
        soDoan < 100 || soDoan > 999)
    {
        Console.WriteLine("Vui Lòng Nhập Số Từ 100 Đến 999.");
        continue;
    }

    //Phản Hồi Của Máy Tính
    feedback = GetFeedback(targetString, guess);
    Console.WriteLine($"Phản Hồi Của Máy Tính: {feedback}");

    attempt++;
}

//Kiểm Tra Thắng Thua
if (feedback == "+++")
{
    Console.WriteLine($"Bạn Đã Chiến Thắng Sau {attempt - 1} Lần Đoán.");
}
else
{
    Console.WriteLine($"Bạn Đã Thua. Số Cần Đoán Là: {targetNumber}");
}

Console.WriteLine("Nhấn Phím Bất Kỳ Để Thoát...");
Console.ReadKey();

//Hàm GetFeedback
static string GetFeedback(string target, string guess)
{
    string feedback = "";

    for (int i = 0; i < target.Length; i++)
    {
        //Đúng Số Và Đúng Vị Trí
        if (target[i] == guess[i])
        {
            feedback += "+";
        }
        //Đúng Số Nhưng Sai Vị Trí
        else if (target.Contains(guess[i].ToString()))
        {
            feedback += "?";
        }
    }

    return feedback;
}