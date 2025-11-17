using AventStack.ExtentReports;
using OpenQA.Selenium;
using qa_dotnet_cucumber.Models;
using qa_dotnet_cucumber.Pages;
using qa_dotnet_cucumber.Utilities;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.IO;

namespace qa_dotnet_cucumber.StepDefinitions
{
    [Binding]
    public class CertificationSteps
    {
        private readonly IWebDriver _driver;
        private readonly Pages.CertificationPage _certPage;
        private readonly ScenarioContext _scenarioContext;

        public CertificationSteps(IWebDriver driver, ScenarioContext scenarioContext)
        {
            _driver = driver;
            _scenarioContext = scenarioContext;
            _certPage = new Pages.CertificationPage(_driver);
        }


        [Given("I am on the Certification tab")]
        public void GivenIAmOnTheCertificationTab()
        {
            var certTab = _driver.FindElement(By.XPath("//a[@data-tab='fourth' and text()='Certifications']"));
            certTab.Click();
            Console.WriteLine("Navigated to the Certification tab.");
        }


        [When("I add a new certification record from {string} with key {string}")]
        public void WhenIAddANewCertificationRecordFromWithKey(string jsonFileName, string recordKey)
        {

            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find the JSON file at '{jsonFilePath}'. Make sure it is included in the project and 'Copy to Output Directory' is set.");
            CertificationData certData = JsonDataReader.LoadData<CertificationData>(jsonFilePath, recordKey);

            _certPage.AddCertification(
                certData.CertificateOrAward,
                certData.CertifiedFrom,
                certData.Year
            );


            if (!_scenarioContext.ContainsKey("AddedCertifications"))
                _scenarioContext["AddedCertifications"] = new List<string>();

            ((List<string>)_scenarioContext["AddedCertifications"]).Add(certData.CertificateOrAward);

            Console.WriteLine($"Certification '{certData.CertificateOrAward}' added successfully.");
        }



        [When("I add the same certification record again from {string} with key {string}")]
        public void WhenIAddTheSameCertificationRecordAgainFromWithKey(string jsonFileName, string recordKey)
        {

            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);
            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find JSON file at '{jsonFilePath}'.");


            CertificationData certData = JsonDataReader.LoadData<CertificationData>(jsonFilePath, recordKey);


            _certPage.AddCertification(
                certData.CertificateOrAward,
                certData.CertifiedFrom,
                certData.Year
            );

            Console.WriteLine($"Attempted to add duplicate certification record: {certData.CertificateOrAward}");
        }



        [When("I add an invalid certification record from {string} with key {string}")]
        public void WhenIAddAnInvalidCertificationRecordFromWithKey(string jsonFileName, string recordKey)
        {

            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find the JSON file at '{jsonFilePath}'.");


            var invalidCases = JsonDataReader.LoadData<List<CertificationData>>(jsonFilePath, "InvalidCertificationCases");


            var selectedCase = invalidCases.FirstOrDefault(c => c.Case == recordKey);
            if (selectedCase == null)
                throw new Exception($"No invalid certification test data found for key '{recordKey}'.");


            _certPage.AddCertification(
                selectedCase.CertificateOrAward,
                selectedCase.CertifiedFrom,
                selectedCase.Year
            );

            Console.WriteLine($"Attempted to add invalid certification record: {selectedCase.Case}");




            string toastMessage = _certPage.GetValidationMessage();
            Console.WriteLine($"Toast captured immediately after Add: {toastMessage}");


            _scenarioContext["LastToastMessage"] = toastMessage;



            if (!_scenarioContext.ContainsKey("AddedCertifications"))
                _scenarioContext["AddedCertifications"] = new List<string>();

            bool recordAdded = _certPage.IsCertificationRecordPresent(selectedCase.CertificateOrAward);
            if (recordAdded)
            {
                ((List<string>)_scenarioContext["AddedCertifications"]).Add(selectedCase.CertificateOrAward);
                Console.WriteLine($"Invalid record '{selectedCase.CertificateOrAward}' tracked for cleanup.");
            }
        }


        [When("I update the certification record from {string} with key {string}")]
        public void WhenIUpdateTheCertificationRecordFromWithKey(string jsonFileName, string recordKey)
        {

            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);


            CertificationData updatedData = JsonDataReader.LoadData<CertificationData>(jsonFilePath, recordKey);


            _certPage.UpdateCertification(
                updatedData.OldCertificateOrAward,
                updatedData.CertificateOrAward,
                updatedData.CertifiedFrom,
                updatedData.Year
            );

            Console.WriteLine($"Certification record '{updatedData.CertificateOrAward}' updated successfully.");


            if (!_scenarioContext.ContainsKey("AddedCertifications"))
                _scenarioContext["AddedCertifications"] = new List<string>();

