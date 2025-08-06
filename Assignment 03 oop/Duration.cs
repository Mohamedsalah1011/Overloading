using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_03_oop
{
    internal class Duration
    {
        public int Hours;
        public int Minutes;
        public int Seconds;

        
        public Duration(int h, int m, int s)
        {
            Hours = h;
            Minutes = m;
            Seconds = s;
        }

        
        public Duration(int totalSeconds)
        {
            Hours = totalSeconds / 3600;
            Minutes = (totalSeconds % 3600) / 60;
            Seconds = totalSeconds % 60;
        }

        public override string ToString()
        {
            string result = "";

            if (Hours > 0)
                result += $"Hours: {Hours}, ";

            if (Minutes > 0 || Hours > 0)
                result += $"Minutes: {Minutes}, ";

            result += $"Seconds: {Seconds}";

            return result;
        }

        public override bool Equals(object obj)
        {
            if (obj is Duration d)
            {
                return Hours == d.Hours && Minutes == d.Minutes && Seconds == d.Seconds;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Hours.GetHashCode() ^ Minutes.GetHashCode() ^ Seconds.GetHashCode();
        }


        ////////////

        public int ToSeconds()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }
        public static Duration operator +(Duration d1, Duration d2)
        {
            int totalSeconds = d1.ToSeconds() + d2.ToSeconds();
            return new Duration(totalSeconds);
        }

       
        public static Duration operator +(Duration d, int seconds)
        {
            return new Duration(d.ToSeconds() + seconds);
        }

        
        public static Duration operator +(int seconds, Duration d)
        {
            return new Duration(d.ToSeconds() + seconds);
        }

        
        public static Duration operator -(Duration d1, Duration d2)
        {
            int totalSeconds = d1.ToSeconds() - d2.ToSeconds();
            return new Duration(totalSeconds);
        }

        
        public static Duration operator ++(Duration d)
        {
            return new Duration(d.ToSeconds() + 60);
        }

        
        public static Duration operator --(Duration d)
        {
            return new Duration(d.ToSeconds() - 60);
        }

        
        public static bool operator >(Duration d1, Duration d2)
        {
            return d1.ToSeconds() > d2.ToSeconds();
        }

        public static bool operator <(Duration d1, Duration d2)
        {
            return d1.ToSeconds() < d2.ToSeconds();
        }

        public static bool operator <=(Duration d1, Duration d2)
        {
            return d1.ToSeconds() <= d2.ToSeconds();
        }

        public static bool operator >=(Duration d1, Duration d2)
        {
            return d1.ToSeconds() >= d2.ToSeconds();
        }

        
        public static bool operator true(Duration d)
        {
            return d.ToSeconds() > 0;
        }

        public static bool operator false(Duration d)
        {
            return d.ToSeconds() <= 0;
        }

        
        public static explicit operator DateTime(Duration d)
        {
            return new DateTime(1, 1, 1, d.Hours, d.Minutes, d.Seconds);
        }



    }
}
