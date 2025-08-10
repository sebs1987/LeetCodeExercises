using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodeExercises
{
    internal class Remove_Duplicates_from_Sorted_Array
    {
        public int RemoveDuplicates(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] != nums[j])
                    {
                        break;
                    }
                    else
                    {
                        nums[j] = 101;
                    }
                }
            }

            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    int x = 0;
                    if (nums[j] < nums[i])
                    {
                        x = nums[i];
                        nums[i] = nums[j];
                        nums[j] = x;
                    }
                }
            }

            int lengthOfArray = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] >= -100 && nums[i] <= 100)
                {
                    lengthOfArray++;
                }
            }

            return lengthOfArray;
        }
    }
}
