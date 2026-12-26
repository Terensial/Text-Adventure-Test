using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure_Test
{
    internal class TextSets
    {
        public static void BackLine(int size)
        {
            Console.CursorTop -= 1;
            for (int i = 0; i < size; i++)
            {
                Console.Write(' ');
            }
            Console.CursorLeft = 0;
        }
        public static void BackLine(int size, int backTrack)
        {
            Console.CursorLeft = 0;
            for (int h = 0; h < backTrack; h++)
            {
                for (int i = 0; i < size; i++)
                {
                    Console.Write(' ');
                }
                Console.CursorTop -= 1;
                Console.CursorLeft = 0;
            }
            Console.CursorLeft = 0;
        }

        public static bool CheckIntParse(string text)
        {
            if (text.Length < 1)
                return false;

            foreach (int c in text)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }
    }
}
