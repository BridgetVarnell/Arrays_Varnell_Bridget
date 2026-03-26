using System;

namespace Arrays_Varnell_Bridget
{
    class Program
    {
        static void Main(string[] args)
        {
            //Asking the user for the size of the array
            Console.WriteLine("Enter a whole number for the array size.");
            int arraySize = Convert.ToInt32(Console.ReadLine());
            int[] numbers = new int[arraySize];
            int sum = 0;

            for (int i = 0; i < numbers.Length; i++) 
            {
                //Prompt the user to enter numbers and store them in the array
                Console.WriteLine("Enter a whole number to add to the array.");
                numbers[i] = Convert.ToInt32(Console.ReadLine());

                //Add each number to the running total
                sum  += numbers[i];
            }
            //Display the total sum of the array
            Console.WriteLine($"The sum of the array is{sum}\n");

            //Sort the array in ascending order
            Array.Sort( numbers );

            //Display the sorted array
            Console.WriteLine("Arrays:");
            foreach ( int number in numbers)
            {
                Console.WriteLine( number );
            }
        }
    }
}