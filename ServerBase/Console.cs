using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KhaledMohamed
{
    public static class Console
    {
        private static DateTime NOW = DateTime.Now;
        private static Time32 NOW32 = Time32.Now;
        public static string Title
        {
            get
            {
                try { return System.Console.Title; }
                catch (System.IO.IOException) { return string.Empty; }
                catch (InvalidOperationException) { return string.Empty; }
            }
            set
            {
                try { System.Console.Title = value; }
                catch (System.IO.IOException) { }
                catch (InvalidOperationException) { }
            }
        }

        public static int WindowWidth
        {
            get
            {
                return System.Console.WindowWidth;
            }
            set
            {
                System.Console.WindowWidth = value; ;
            }
        }

        public static int WindowHeight
        {
            get
            {
                return System.Console.WindowHeight;
            }
            set
            {
                System.Console.WindowHeight = value; ;
            }
        }

        public static void WriteLine(object line, ConsoleColor color = ConsoleColor.White)
        {
            color = (ConsoleColor)Kernel.Random.Next(1, 14);
            if (line.ToString() == "" || line.ToString() == " ")
                System.Console.WriteLine();
            else
            {
                ForegroundColor = ConsoleColor.Gray;
                ForegroundColor = color;
                System.Console.Write(line + "\n");
            }
        }

        public static void WriteLine()
        {
            System.Console.WriteLine();
        }

        public static string ReadLine()
        {
            return System.Console.ReadLine();
        }

        public static ConsoleColor BackgroundColor
        {
            get
            {
                return System.Console.BackgroundColor;
            }
            set
            {
                System.Console.BackgroundColor = value;
            }
        }

        public static void Clear()
        {
            try { System.Console.Clear(); }
            catch (System.IO.IOException) { }
            catch (InvalidOperationException) { }
        }

        public static ConsoleColor ForegroundColor
        {
            get
            {
                return System.Console.ForegroundColor;
            }
            set
            {
                System.Console.ForegroundColor = value;
            }
        }

        public static string TimeStamp()
        {
            return "[" + NOW.AddMilliseconds((Time32.Now - NOW32).GetHashCode()).ToString("hh:mm:ss") + "]";
        }
    }
}
