using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmnet
{
    internal class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }


        public Duration( int hours  ,int munites,int seconds )
        {
            Hours = hours ;
            Minutes = munites ;
            Seconds = seconds;
        }
        public Duration(int totalSeconds)
        {
            Hours = totalSeconds / 3600;
            Minutes = (totalSeconds % 3600) / 60;
            Seconds = totalSeconds % 60;
        }

        public override string ToString()
        {
            return  $"Hours :{Hours} , minutes:{Minutes} , seconds:{Seconds}";
        }


        private  int GetTotalSEconds()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }


        public static Duration operator + (Duration a, Duration b) {

            int totalSeconds = a.GetTotalSEconds() + b.GetTotalSEconds();
            return new Duration(totalSeconds);
        
        
        }
        public static Duration operator +(Duration d1, int seconds)
        {
            int totalSeconds = d1.GetTotalSEconds() + seconds;
            return new Duration(totalSeconds);
        }


        public static Duration operator +(int seconds, Duration d1) { 
        
         int totalSeconds = seconds+d1.GetTotalSEconds();
            return new Duration(totalSeconds);
        
        }


        public static Duration operator  -( Duration d1 ,Duration d2)
        {
            int totalSeconds = d1.GetTotalSEconds() - d2.GetTotalSEconds();
            totalSeconds = Math.Max(0, totalSeconds);
            return new Duration(totalSeconds);
        }


        public static Duration operator ++(Duration d)
        {
            d.Minutes += 60;
          
            return d;
        }

        public static Duration operator --(Duration d)
        {
            d.Minutes -= 60;

            return d;
        }

        public static bool operator >(Duration d1, Duration d2)
        {
            return d1.GetTotalSEconds() > d2.GetTotalSEconds();
        }

        public static bool operator <(Duration d1, Duration d2)
        {
            return d1.GetTotalSEconds() < d2.GetTotalSEconds();
        }
    }
}
