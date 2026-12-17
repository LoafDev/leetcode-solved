public class Solution
{
    public bool IsPalindrome(int x)
    {
        string stringX = x.ToString();
        (int start, int end) = (0, stringX.Length - 1);

        while (start <= end)
        {
            if (stringX[start] != stringX[end])
            {
                return false;
            }

            start++;
            end--;
        }

        return true;
    }
}

public class Program
{
    public static void Main()
    {
        Solution solution = new();
        bool isPalindrome = solution.IsPalindrome(-121);
        Console.WriteLine(isPalindrome);
    }
}
