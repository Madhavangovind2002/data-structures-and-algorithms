using System;
namespace InsertionSort
{
    public class InsertionSort
    {
        public static void Main(string[] args)
        {
            int[] array; int arrayLength;
            Console.WriteLine("Enter the number of elements in the array:");
            arrayLength = Convert.ToInt32(Console.ReadLine());
            array = new int[arrayLength];
            for (int index = 0; index < arrayLength; index++)
            {
                Console.WriteLine("Enter the elements of Index" + index + ":");
                array[index] = Convert.ToInt32(Console.ReadLine());
            }
            for (int index = 1; index < arrayLength; index++)
            {
                int leftIndex = index - 1;
                int currentElementIndex = index;
                while (leftIndex >= 0)
                {
                    if (array[currentElementIndex] < array[leftIndex])
                    {
                        int temp = array[currentElementIndex];
                        array[currentElementIndex] = array[leftIndex];
                        array[leftIndex] = temp;
                        currentElementIndex = leftIndex;
                        leftIndex--;
                    }
                    else
                    {
                        leftIndex--;
                    }
                }
            }
            for (int index = 0; index < arrayLength; index++)
            {
                Console.WriteLine("Element at Index " + index + " is: " + array[index]);
            }
        }
    }
}