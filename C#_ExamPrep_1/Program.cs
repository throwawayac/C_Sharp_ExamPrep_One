
using System;
using System.IO;

namespace C_Sharp_ExamPrep_1
{
    internal class Program
    {
        private static int[] ReadArrayFromFile(string fileName) {
            string content = File.ReadAllText(fileName);

            string[] elements = content.Split('\t',
                StringSplitOptions.RemoveEmptyEntries);

            int[] array = new int[elements.Length];

            for (int i = 0; i < elements.Length; i++) {
                array[i] = int.Parse(elements[i]);
            }

            return array;
        }

        private static bool IsSorted(int[] array) {
            for (int i = 0; i < array.Length - 1; i++) {
                if (array[i] > array[i + 1]) {
                    return false;
                }
            }

            return true;
        }

        private static int CountTriplets(int[] array) {
            int count = 0;

            for (int i = 0; i < array.Length - 2; i++) {
                for (int j = i + 1; j < array.Length - 1; j++) {
                    for (int k = j + 1; k < array.Length; k++) {
                        if (array[i] == array[j] &&
                            array[j] == array[k]) {
                            count++;
                        }
                    }
                }
            }

            return count;
        }

        // ---------------------------------------------------------

        private static int Iterative(int x) {
            int count = 0;

            while (x != 1) {
                if (x % 2 == 0) {
                    x = x / 2;
                }
                else {
                    x = x * 3 + 1;
                }

                count++;
            }

            return count;
        }

        private static int Recursive(int x) {
            if (x == 1) {
                return 0;
            }

            if (x % 2 == 0) {
                return 1 + Recursive(x / 2);
            }
            else {
                return 1 + Recursive(x * 3 + 1);
            }
        }

        internal static void Main(string[] args) {
            Console.WriteLine("Enter the file name to read the array from: ");
            string fileName = Console.ReadLine()!;
            int[] array = ReadArrayFromFile(fileName);

            if (IsSorted(array)) {
                Console.WriteLine("Array is sorted.");
            }
            else {
                Console.WriteLine("Array isn't sorted");
            }

            Console.WriteLine("Triplets count: " + CountTriplets(array));

            Console.WriteLine("Enter a number: ");
            int number = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Iterative count: " + Iterative(number));
            Console.WriteLine("Recursive count: " + Recursive(number));
        }
    }
}