using System;
using System.Collections.Generic;
using System.Text;

namespace DelegateApplication1
{
    public delegate void WorkPerformHandler(int hours, string workType);
    public delegate void WorkCompleteHandler(string workType);
    public class Worker
    {
        public void DoWork(int hours, string workType, WorkPerformHandler del1, WorkCompleteHandler del2)
        {
            //del1 = null;
            //del2 = null;
            // do work and notify the consumer per hour
            for(int i = 0; i<hours; i++)
            {
                Thread.Sleep(1000);
                del1(i + 1, workType);
            }

            // after completeing work notify the consumer
            del2(workType);
        }

        public static void Worker_WorkPerformed(int hours, string workType)
        {
            Console.WriteLine($"{hours} Hours completed for {workType}");
        }

        public static void Worker_WorkCompleted(string workType)
        {
            Console.WriteLine($"{workType} work compeleted");
        }
    }
}
