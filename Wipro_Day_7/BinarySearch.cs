using System;

public class BinaryProgram
{
    public static int BinarySearch(int[] arr, int target)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (arr[mid] == target)
            {
                return mid;
            }
            else if (arr[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }
        return -1; 
    }

    public static void Main()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine());
        int[] arr = new int[size];

        Console.WriteLine("Enter elements (Please enter them in SORTED order):");
        for (int i = 0; i < size; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Enter search target: ");
        int target = int.Parse(Console.ReadLine());

        int result = BinarySearch(arr, target);

        if (result != -1)
            Console.WriteLine($"Element found at index: {result}");
        else
            Console.WriteLine("Element not found.");
    }
}