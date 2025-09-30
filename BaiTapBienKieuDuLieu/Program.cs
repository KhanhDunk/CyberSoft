#region Bài tập tính chỉ số BMI
Console.WriteLine($@"Mời bạn nhập cân nặng (kg): ");
double weight = double.Parse(Console.ReadLine());

Console.WriteLine($@"Mời bạn nhập chiều cao (m): ");
double height = double.Parse(Console.ReadLine());

double bmi = weight / (height * height);
Console.WriteLine($@"Chỉ số BMI của bạn là: {bmi}");

Console.ReadLine();
#endregion