using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericListss
{
    /*
     * Generic list:
     * Generic list collection will be representing collection of elements
     * every element will be representing with one index value
     * first element index value zero,second index value is one...
     * Generic List is a flexible type safe collection that srotes elements
     * in a dynamically resizable array.
     * Its under System.Collection.Generic namespace
     * and is widely used for storing and manipulating data.
     * 
     * List<T> list=new List<T>();
     * Operations:
     * Add(T item):Adds an item to the end
     * ex:list.Add(10);
     * Insert(index,item):
     * inserts item at specidied index
     * Ex:list.Insert(1,20);
     * Remove(item):
     * Removes first occurance of item
     * list.Remove(10);
     * RemoveAt(index)
     * Removes item at specified index
     * list.RemoveAt(0);
     * Count:
     * Gets the number of elements
     * int count=list.Count;
     * 
     * Contains(item)
     * Checks if item exists 
     * list.Contains(20);
     * IndexOf(item)
     * Gets index of item
     * int index=list.IndexOf(20);
     * Clear()
     * removes all items 
     * list.Clear();
     * Sort();
     * sort the list
     * list.Sort();
     * ToArrya()
     * Converts list to array
     * var arr=list.ToArray();

     */
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> mylist = new List<int>();
            mylist.Add(10);
            mylist.Add(20);
            mylist.Add(30);
            mylist.Add(40);
            mylist.Add(50);
            Console.WriteLine("List elements are");
            foreach (int i in mylist)
            {
                Console.WriteLine(i);
            }
            mylist.Remove(10);
            //removes the object which is first element in the occurance.
            Console.WriteLine("After removing an element");
            foreach (int i in mylist)
            { Console.WriteLine(i); 
            }
           // mylist.Remove(20);
           mylist.RemoveAt(0);
            Console.WriteLine("after removing elements");
            foreach(int i in mylist)
            { Console.WriteLine(i);
            
            }
            int[] arr = new int[4];
            mylist.CopyTo(arr, 0);
            Console.WriteLine("after copying array elements");
            foreach( int i in arr)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Array elements are");
            mylist.Sort();
            foreach (int i in mylist)
            {
                Console.WriteLine(i);
            }
            mylist.Clear();
            Console.WriteLine("array elements are {0}",mylist.Count);






        }
    }
}
