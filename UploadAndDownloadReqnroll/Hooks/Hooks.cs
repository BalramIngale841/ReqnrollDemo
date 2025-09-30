using Reqnroll;
using UploadAndDownloadReqnroll.Helpers;
using System;

namespace UploadAndDownloadReqnroll.Hooks
{
    [Binding]
    public sealed class Hooks
    {
        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            ExtentReportManager.InitReport();
            Console.WriteLine("BeforeTestRun: ExtentReport initialized.");
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ExtentReportManager.FlushReport();
            Console.WriteLine("AfterTestRun: ExtentReport flushed.");
        }
    }
}
