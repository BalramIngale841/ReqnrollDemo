using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;

namespace UploadAndDownloadReqnroll.Helpers
{
    public static class ExtentReportManager
    {
        public static ExtentReports extent;
        public static ExtentTest test;

        public static void InitReport()
        {
            string reportPath = @"C:\Automation\Reports\ExtentReport.html";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

            var htmlReporter = new ExtentHtmlReporter(reportPath);
            htmlReporter.Config.DocumentTitle = "Automation Test Report";
            htmlReporter.Config.ReportName = "Upload & Download Test Results";

            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
            extent.AddSystemInfo("Environment", "QA");
            extent.AddSystemInfo("Tester", "Balram Ingale");

            Console.WriteLine("ExtentReport initialized at: " + reportPath);
        }

        public static void FlushReport()
        {
            extent.Flush();
            Console.WriteLine("ExtentReport flushed and saved.");
        }
    }
}
