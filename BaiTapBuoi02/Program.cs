
#region Bài 01 
// Console.WriteLine($@"Vui lòng nhập nhiệt độ");

// int c = int.Parse(Console.ReadLine());

// if (c > 0)
// {
//     Console.WriteLine($@"Trời ấm");
// }
// else if (c < 0)
// {
//     Console.WriteLine($@"Trời lạnh");
// }
// else if (c == 0)
// {
//     Console.WriteLine($@"Trời rất lạnh đúng 0 độ");
// }

// string message = c switch
// {
//     > 0 => "Trời ấm",
//     < 0 => "Trời lạnh",
//     0 => "Trời rất lạnh đúng 0 độ",
// };

// Console.WriteLine($@"Nhiệt độ là: {message}");
#endregion

#region Bài 02
// Console.WriteLine($@"Vui lòng nhập số tiền lương của bạn: ");
// double money = double.Parse(Console.ReadLine());


// if (money <= 5000000)
// {
//     Console.WriteLine($@"Miễn thuế");
// }
// else if (money > 5000000 && money <= 10000000)
// {
//     Console.WriteLine($@"Thuế 10%");
//     double tax = money * 0.1;
//     Console.WriteLine($@"Số tiền thuế là: {tax}");
// }
// else if (money > 10000000)
// {
//     Console.WriteLine($@"Thuế 20%");
//     double tax = money * 0.2;
//     Console.WriteLine($@"Số tiền thuế là: {tax}");
// }

// string message = money switch
// {
//     <= 5_000_000 => "Miễn thuế",
//     > 5_000_000 and <= 10_000_000 => $"Thuế 10%, Số tiền thuế là: {money * 0.1}",
//     > 10_000_000 => $"Thuế 20%, Số tiền thuế là: {money * 0.2}",
// };
// Console.WriteLine($@"Tiền thuế của bạn là: {message}");
#endregion

#region Bài 03
// Console.WriteLine($@"Vui lòng nhập số tháng:");
// int month = Convert.ToInt32(Console.ReadLine());

// if (month == 1 || month == 2 || month == 3)
// {
//     Console.WriteLine($@"Mùa xuân");
// }
// if(month == 4 || month == 5 || month == 6)
// {
//     Console.WriteLine($@"Mùa hạ");
// }
// if (month == 7 || month == 8 || month == 9)
// {
//     Console.WriteLine($@"Mùa thu");
// }
// if (month == 10 || month == 11 || month == 12)
// {
//     Console.WriteLine($@"Mùa đông");
// }
// string mess = month switch
// {
//     1 or 2 or 3 => "Mùa xuân",
//     4 or 5 or 6 => "Mùa hạ",
//     7 or 8 or 9 => "Mùa thu",
//     10 or 11 or 12 => "Mùa đông",
//     _ => "Không phải tháng trong năm"
// };
// Console.WriteLine($@"Mùa : {mess}");

#endregion

#region Bài 04
// Console.WriteLine($@"Vui lòng nhập độ tuổi của bạn:");

// int age = int.Parse(Console.ReadLine());

// if (age < 18)
// {
//     Console.WriteLine($@"Chưa đủ tuổi tham gia NVQS");
// }
// else if (age > 18 && age < 27)
// {
//     Console.WriteLine($@"Đủ tuổi tham gia NVQS");
// }
// else if (age >= 27)
// {
//     Console.WriteLine($@"Hết tuổi tham gia NVQS");
// }

// string message = age switch
// {
//     < 18 => "Chưa đủ tuổi tham gia NVQS",
//     >= 18 and < 27 => "Đủ tuổi tham gia NVQS",
//     > 27 => "Hết tuổi tham gia NVQS",
//     _ => "Hết tuổi tham gia NVQS"
// };
// Console.WriteLine(message);
// Console.WriteLine($@"Tuổi của bạn là: {age}");
#endregion

#region Bài 05
// Console.WriteLine($@"Vui lòng nhập số:");

//     int number = int.Parse(Console.ReadLine());

