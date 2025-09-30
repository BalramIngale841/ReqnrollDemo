using ClosedXML.Excel;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;
using System.IO;
using System.Threading;
using UploadAndDownloadReqnroll.Helpers;

namespace UploadAndDownloadReqnroll.StepDefinitions
{
    [Binding]
    public class UploadAndDownloadExcelFileStepDefinitions
    {
        //Global Variables
        private IWebDriver driver;//driver: Selenium WebDriver instance.
        private string downloadPath = @"C:\Automation\Downloads";//downloadPath: Folder where the Excel file will be downloaded.
        private string fileName = "download.xlsx";//fileName: Expected name of the downloaded file.
        private string filePath => Path.Combine(downloadPath, fileName);//filePath: Full path to the downloaded 

        [BeforeScenario]
        public void Setup()
        {
            //Configures Chrome to automatically download files to your specified folder.
            //Initializes the WebDriver.
            ExtentReportManager.test = ExtentReportManager.extent.CreateTest("Upload and Download Excel File");

            var options = new ChromeOptions();
            options.AddUserProfilePreference("download.default_directory", downloadPath);
            options.AddUserProfilePreference("download.prompt_for_download", false);
            options.AddUserProfilePreference("profile.default_content_settings.popups", 0);
            driver = new ChromeDriver(options);

            ExtentReportManager.test.Log(AventStack.ExtentReports.Status.Info, "Browser launched and download path set.");
        }

        [AfterScenario]
        public void TearDown()
        {
            //Closes the browser.
            //Deletes the downloaded Excel file to avoid stale data in future tests.
            driver.Quit();

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Console.WriteLine("Downloaded file deleted: " + filePath);
            }

            ExtentReportManager.test.Log(AventStack.ExtentReports.Status.Info, "Browser closed and file cleaned up.");
        }

        [Given("I navigate to the upload-download page")]
        public void GivenINavigateToTheUpload_DownloadPage()
        {
            //Opens the target webpage.
            //Logs the navigation status.

            driver.Navigate().GoToUrl("https://rahulshettyacademy.com/upload-download-test/");
            ExtentReportManager.test.Log(AventStack.ExtentReports.Status.Info, "Navigated to upload-download page.");
        }

        [When("I download the Excel file")]
        public void WhenIDownloadTheExcelFile()
        {
            //Waits for the download button.
            //Clicks it.
            //Waits until the file appears in the folder.
            //Throws an error if the file isn't found.

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            IWebElement downloadButton = wait.Until(d => d.FindElement(By.Id("downloadButton")));
            downloadButton.Click();
            Thread.Sleep(3000);

            int waitTime = 0;
            while (!File.Exists(filePath) && waitTime < 10000)
            {
                Thread.Sleep(500);
                waitTime += 500;
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Excel file was not downloaded.");
            }

            ExtentReportManager.test.Log(AventStack.ExtentReports.Status.Pass, "Excel file downloaded successfully.");
        }

        [When("I update the price of {string} to {string}")]
        public void WhenIUpdateThePriceOfTo(string product, string newPrice)
        {
            /*                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      Opens the Excel file.
           Finds the row where fruit_name == "Banana" (Column 2).
           Updates the price (Column 4) to 200.
           Saves the file.             */

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);
                foreach (var row in worksheet.RowsUsed())
                {
                    if (row.Cell(2).GetString().Equals(product, StringComparison.OrdinalIgnoreCase))
                    {
                        row.Cell(4).Value = newPrice;
                        break;
                    }
                }
                workbook.Save();
            }

            ExtentReportManager.test.Log(AventStack.ExtentReports.Status.Pass, $"Updated price of {product} to {newPrice} in Excel.");
        }

        [When("I upload the modified Excel file")]
        public void WhenIUploadTheModifiedExcelFile()
        {
            /* 
                Waits for the file input element.
                Sends the file path directly to it (bypassing the native file picker).
                Waits for upload to complete.    */

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            IWebElement uploadElement = wait.Until(d => d.FindElement(By.Id("fileinput")));
            uploadElement.SendKeys(filePath);
            Thread.Sleep(10000);

            ExtentReportManager.test.Log(AventStack.ExtentReports.Status.Pass, "Uploaded the modified Excel file.");
        }

        [Then("I should see the updated price reflected on the webpage")]
        public void ThenIShouldSeeTheUpdatedPriceReflectedOnTheWebpage()
        {
            var resultText = driver.FindElement(By.XPath("//div[text()='Banana']/../following-sibling::div[2]/div")).Text;
            Assert.IsTrue(resultText.Contains("200"));

            ExtentReportManager.test.Log(AventStack.ExtentReports.Status.Pass, "Verified updated price on webpage.");
        }
    }
}
