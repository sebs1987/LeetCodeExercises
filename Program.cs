using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RecrutingTest
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            //foreach (int number in Code([1, 2, 3], [1, 1, 4]))
            //{
            //    Console.WriteLine(number);
            //}

            Console.WriteLine(LengthOfLastWord("   fly me   to   the moon  "));
        }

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

        public static int LengthOfLastWord(string s)
        {
            string wynik = "";
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != ' ')
                {
                    wynik += s[i];
                }
                else if (s[i] == ' ')
                {
                    for (int j = i; j < s.Length; j++)
                    {
                        if (s[j] == ' ' && j == s.Length - 1)
                        {
                            return wynik.Length;
                        }

                        if (s[j] != ' ')
                        {
                            wynik = "";
                            break;
                        }
                    }
                }
            }

            return wynik.Length;
        }
    }
}
