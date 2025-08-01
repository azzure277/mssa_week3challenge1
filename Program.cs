namespace mssa_week3challenge1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(IsPalindrome("eye"));   // Output: True
            Console.WriteLine(IsPalindrome("home"));  // Output: False
        }

        static bool IsPalindrome(string input)
        {
            int left = 0;
            int right = input.Length - 1;

            while (left < right)
            {
                if (input[left] != input[right])
                    return false;
                left++;
                right--;
            }
            return true;
        }
    }
}
