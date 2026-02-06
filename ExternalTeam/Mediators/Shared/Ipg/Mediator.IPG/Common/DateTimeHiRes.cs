using System;
using System.Diagnostics;

namespace Fanap.IPG.Common
{

    public static class DateTimeHiRes
    {
         
        ///reference: https://stackoverflow.com/a/15008836/184572
        
        private static DateTime _startTime;
        private static Stopwatch _stopWatch = null;
        private static TimeSpan _maxIdle = TimeSpan.FromSeconds(10);// این زمان اگر کمتر باشه باعث میشه که موقع گت  کمی بیشتر طول بکشه چون موخواهیم با شانس بیشتری ریست کنیم و خود این تاخیر باعث میشه موقع مولتی ترد هم  کمتر دو تا کال  تکراری بشه  
        //برای همین از مقدار دیفالت 10 ثانیه در آوردیم و کلا هم اگر نباشه تو چند ساعت شاید از سینک خارج بشه استاپ واچ  و همچنین دیتتایم.نو
        //private static readonly object _lockSlim= new object();
        public static DateTime Now
        {
            get
            {
                //lock (_lockSlim)
                //{
                    if (_stopWatch == null || _startTime.Add(_maxIdle) < DateTime.Now)
                        Reset();
                    return _startTime.AddTicks(_stopWatch.Elapsed.Ticks);
                //}
            }
        }

        private static void Reset()
        {
            _startTime = DateTime.Now;
            _stopWatch = Stopwatch.StartNew();
        }

      
        public static long GenerateSmallTicks() =>  DateTimeHiRes.Now.Ticks % 10000000000;
         
    }

}
