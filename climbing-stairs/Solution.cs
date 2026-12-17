public class Solution
{
    public int ClimbStairs(int n)
    {
        if (n <= 2)
            return n;        

        int[] dP = new int[n + 1];
        dP[0] = 0;
        dP[1] = 1;
        dP[2] = 2;

        for (int i = 3; i <= n; i++)
        {
            dP[i] = dP[i - 1] + dP[i - 2];
        }

        return dP[n];
    }
}

public class Program
{
    public static void Main()
    {
        Solution solution = new();
        Console.WriteLine(solution.ClimbStairs(3));
    }
}
