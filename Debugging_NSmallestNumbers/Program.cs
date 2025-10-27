using System;
using System.Collections.Generic;




    class Program
    {
        public static void Main(string[] args)
        {
            var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            var smallests = GetSmallests(numbers, 3);


            foreach (var number in smallests)
                Console.WriteLine(number);
        }


    public static List<int> GetSmallests(List<int> list, int count)
    {
        if (count > list.Count || count <= 0)
            throw new ArgumentOutOfRangeException("count", "Count must be between 1 and the number of list items.");

        var smallests = new List<int>();
        var copy = new List<int>(list);

        while (smallests.Count < count)
        {
            var min = GetSmallest(copy);
            smallests.Add(min);
            copy.Remove(min);
        }

        return smallests;
    }



    public static int GetSmallest(List<int> list)
        {
            // Assume the first number is the smallest
            var min = list[0];
            for (var i = 1; i < list.Count; i++)
            {
                if (list[i] > min)
                    min = list[i];
            }
            return min;
        }
    }

