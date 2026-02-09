namespace Assignment5._1
{
    internal class Program
    {
        public static bool CheckIntPalinDrome(int x)
        {
            if(x < 0) return false;
            List<int> intList = new List<int>();
            int i = 0;
            int j = 0;
            while(x != 0) // Big O(n)
            {
                intList.Add(x % 10);
                x = x / 10;
                i++;
            }

            for(i =0, j = intList.Count-1;i < j; i++, j--)// Big O(n)
            {
                if (intList[i] != intList[j])
                    return false;
            }
            return true; // O(2n) = O(n)
        }

        public static double CalculateSum(int x) // Big O(n)
        {
            int sum = 0;
            int nextSum = x;
            while (x != 0)
            {
                if(nextSum == 0) // if we are at last number
                {
                    sum = sum + x % 10;
                    break;
                }
                sum = sum + Math.Abs(x % 10);
                x = x / 10;
                nextSum = x / 10;
            }
            return sum;
        }

        public static bool CheckForRepeatedValues(int[] array) // Big O(n)
        {
            
            Dictionary<int, int> dictionary = new Dictionary<int, int>();
            foreach (int x in array)
            {
                if (dictionary.ContainsKey(x))
                    return true;
                dictionary.Add(array[x], x);
            }
            return true;
        }
        static void Main(string[] args)
        {
            int[] array = new int[] { 1, 2, 1, 3, 5 };
            Console.WriteLine("Check for repeated values functions:\n");
            Console.WriteLine("Values: 1,2,1,3,5");
            Console.WriteLine($"Output: {CheckForRepeatedValues(array)} ");
            Console.ReadKey();

            Console.Clear();
            Console.Write("Check if int is PalinDrome:\nInput: -1234321\nOutput: ");
            Console.WriteLine(CheckIntPalinDrome(-1234321));
            Console.Write("Input: 1234321\nOutput: ");
            Console.WriteLine(CheckIntPalinDrome(1234321));
            Console.ReadKey();
            Console.Clear();
            Console.Write("Calculate Sum:\nInput: -12\nOutput: ");
            Console.WriteLine((CalculateSum(-12)));
            Console.Write("Input: 12\nOutput:");
            Console.WriteLine(CalculateSum(12));

        }
    }
}
