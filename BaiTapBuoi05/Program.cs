public class Program
{
    public static void Main(string[] args)
    {


        List<int> numbers = new List<int>() { 20, 81, 97, 63, 72, 11, 20, 15, 33, 15, 41, 20 };

        int tong = 0;
        for (int i = 0; i < numbers.Count; i++)
        {
            tong += numbers[i];
        }

        Console.WriteLine($@"Tổng {tong}");


        int dem = 0;
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] > 30)
            {
                dem++;
            }
        }

        Console.WriteLine($@"Số phần từ nhỏ hơn 30 : {dem}");


        Console.WriteLine($@"Số lớn nhất trong danh sách : {numbers.Max()}");


        var oddNumbers = numbers.Where(n => n % 2 != 0);

        if (oddNumbers.Any())
        {
            double average = oddNumbers.Average();
            Console.WriteLine($"Trung bình cộng của các số lẻ là: {average}");
        }
        else
        {
            Console.WriteLine("Không có số lẻ nào trong danh sách.");
        }


        foreach (var num in numbers)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine($@"Các số chẵn trong danh sách : {num}");
            }
        }

        var twentyCount = numbers.FirstOrDefault(x => x == 20);
        Console.WriteLine($@"Số 20 xuất hiện lần đầu tiên ở vị trí : {numbers.IndexOf(twentyCount)}");


        int CountOf15 = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] == 15)
            {
                CountOf15++;
            }
        }
        Console.WriteLine($@"Số lượng phần tử bằng 15 là : {CountOf15}");

        int total40 = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] < 40)
            {
                total40 += numbers[i];
            }
        }
        Console.WriteLine($@"Tổng của các số nhỏ hơn 40 : {total40}");


        int countChiaHet5 = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] % 5 == 0)
            {
                countChiaHet5++;
            }
        }

        Console.WriteLine($@"Số phần tử chia hết cho 5 : {countChiaHet5}");


        List<int> nhoHon50 = new List<int>();

        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] < 50)
            {
                nhoHon50.Add(numbers[i]);
            }
        }

        Console.WriteLine($@"Các số nhỏ hơn 50: {string.Join(", ", nhoHon50)}");


        // List<string> isString = new List<string>() { "apple", "banana", "orange", "kiwi", "mango", "pineapple", "grape", "melon" };

        // Console.WriteLine(isString.Count);

        // foreach (string item in isString)
        // {
        //     if (item.Length > 5)
        //     {
        //         Console.WriteLine(item);
        //     }
        // }

        // string longgest = "";

        // foreach (string item in isString)
        // {
        //     if (item.Length > longgest.Length)
        //     {
        //         longgest = item;
        //     }
        // }

        // Console.WriteLine($@"Từ dài nhất là : {longgest}");



        // foreach (string item in isString)
        // {
        //     if (item.Contains('a'))
        //     {
        //         Console.WriteLine($@"Những từ có ký tự a :{item} ");
        //     }
        // }


        // foreach (string item in isString)
        // {
        //     if (item.StartsWith('m'))
        //     {
        //         Console.WriteLine($@"Những từ bắt đầu bằng ký tự m : {item}");
        //     }
        // }

        // int count = 0;

        // foreach (string item in isString)
        // {
        //     if (item.Length < 6)
        //     {
        //         count++;
        //     }
        // }
        // Console.WriteLine($@"Số chuỗi có độ dài nhỏ hơn 6 ký tự là : {count}");



        // string daiNhat = "";
        // string daiNhi = "";

        // foreach (string item in isString)
        // {
        //     if (item.Length > daiNhat.Length)
        //     {
        //         daiNhat = item;
        //     }
        //     else if (item.Length > daiNhi.Length && item != daiNhat)
        //     {
        //         daiNhi = item;
        //     }

        // }

        // Console.WriteLine($@"Dài nhất : {daiNhat}");
        // Console.WriteLine($@"Dài nhì : {daiNhi}");




        // isString.Sort();
        // Console.WriteLine($@"Danh sách sau khi sắp xếp :");

        // foreach (string item in isString)
        // {
        //     Console.WriteLine(item);
        // }


        // foreach (string item in isString)
        // {

        //     Console.WriteLine($@"In hoa :{item.ToUpper()}");
        // }


        // for (int i = 0; i < isString.Count; i++)
        // {
        //     if (isString[i] == "banana")
        //     {
        //         isString[i] = "pear";
        //     }
        // }

        // foreach (string item in isString)
        // {
        //     Console.WriteLine(item);
        // }




    }
}