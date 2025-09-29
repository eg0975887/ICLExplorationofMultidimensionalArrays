
using System.Security.Cryptography.X509Certificates;

namespace ICLExplorationofMultidimensionalArrays
{
    public class MyClass
    {
        

        public static void Main(string[] args)
        {
            string[,] pairs = new string[4, 2];
            int appleHashCode = generateHashCode("apple", 4);
            int bananaHashCode = generateHashCode("banana", 4);
            System.Console.WriteLine($"'apple' has code: {appleHashCode}, 'banana' hash code: {bananaHashCode}");

            MultiDimensionalArrays(appleHashCode, "apple", "red", pairs);
            MultiDimensionalArrays(appleHashCode, "apple", "yellow", pairs);
            MultiDimensionalArrays(bananaHashCode, "banana", "yellow", pairs);


        }


        public static void MultiDimensionalArrays(int index, string key, string value, string[,] pairs)
        {
            // 4 rows (buckets), 2 columns (key + value)
            if (pairs[index, 0] != key)
            {
                pairs[index, 0] = key; pairs[index, 1] = value;
                return;
            }
            else
            {
                for (int i = index; i < pairs.Length; i++)
                {
                    if (pairs[i + 1, 0] != key)
                    {
                        pairs[i + 1, 0] = key; pairs[i + 1, 1] = value;
                        return;
                    }

                }
                for (int i = 0; i < index; i++)
                {
                    if (pairs[i, 0] != key)
                    {
                        pairs[i, 0] = key; pairs[i, 1] = value;
                        return;
                    }
                }
            }


        }
        // ["apple", "red"], ["apple", "yellow"], ["banana", "yellow"]. "apple" hex code: 530 % 4 = 2, banana hex code: 609 % 4 = 1
        public static int generateHashCode(string key, int arraySize)
        {
            int sum = 0;
            // for every character within the key we take the char and convert it into its decimal repersentative then add that to the sum which contains the totla decimal code
            foreach (char c in key)
            {
                sum += (int)c; // sum ASCII values
            }
            // after we return the remainder of the key's decimal total
            return sum % arraySize;
        }

    }
}