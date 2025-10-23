
using System.Runtime.InteropServices;

public class Program
{
    public static void Main(string[] args)
    {
        /// Bài 6
        // Console.WriteLine($@"Mời bạn nhập ký tự :");
        // string s = Console.ReadLine();

        // Method m = new Method();

        // Console.WriteLine(m.LongWord(s)); 


        /// Bài 7
        // string s = "he@llo! worl#d";

        // Method m = new Method();
        // Console.WriteLine(m.RemoveSpecialCharacters(s));


         string s = "abc123 def45 ghi6789 xyz";
        
        Method m = new Method();
        Console.WriteLine(m.LongestWordWithDigit(s));
    }
}