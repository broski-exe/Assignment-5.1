namespace Assignment_5._1
{
    internal class Program
    {
        static void Main(string[] args)
        {




            int x = 121;

            //Solution 1
            Console.WriteLine(isPalindrome(121));
            Console.WriteLine(isPalindrome(3443));
            Console.WriteLine(isPalindrome(12321));
            Console.WriteLine(isPalindrome(-121));



            //Solution 2
            var answer = SumofInts(1234);
            Console.WriteLine(answer);




            //Solution 3

            int[] nums = [1, 2, 3, 1];
            int [] nums2 = [1, 1, 1, 3, 3, 4, 3, 2, 4, 2];
            int[] nums3 = [1, 2, 3, 4];
            Console.WriteLine(IsNotUniquearray(nums));
            Console.WriteLine(IsNotUniquearray(nums2));
            Console.WriteLine(IsNotUniquearray(nums3));
        }

        static bool isPalindrome(int num)
        {
            while (num > 0)
            {
                int x = num % 10;
                if (x % 10 == x)
                {
                    return true;
                }
                num = num / 10;
            }
            return false;
        }

        static int SumofInts(int num)
        {
            int sum = 0;
            while (num > 0)
            {

                int index = num % 10;
                if (index % 10 == index)
                {
                    sum = sum + index;
                }
                num = num / 10;
            }
            return sum;
        }


        static bool IsNotUniquearray(int[] array)
        {
            Array.Sort(array);
            if (array[0]==array[1])
            {
                return true;
            }
            return false;
            
        }
    }
}
    