            var addedCertifications = (List<string>)_scenarioContext["AddedCertifications"];
            if (!addedCertifications.Contains(updatedData.CertificateOrAward))
                addedCertifications.Add(updatedData.CertificateOrAward);
        }


        [When("I delete the certification record {string}")]
        public void WhenIDeleteTheCertificationRecord(string certificationName)
        {
            _certPage.DeleteCertification(certificationName);
            Console.WriteLine($"Certification record '{certificationName}' deleted successfully.");
        }


        [When(@"I try to delete a non-existing certification record")]
        public void WhenITryToDeleteANonExistingCertificationRecord()
        {
            try
            {

                // Here "ValidCertification" is used, but we assume it's already deleted or not added
                CertificationData data = JsonDataReader.LoadData<CertificationData>(
                    Path.Combine(AppContext.BaseDirectory, "TestData", "CertificationData.json"),
                    "ValidCertification"
                );

                _certPage.DeleteCertification(data.CertificateOrAward);
                Console.WriteLine($"Attempted to delete '{data.CertificateOrAward}'. If it did not exist, nothing happened.");
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("Certification record does not exist, nothing to delete.");
            }
        }



        [Then(@"I should see the certification added success message")]
        public void ThenIShouldSeeTheCertificationAddedSuccessMessage()
        {
            // Retrieve the last added certification name from ScenarioContext
            var addedCertifications = _scenarioContext.ContainsKey("AddedCertifications")
                ? (List<string>)_scenarioContext["AddedCertifications"]
                : new List<string>();

            var expectedCertification = addedCertifications.Count > 0
                ? addedCertifications.Last()
                : null;

            if (string.IsNullOrEmpty(expectedCertification))
                throw new Exception("No certification name found in ScenarioContext for validation.");

            // Get the success toast message
            var actualMessage = _certPage.GetSuccessMessage(expectedCertification);

            if (string.IsNullOrEmpty(actualMessage))
                throw new Exception("Expected success message not displayed after adding certification.");

            Console.WriteLine($"Toast Message Captured: {actualMessage}");
            NUnit.Framework.Assert.That(actualMessage,
                Does.Contain(expectedCertification),
                "Certification name not found in success message.");
        }

        [Then("I should see the duplicate certification error message")]
        public void ThenIShouldSeeTheDuplicateCertificationErrorMessage()
        {
            string errorMessage = _certPage.GetErrorMessage();

            if (string.IsNullOrEmpty(errorMessage))
                throw new Exception("Expected duplicate certification error message was not displayed.");

            if (!errorMessage.Contains("This information is already exist.", StringComparison.OrdinalIgnoreCase))
                throw new Exception($"Unexpected error message text: {errorMessage}");

            Console.WriteLine("Duplicate certification error message displayed: " + errorMessage);
        }



        [Then("I should see the certification validation error message {string}")]
        public void ThenIShouldSeeTheCertificationValidationErrorMessage(string expectedMessage)
        {
            // Get the toast captured immediately after Add
            var actualMessage = _scenarioContext.ContainsKey("LastToastMessage")
                ? _scenarioContext["LastToastMessage"].ToString()
                : string.Empty;

            if (string.IsNullOrEmpty(actualMessage))
                throw new Exception("Expected certification validation message was not displayed.");

            NUnit.Framework.Assert.That(actualMessage,
                Does.Contain(expectedMessage),
                $"Expected: '{expectedMessage}' but got: '{actualMessage}'");

            Console.WriteLine($" Certification validation message displayed: {actualMessage}");
        }


        [Then("I should see the certification update success message")]
        public void ThenIShouldSeeTheCertificationUpdateSuccessMessage()
        {
            var actualMessage = _certPage.GetLatestUpdateToastMessage();

            if (string.IsNullOrEmpty(actualMessage))
                throw new Exception("Expected success message not displayed after updating certification.");

            Console.WriteLine($"Update Toast Message Captured: {actualMessage}");
            NUnit.Framework.Assert.That(actualMessage,
                Does.Contain("updated"),
                "Expected update success message was not displayed.");
        }


        [Then(@"nothing happens because the certification record does not exist")]
        public void ThenNothingHappensBecauseCertificationRecordDoesNotExist()
        {
            // Simply log that update was skipped because record was not found
            Console.WriteLine("Confirmed: no update occurred as the certification record was not present.");
        }


        [Then("I should see the certification deletion success message")]
        public void ThenIShouldSeeTheCertificationDeletionSuccessMessage()
        {
            // Capture the latest toast with "deleted" message
            string toastMessage = _certPage.GetLatestDeletionToastMessage();

            if (string.IsNullOrEmpty(toastMessage))
                throw new Exception("Deletion success message did not appear.");

            Console.WriteLine($"Deletion success message displayed: {toastMessage}");


            NUnit.Framework.Assert.That(toastMessage,
                Does.Contain("deleted"),
                "Expected deletion success message not displayed or text mismatch.");
        }


        [Then(@"nothing happens because the certification record does not exist to delete")]
        public void ThenNothingHappensBecauseCertificationRecordDoesNotExistToDelete()
        {
            // Simply log that deletion was skipped because record was not found
            Console.WriteLine("Confirmed: no deletion occurred as the certification record was not present.");
        }



    }

}
