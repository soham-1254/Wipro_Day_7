using System;

public class LinearProgram
{
    public static int LinearSearch(int[] arr, int element)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == element)
            {
                return i; 
            }
        }
        return -1;
    }

    public static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine());
        int[] arr = new int[size];

        Console.WriteLine("Enter elements:");
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Enter search target: ");
        int target = int.Parse(Console.ReadLine());

        int result = LinearSearch(arr, target);

        if (result != -1)
            Console.WriteLine($"Element found at index: {result}");
        else
            Console.WriteLine("Element not found.");
    }
}