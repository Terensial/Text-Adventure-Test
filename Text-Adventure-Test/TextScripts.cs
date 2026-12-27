using System;
using System.Threading;

namespace Text_Adventure_Test
{
    public class TextScripts
    {
        // Speech
        /// <summary>
        /// Writes it like a speech.
        /// </summary>
        /// <param name="text"></param>
        public static void WriteSpeech(string text)
        {
            string newtext = text;
            const int speed = 85;

            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(speed);
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Writes it like a speech.
        /// <para>Finds the space number and stops for 250ms.</para>
        /// </summary>
        /// <param name="text"></param>
        /// <param name="linestop"></param>
        public static void WriteSpeech(string text, int linestop)
        {
            string newtext = text;
            const int speed = 85;
            int stop = 0;

            for (int i = 0; i < linestop; i++)
            {
                int start = newtext.IndexOf(' ') + 1;
                stop += start;
                newtext = newtext.Substring(start);
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (i == stop)
                {
                    Thread.Sleep(250);
                }
                Console.Write(text[i]);
                Thread.Sleep(speed);
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Writes it like a speech
        /// <para>Finds the space number and stops for <paramref name="rest"/>.(in ms)</para>
        /// </summary>
        /// <param name="text"></param>
        /// <param name="linestop"></param>
        /// <param name="rest"></param>
        public static void WriteSpeech(string text, int linestop, int rest)
        {
            string newtext = text;
            const int speed = 85;
            int stop = 0;

            for (int i = 0; i < linestop; i++)
            {
                int start = newtext.IndexOf(' ') + 1;
                stop += start;
                newtext = newtext.Substring(start);
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (i == stop)
                {
                    Thread.Sleep(rest);
                }
                Console.Write(text[i]);
                Thread.Sleep(speed);
            }
            Console.WriteLine();
        }

        // Center
        public static void CenterText(string text)
        {
            int middle = Console.BufferWidth / 2;
            int textMiddle = Convert.ToInt32(text.Length / 2);
            int top = Console.CursorTop;

            int middleCursorPos = middle - textMiddle;

            Console.SetCursorPosition(middleCursorPos, top);

            Console.WriteLine(text);
        }

        public static void CenterSpeech(string text)
        {
            int middle = Console.BufferWidth / 2;
            int textMiddle = Convert.ToInt32(text.Length / 2);
            int top = Console.CursorTop;

            int middleCursorPos = middle - textMiddle;

            Console.SetCursorPosition(middleCursorPos, top);

            const int speed = 85;

            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(speed);
            }
            Console.WriteLine();
        }
        public static void CenterSpeech(string text, int linestop)
        {
            int middle = Console.BufferWidth / 2;
            int textMiddle = Convert.ToInt32(text.Length / 2);
            int top = Console.CursorTop;

            int middleCursorPos = Math.Max(0, middle - textMiddle);

            Console.SetCursorPosition(middleCursorPos, top);

            string newtext = text;
            const int speed = 85;
            int stop = 0;

            for (int i = 0; i < linestop; i++)
            {
                int start = newtext.IndexOf(' ') + 1;
                stop += start;
                newtext = newtext.Substring(start);
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (i == stop)
                {
                    Thread.Sleep(250);
                }
                Console.Write(text[i]);
                Thread.Sleep(speed);
            }
            Console.WriteLine();
        }
        public static void CenterSpeech(string text, int linestop, int rest)
        {
            int middle = Console.BufferWidth / 2;
            int textMiddle = Convert.ToInt32(text.Length / 2);
            int top = Console.CursorTop;

            int middleCursorPos = Math.Max(0, middle - textMiddle);

            Console.SetCursorPosition(middleCursorPos, top);

            string newtext = text;
            const int speed = 85;
            int stop = 0;

            for (int i = 0; i < linestop; i++)
            {
                int start = newtext.IndexOf(' ') + 1;
                stop += start;
                newtext = newtext.Substring(start);
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (i == stop)
                {
                    Thread.Sleep(rest);
                }
                Console.Write(text[i]);
                Thread.Sleep(speed);
            }
            Console.WriteLine();
        }

        public static void MultiCenterText(params string[] text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                int placement = Console.BufferWidth / (text.Length + 1) * (i + 1);
                int textMiddle = Convert.ToInt32(text[i].Length / 2);
                int top = Console.CursorTop;

                int placementCursorPos = placement - textMiddle;

                if (placementCursorPos > 0)
                {
                    Console.SetCursorPosition(placementCursorPos, top);

                    Console.Write(text[i]);
                }
            }
        }

        // Add or Clear Multiple Lines
        public static void ClearLine(int left, int top, int width)
        {
            try
            {
                for (int i = 0; i < width; i++)
                {
                    Console.SetCursorPosition(left + i, top);
                    Console.Write(" ");
                }
            }
            finally
            {
                Console.SetCursorPosition(left, top);
            }
        }
        public static void ClearLine(int left, int top, int width, int height)
        {
            try
            {
                for (int h = 0; h <= height; h++)
                {
                    for (int i = 0; i < width; i++)
                    {
                        Console.SetCursorPosition(left + i, top + h);
                        Console.Write(" ");
                    }
                }
            }
            finally
            {
                Console.SetCursorPosition(left, top);
            }
        }

        public static void WriteLines(int lines)
        {
            for (int i = 0; i < lines; i++)
            {
                Console.WriteLine();
            }
        }
        public static void WriteLines(int lines, string text)
        {
            for (int i = 0; i < lines; i++)
            {
                Console.WriteLine(text);
            }
        }

        public static void WriteSpeechLines(int lines, string text)
        {
            const int speed = 85;

            for (int h = 0; h < lines; h++)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    Console.Write(text[i]);
                    Thread.Sleep(speed);
                }
                Console.WriteLine();
            }
        }
        public static void WriteSpeechLines(int lines, string text, int linestop)
        {
            string newtext = text;
            const int speed = 85;
            int stop = 0;

            for (int i = 0; i < linestop; i++)
            {
                int start = newtext.IndexOf(' ') + 1;
                stop += start;
                newtext = newtext.Substring(start);
            }

            for (int h = 0; h < lines; h++)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    if (i == stop)
                    {
                        Thread.Sleep(250);
                    }
                    Console.Write(text[i]);
                    Thread.Sleep(speed);
                }
                Console.WriteLine();
            }
        }

        // Color
        public static void CustomColor(string hexCode)
        {
            int red = Convert.ToInt32(hexCode.Substring(0, 2), 16);
            int green = Convert.ToInt32(hexCode.Substring(2, 2), 16);
            int blue = Convert.ToInt32(hexCode.Substring(4, 2), 16);

            // \x1b is the ANSI escape sequence
            // R G B
            Console.Write($"\x1b[38;2;{red};{green};{blue}m");
        }

        public static void ColoredText(string text, string hexCode)
        {
            string r = hexCode.Substring(0, 2);
            string g = hexCode.Substring(2, 2);
            string b = hexCode.Substring(4, 2);
            int red = Convert.ToInt32(r, 16);
            int blue = Convert.ToInt32(b, 16);
            int green = Convert.ToInt32(g, 16);

            // \x1b is the ANSI escape sequence
            // R G B
            Console.Write($"\x1b[38;2;{red};{green};{blue}m");
            Console.WriteLine(text);
            Console.Write($"\x1b[0m");
        }
    }
}