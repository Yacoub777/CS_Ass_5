namespace CS_Ass_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Arrays

            #region 1- Write a program in C# Sharp to find the sum of all elements of the array.
            int[] arr1 = { 1, 2, 3, 4, 5 };
            int sum = 0;
            for (int i = 0; i < arr1.Length; i++)
                sum += arr1[i];
            Console.WriteLine(sum);
            #endregion

            #region 2- Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.
            int[] a = { 1, 3, 5 };
            int[] b = { 2, 4, 6 };
            int[] merged = new int[a.Length + b.Length];
            a.CopyTo(merged, 0);
            b.CopyTo(merged, a.Length);
            Array.Sort(merged);
            foreach (int i in merged)
                Console.Write(i + " ");
            Console.WriteLine();
            #endregion

            #region 3- Write a program in C# Sharp to count the frequency of each element of an array.
            int[] arr2 = { 1, 2, 2, 3, 3, 3 };
            for (int i = 0; i < arr2.Length; i++)
            {
                int count = 1;
                if (arr2[i] == -1) continue;
                for (int j = i + 1; j < arr2.Length; j++)
                {
                    if (arr2[i] == arr2[j])
                    {
                        count++;
                        arr2[j] = -1;
                    }
                }
                Console.WriteLine(arr2[i] + " occurs " + count + " times");
            }
            #endregion

            #region 4- Write a program in C# Sharp to find maximum and minimum element in an array
            int[] arr3 = { 10, 5, 8, 2, 9 };
            int max = arr3[0], min = arr3[0];
            for (int i = 1; i < arr3.Length; i++)
            {
                if (arr3[i] > max) max = arr3[i];
                if (arr3[i] < min) min = arr3[i];
            }
            Console.WriteLine("Max = " + max + ", Min = " + min);
            #endregion

            #region 5- Write a program in C# Sharp to find the second largest element in an array.
            int[] arr4 = { 10, 20, 30, 40, 50 };
            Array.Sort(arr4);
            Console.WriteLine(arr4[arr4.Length - 2]);
            #endregion

            #region 6- Consider an Array of Integer values with size N
            int[] arr5 = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
            #endregion

            #region 7- write a program to find the longest distance between two equal cells.
            int[] arr6 = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
            int maxDistance = 0;
            for (int i = 0; i < arr6.Length; i++)
            {
                for (int j = i + 1; j < arr6.Length; j++)
                {
                    if (arr6[i] == arr6[j])
                    {
                        int dist = j - i - 1;
                        if (dist > maxDistance)
                            maxDistance = dist;
                    }
                }
            }
            Console.WriteLine(maxDistance);
            #endregion

            #region 8- Given a list of space separated words, reverse the order of the words.
            Console.Write("Enter text: ");
            string line = Console.ReadLine();
            string[] words = line.Split(' ');
            Array.Reverse(words);
            Console.WriteLine(string.Join(" ", words));
            #endregion

            #region 9- Write a program to create two multidimensional arrays of the same size.
            Console.Write("Enter rows: ");
            int r = int.Parse(Console.ReadLine());
            Console.Write("Enter cols: ");
            int c = int.Parse(Console.ReadLine());
            int[,] first = new int[r, c];
            int[,] second = new int[r, c];
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    first[i, j] = int.Parse(Console.ReadLine());
                    second[i, j] = first[i, j];
                }
            }
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    Console.Write(second[i, j] + " ");
                }
                Console.WriteLine();
            }
            #endregion

            #region 10- Write a Program to Print One Dimensional Array in Reverse Order
            int[] arr7 = { 1, 2, 3, 4, 5 };
            for (int i = arr7.Length - 1; i >= 0; i--)
                Console.Write(arr7[i] + " ");
            Console.WriteLine();
            #endregion

            #endregion

            #region Functions

            #region 1- Explain the difference between passing (Value type parameters) by value and by reference then write a suitable c# example.
            void ChangeValue(ref int x) { x = 10; }
            int a1 = 5;
            ChangeValue(ref a1);
            Console.WriteLine(a1);
            #endregion

            #region 2- Explain the difference between passing (Reference type parameters) by value and by reference then write a suitable c# example.
            void ChangeArr(int[] arr) { arr[0] = 100; }
            int[] ar = { 1, 2, 3 };
            ChangeArr(ar);
            Console.WriteLine(ar[0]);
            #endregion

            #region 3- Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers
            void SumSub(int a, int b, out int sum, out int sub)
            {
                sum = a + b;
                sub = a - b;
            }
            SumSub(5, 3, out int s, out int d);
            Console.WriteLine("Sum=" + s + " Sub=" + d);
            #endregion

            #region 4- Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
            int SumDigits(int num)
            {
                int total = 0;
                while (num > 0)
                {
                    total += num % 10;
                    num /= 10;
                }
                return total;
            }
            Console.WriteLine(SumDigits(25));
            #endregion

            #region 5- Create a function named "IsPrime", which receives an integer number and returns true if it is prime, or false if it is not
            bool IsPrime(int n)
            {
                if (n < 2) return false;
                for (int i = 2; i <= Math.Sqrt(n); i++)
                    if (n % i == 0) return false;
                return true;
            }
            Console.WriteLine(IsPrime(7));
            #endregion

            #region 6- Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters
            void MinMaxArray(int[] arr, ref int minv, ref int maxv)
            {
                minv = arr[0];
                maxv = arr[0];
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] > maxv) maxv = arr[i];
                    if (arr[i] < minv) minv = arr[i];
                }
            }
            int mn = 0, mx = 0;
            MinMaxArray(new int[] { 5, 10, 2, 8 }, ref mn, ref mx);
            Console.WriteLine("Min=" + mn + " Max=" + mx);
            #endregion

            #region 7- Create an iterative (non-recursive) function to calculate the factorial of the number specified as parameter
            int Factorial(int n)
            {
                int res = 1;
                for (int i = 1; i <= n; i++)
                    res *= i;
                return res;
            }
            Console.WriteLine(Factorial(5));
            #endregion

            #region 8- Create a function named "ChangeChar" to modify a letter in a certain position (0 based) of a string, replacing it with a different letter
            string ChangeChar(string s, int pos, char newChar)
            {
                char[] ch = s.ToCharArray();
                ch[pos] = newChar;
                return new string(ch);
            }
            Console.WriteLine(ChangeChar("Mostafa", 0, 'H'));
            #endregion

            #endregion

        }
    }
}
    
 


