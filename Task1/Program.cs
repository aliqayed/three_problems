using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region problem1 problem  get two numbers from array that add up to target sum
            /*
            Console.WriteLine("Enter the number of items in the array:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] nums = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                nums[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Enter the target sum:");
            int target = Convert.ToInt32(Console.ReadLine());

            bool found = false;
            int indexStart = -1, indexEnd = -1;

            for (int i = 0; i < nums.Length - 1 && !found; i++)
            {
                for (int j = i + 1; j < nums.Length && !found; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        indexStart = i;
                        indexEnd = j;
                        found = true;
                    }
                }
            }

            if (found)
            {
                Console.WriteLine($"Found two numbers that add up to {target}.");
                Console.WriteLine($"Indices: [{indexStart}] and [{indexEnd}]");
                Console.WriteLine($"Values: {nums[indexStart]} and {nums[indexEnd]}");
            }
            else
            {
                Console.WriteLine($"No two numbers add up to {target}.");
            }*/
            #endregion

            #region problem2 
            Console.WriteLine("Enter number of elements for Array 1:");
            int m = Convert.ToInt32(Console.ReadLine());
            int[] arr1 = new int[m];

            for (int i = 0; i < m; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                arr1[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Enter number of elements for Array 2:");
            int p = Convert.ToInt32(Console.ReadLine());
            int[] arr2 = new int[p];

            for (int i = 0; i < p; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                arr2[i] = Convert.ToInt32(Console.ReadLine());
            }
            int[] temp= new int[arr1.Length + arr2.Length];
            // add elements from arr1 to temp
            for (int i=0;i<arr1.Length;i++)
            {
                temp[i]=arr1[i];
            }
            // add elements from arr2 to temp if not already present
            for (int i=0;i<arr2.Length;i++)
            {
                if(!temp.Contains(arr2[i]))// check if element is already present
                    temp[arr1.Length + i]=arr2[i];
            }
            // remove default 0 values from temp array using loop
            for(int i=0;i<temp.Length;i++)
            {
                if(temp[i]==0)
                {
                    // shift elements to left
                    for(int j=i;j<temp.Length-1;j++)
                    {
                        temp[j]=temp[j+1];
                    }
                    // decrease size of temp array
                    Array.Resize(ref temp, temp.Length - 1);
                    i--; // to check the new element at this index
                }
            }
            // remove default 0 values from temp array using linq
            temp = temp.Where(x => x != 0).ToArray();
            // sort the temp array using bubble sort
            for (int i=0;i<temp.Length-1;i++)
            {
                for(int j=i+1;j<temp.Length;j++)
                {
                    if(temp[i]>temp[j])
                    {
                        int t=temp[i];
                        temp[i]=temp[j];
                        temp[j]=t;
                    }
                }
            }
            for(int i=0;i<temp.Length;i++)
            {
                Console.Write(temp[i]+" ");
            }
            Console.WriteLine();
            // using linq
            int[] merged = arr1.Concat(arr2)
                                .Distinct().OrderBy(x => x)
                                .ToArray();

            Console.WriteLine("Merged and Sorted Array (No Duplicates):");
            Console.WriteLine(string.Join(" ", merged));
            #endregion
            #region general info ignore this
            /*
            List<string> list = new List<string>();
            // I want to CRUD operations on this list
            // 01 : Add an item to the list
            Console.WriteLine("how many an  nummber of items in  the list...");
            int n = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter item to add to the list: item : = > " + (i + 1));
                string item = Console.ReadLine();
                list.Add(item);
            }
            // 02 : Read all items from the list
            Console.WriteLine("Items in the list:");
            foreach (var listItem in list)
                Console.WriteLine(listItem);
            // 03 : Update an item in the list
            Console.WriteLine("Enter the index of the item to update (0 to {0}):", list.Count - 1);
            int indexToUpdate = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the new value for the item:");
            string newValue = Console.ReadLine();
            if (indexToUpdate >= 0 && indexToUpdate < list.Count)
            {
                list[indexToUpdate] = newValue;
                Console.WriteLine("Item updated successfully.");
            }
            else
            {
                Console.WriteLine("Invalid index.");
            }

            #region case sensitive search ignore this
            // 04 : Search an item from the list
            Console.WriteLine("Enter the item to search in the list:");
            string searchItem = Console.ReadLine();

            // ignoe case sensitivity to equal two strings
            bool found = list.Any(item => item.Equals(searchItem, StringComparison.OrdinalIgnoreCase));
            bool IsFound=list.Contains(searchItem); // case sensitive
            bool IsFound2=list.Exists(item=>string.Equals(searchItem,item,StringComparison.OrdinalIgnoreCase));// ignore case sensitivity
            bool IsFound3=list.Find(item=>string.Equals(searchItem,item,StringComparison.OrdinalIgnoreCase))!=null;
            // find returns null if not found else returns the item
            bool IsFound4 =list.FindIndex(item=>string.Equals(searchItem,item,StringComparison.OrdinalIgnoreCase))!=-1;
            // findindex returns -1 if not found else returns the index
            bool IsFound5 =list.FindAll(item=>string.Equals(searchItem,item,StringComparison.OrdinalIgnoreCase)).Count>0;
            // findall returns a list of all matching items
            bool IsFound6 =list.BinarySearch(searchItem,StringComparer.OrdinalIgnoreCase)>=0;
            // binarysearch returns the index of the item if found else returns a negative number
            //bool IsFound7=list.IndexOf(searchItem,StringComparison.OrdinalIgnoreCase))>=0;
            //bool IsFound8=list.LastIndexOf(searchItem,StringComparison.OrdinalIgnoreCase)>=0;
            bool isfoiund9=list.Where(item=>string.Equals(searchItem,item,StringComparison.OrdinalIgnoreCase)).Count()>0;
            #endregion

            if (found)
            {
                Console.WriteLine("Item found in the list.");
            }
            else
            {
                Console.WriteLine("Item not found in the list.");
            }
            // 05 : Delete an item from the list
            Console.WriteLine("Enter the item to delete from the list:");
            string deleteItem = Console.ReadLine();
            // ignoe case sensitivity
            bool removed = list.RemoveAll(item => item.Equals(deleteItem, StringComparison.OrdinalIgnoreCase)) > 0;
            if (removed)
            {
                Console.WriteLine("Item deleted successfully.");
            }
            else
            {
                Console.WriteLine("Item not found in the list.");
            }*/
            #endregion
            Console.ReadKey();
        }
    }
}
