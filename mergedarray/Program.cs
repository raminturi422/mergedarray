using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mergedarray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter size of the array:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] a = new int[n];
            Console.WriteLine("Enter element:");
            for(int i = 0; i < n; i++)
            {
                a[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Enter size of the array:");
            int x = Convert.ToInt32(Console.ReadLine());
            int[] b = new int[x];
            Console.WriteLine("Enter element:");
            for(int i = 0; i < x; i++)
            {
                b[i] = Convert.ToInt32(Console.ReadLine());
            }
            int[] merged = new int[a.Length + b.Length];
            int index = 0;
            foreach (int num in a)
            {
                merged[index++] = num;
            }
            foreach (int num in b)
            {
                merged[index++] = num;
            }
            Console.WriteLine("merged Array:");
            foreach(int num in merged)
            {
                Console.WriteLine(num + " ");
            }
        }
    }
}