//     bool isPrime;

// if (number < 2)
// {
//     isPrime = false;
//     Console.WriteLine($@"Không phải số nguyên tố");
// }
// else if (number == 2)
// {
//     isPrime = true;
//     Console.WriteLine($@"Là số nguyên tố");
// }
// else if (number % 2 == 0)
// {
//     isPrime = false;
//     Console.WriteLine($@"Không phải số nguyên tố");
// }
// else
// {
//     isPrime = true;
//     for (int i = 3; i <= Math.Sqrt(number); i += 2)
//     {
//         if (number % i == 0)
//         {
//             isPrime = false;
//             break;
//         }
//     }

//     if (isPrime)
//     {
//         Console.WriteLine($@"Là số nguyên tố");
//     }
//     else
//     {
//         Console.WriteLine($@"Không phải số nguyên tố");
//     }
// }
#endregion

#region Bài 06
// Console.WriteLine($@"Vui lòng nhập số điện tiêu thụ trong tháng :");
// double tiendien = double.Parse(Console.ReadLine());

// string mess = tiendien switch
// {
//     < 100 => $"Tiền điện củ bạn là :{tiendien * 1_500}",
//     >= 100 and < 200 => $"Tiền điện của bạn là :{tiendien * 2_000}",
//     >= 200 => $"Tiền điện của bạn là :{tiendien * 2_500}",
//     _ => "Không hợp lệ"
// };

// Console.WriteLine($@"{mess}");
#endregion

#region Bài 07
// Console.WriteLine($@"Mời bạn nhập hạng vé :");

// string hangve = Console.ReadLine().Trim();

// string mess = hangve switch
// {
//     "Standard" => "Ghế ngồi thường, không có đồ uống ",
//     "Premium" => "Ghế ngồi thoải mái , đồ uống miễn phí",
//     "VIP" => "Ghế ngồi hạng sang , có đồ uống và bỏng ngô miễn phí"
// };

// Console.WriteLine($@"{mess}");


// if (hangve == "Standard")
// {
//     Console.WriteLine($@"Ghế ngồi thường, không có đồ uống ");
// }
// else if (hangve == "Premium")
// {
//     Console.WriteLine($@"Ghế ngồi thoải mái , đồ uống miễn phí");
// }
// else if (hangve == "VIP")
// {
//     Console.WriteLine($@"Ghế ngồi hạng sang , có đồ uống và bỏng ngô miễn phí");
// }
// else
// {
//     Console.WriteLine($@"Hạng vé không hợp lệ");
// }
#endregion

#region Bài 08
// Console.WriteLine($@"Mời bạn nhập số km đã đi :");

// double km = double.Parse(Console.ReadLine());

// string mess = km switch
// {
//      1 => $"Số tiền bạn phải trả là : {km * 10_000}",
//     > 2 and <= 5 => $"Số tiền bạn phải trả là : {km * 8_000}",
//     > 6 => $"Số tiền bạn phải trả là : {km * 6_000}"
// };
// Console.WriteLine($@"{mess}");
#endregion

#region Bài 09 
//     Console.WriteLine($@"Mời bạn nhập ký tự :");

//    char kyTu = Console.ReadLine().Trim().ToLower()[0];

//     string mess = kyTu switch
//     {
//         'a' or 'e' or 'i' or 'o' or 'u' => "Ký tự bạn nhập là nguyên âm",
//         _ => "Ký tự bạn nhập là phụ âm"
//     };

//     Console.WriteLine($@"{mess}");
#endregion

#region Bài 10
// Console.WriteLine($@"Mời bạn nhập hạng vé :");

// string hangve = Console.ReadLine().Trim();

// string mess = hangve switch
// {
//     "Economy" => "Ghế thường",
//     "Bussiness" => "Ghế rộng",
//     "First class" => "Ghế sang trọng",
//     _ => "Hạng vé không hợp lệ"
// };
// Console.WriteLine($@"{mess}");
#endregion

Console.ReadKey();