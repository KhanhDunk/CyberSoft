using System.Text;

public class Method
{
    // public string LongWord(string s)
    // {
    //     string[] words = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    //       if (words.Length == 0)
    //         return string.Empty;

    //     string longestWord =words[0];
    //     foreach (string word in words)
    //     {
    //         if (word.Length > longestWord.Length)
    //         {
    //             longestWord = word;
    //         }
    //     }

    //     return longestWord; 
    // }

    // public string RemoveSpecialCharacters(string s)
    // {
    //     StringBuilder result = new StringBuilder(); // Dùng để nối chuỗi hiệu quả hơn

    //     foreach (char c in s)
    //     {
    //         if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)) // kiểm tra ký tự có phải chữ cái hoặc số 
    //         {
    //             result.Append(c); // thỏa điều kiện add vào chuỗi 
    //         }
    //     }
    //     return result.ToString();
    // }


    public string LongestWordWithDigit (string s)
    {
         
        string[] words = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        string longestWord = "";
        
        foreach (string word in words)
        {
         
            bool hasDigit = false;
            foreach (char c in word)
            {
                if (char.IsDigit(c))
                {
                    hasDigit = true;
                    break;
                }
            }

          
            if (hasDigit && word.Length > longestWord.Length)
            {
                longestWord = word;
            }
        }

        return longestWord; 
    }
}

