using System.Text;

public class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(ReverseVowel("IceCreAm"));
    }
    public static string ReverseVowel(string s)
    {
        //IceCreAm
        char[] chars=s.ToCharArray();
        int left = 0;
        int right = s.Length - 1;
        while (left < right)
        {
            while (left < right && !IsVowel(s[left])) left++;
            while(left < right && !IsVowel(s[right])) right--;
            // Swap the vowels
            char temp=chars[left];
            chars[left]=chars[right];
            chars[right]=temp;
            left++;
            right--;
        }
        return new string(chars);
    }
    public static bool IsVowel(char c)
    {
        return "aeiouAEIOU".IndexOf(c) >= 0;
        //if(c =='a'|| c=='e' || c == 'i' || c == 'o' || c == 'u' || c == 'A' || c == 'E' || c == 'I' || c == 'O' || c == 'U')
        //{
        //    return true;
        //}
        //return false;
    }
}