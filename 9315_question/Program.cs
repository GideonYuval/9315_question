using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9315_questions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> q = Arr2Q(new int[] { 17, 1, 17, -2, 0, 1, 36 });
            Console.WriteLine(q);
            Console.WriteLine(FindMin(q));

            //Console.WriteLine(FindAndRemove(q,17));
            //Console.WriteLine(q);

            Console.WriteLine(SortQ(q));
        }

        static Queue<T> Arr2Q<T>(T[] arr)
        {
            Queue<T> q = new Queue<T>();
            foreach (T value in arr)
                q.Insert(value);
            return q;
        }

        public static int FindMin(Queue<int> q)
        {
            return 0; //replace this with your code
        }

        public static int FindAndRemove(Queue<int> q, int n)
        {
            return 0; //replace this with your code

        }

        public static Queue<int> SortQ(Queue<int> q)
        {
            return null; //replace this with your code

        }

    }
}
