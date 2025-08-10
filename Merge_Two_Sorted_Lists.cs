using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodeExercises
{
    internal class Merge_Two_Sorted_Lists
    {
        public static List<int> Code(List<int> list1, List<int> list2)
        {
            List<int> mergedList = new List<int>();

            while (true)
            {
                if (list1.Count == 0)
                {
                    mergedList.AddRange(list2);

                    break;
                }
                if (list2.Count == 0)
                {
                    mergedList.AddRange(list1);

                    break;
                }

                if (list1[0] <= list2[0])
                {
                    if (list1[0] == list2[0])
                    {
                        mergedList.Add(list1[0]);
                        mergedList.Add(list2[0]);

                        list1.RemoveAt(0);
                        list2.RemoveAt(0);
                    }
                    else
                    {
                        mergedList.Add(list1[0]);

                        list1.RemoveAt(0);
                    }
                }
                else
                {
                    mergedList.Add(list2[0]);

                    list2.RemoveAt(0);
                }
            }

            return mergedList;
        }
    }
}
