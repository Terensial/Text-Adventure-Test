using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Text_Adventure_Test
{
    internal class TextSets
    {
        [DllImport("kernel32.dll", ExactSpelling = true)]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        private static extern int DeleteMenu(IntPtr hMenu, int nPosition, int wFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        private const int MF_BYCOMMAND = 0x00000000;
        private const int SC_MAXIMIZE = 0xF030;
        private const int SC_SIZE = 0xF000;

        public static void LockConsoleWindow(int width = 120, int height = 30)
        {
            try
            {
                // 1. Set exact window size and match buffer size to eliminate scrolling!
                Console.SetWindowSize(width, height);

                // 2. Disable window border dragging and the Maximize button
                IntPtr handle = GetConsoleWindow();
                IntPtr sysMenu = GetSystemMenu(handle, false);

                if (handle != IntPtr.Zero)
                {
                    DeleteMenu(sysMenu, SC_MAXIMIZE, MF_BYCOMMAND);
                    DeleteMenu(sysMenu, SC_SIZE, MF_BYCOMMAND);
                }
            }
            catch
            {
                // Safely ignores if run in Windows Terminal or an environment that restricts resizing
            }
        }

        public static void BackLine(int size)
        {
            if (Console.CursorTop > 0)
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
            for (int h = 0; h < backTrack + 1; h++)
            {
                for (int i = 0; i < size; i++)
                {
                    Console.Write(' ');
                }
                if (Console.CursorTop > 0)
                    Console.CursorTop -= 1;
                Console.CursorLeft = 0;
            }
            Console.CursorLeft = 0;
            Console.CursorTop++;
        }
        public static void BackLineTo(int left, int top)
        {
            for (int i = Console.CursorTop; i >= top; i--)
            {
                Console.CursorLeft = 0;
                Console.CursorTop = i;
                Console.Write(new string(' ', Console.WindowWidth - 1));
            }
            Console.CursorLeft = left;
            Console.CursorTop = top;
        }

        public static int ReadLineToInt<T>(List<T> list, bool quitOption = false, int backLine = 6, bool useReadKey = false)
        {
            string input = "";
            bool isInt = false;
            int indexChoice = -1;

            do
            {
                if (useReadKey)
                {
                    input = Console.ReadKey(true).KeyChar.ToString();
                }
                else
                {
                    input = Console.ReadLine().Trim().ToLower();
                }
                if (quitOption && input == "q")
                    break;

                if (int.TryParse(input, out indexChoice))
                {
                    int index = indexChoice - 1;

                    if (index < 0 || index >= list.Count)
                    {
                        BackLine(input.Length);
                        Console.WriteLine("Invalid input! Please enter a valid number inside the range.");
                    }
                    else
                    {
                        isInt = true;
                        indexChoice = index;
                    }
                }
                else
                {
                    BackLine(input.Length);
                    Console.WriteLine("Invalid input! Please enter a valid number.");
                }

                if (!isInt)
                {
                    Thread.Sleep(500);
                    BackLine(80, 1);
                }
            }
            while (!isInt);

            // Handles the case where the user inputs 'q' to quit the attack selection.
            if (quitOption && input == "q")
            {
                TextSets.BackLine(70, backLine);
                return -1; // Return -1 to indicate that the user chose to quit.
            }

            return indexChoice;
        }

        public static void WarningText(string text)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(text);
            Thread.Sleep(1000);
            Console.ResetColor();
        }
        public static void WarningText(string text, int delay)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(text);
            Thread.Sleep(delay);
            Console.ResetColor();
        }
    }
}
