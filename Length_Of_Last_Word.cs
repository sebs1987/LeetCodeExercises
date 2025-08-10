using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodeExercises
{
    internal class Length_Of_Last_Word
    {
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
