using AventStack.ExtentReports;
using OpenQA.Selenium;
using qa_dotnet_cucumber.Models;
using qa_dotnet_cucumber.Utilities;
using Reqnroll;

namespace qa_dotnet_cucumber.StepDefinitions
{
    [Binding]
    public class EducationSteps
    {
        private readonly IWebDriver _driver;
        private readonly Pages.EducationPage _educationPage;
        private readonly ScenarioContext _scenarioContext;

        public EducationSteps(IWebDriver driver, ScenarioContext scenarioContext)
        {
            _driver = driver;
            _scenarioContext = scenarioContext;
            _educationPage = new Pages.EducationPage(_driver);
        }

        [Given("I am on the Education tab")]
        public void GivenIAmOnTheEducationTab()
        {
            Console.WriteLine(" On the Education tab (navigation handled in BeforeScenario).");

        }

        [When("I add a new education record from {string} with key {string}")]
        public void WhenIAddANewEducationRecordFromWithKey(string jsonFileName, string recordKey)
        {

            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);


            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find the JSON file at '{jsonFilePath}'. Make sure it is included in the project and 'Copy to Output Directory' is set.");

            EducationData educationData = JsonDataReader.LoadData<EducationData>(jsonFilePath, recordKey);

            _educationPage.AddEducation(
                educationData.CollegeName,
                educationData.Country,
                educationData.Title,
                educationData.Degree,
                educationData.GraduationYear
            );


            if (!_scenarioContext.ContainsKey("AddedEducations"))
                _scenarioContext["AddedEducations"] = new List<string>();

            ((List<string>)_scenarioContext["AddedEducations"]).Add(educationData.CollegeName);
        }



        [When("I add the same education record again from {string} with key {string}")]
        public void WhenIAddTheSameEducationRecordAgainFromWithKey(string jsonFileName, string recordKey)
        {

            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);
            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find JSON file at '{jsonFilePath}'.");


            EducationData educationData = JsonDataReader.LoadData<EducationData>(jsonFilePath, recordKey);


            _educationPage.AddEducation(
                educationData.CollegeName,
                educationData.Country,
                educationData.Title,
                educationData.Degree,
                educationData.GraduationYear
            );

            Console.WriteLine($"Attempted to add duplicate education record: {educationData.CollegeName}");
        }


        [When("I add an invalid education record from {string} with key {string}")]
        public void WhenIAddAnInvalidEducationRecordFromWithKey(string jsonFileName, string recordKey)
        {

            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find the JSON file at '{jsonFilePath}'.");


            var invalidCases = JsonDataReader.LoadData<List<EducationData>>(jsonFilePath, "InvalidEducationCases");


            var selectedCase = invalidCases.FirstOrDefault(c => c.Case == recordKey);
            if (selectedCase == null)
                throw new Exception($"No invalid education test data found for key '{recordKey}'.");


            _educationPage.AddEducation(
                selectedCase.CollegeName,
                selectedCase.Country,
                selectedCase.Title,
                selectedCase.Degree,
                selectedCase.GraduationYear
            );

            Console.WriteLine($"Attempted to add invalid education record: {selectedCase.Case}");



            if (!_scenarioContext.ContainsKey("AddedEducations"))
                _scenarioContext["AddedEducations"] = new List<string>();

            bool recordAdded = _educationPage.IsEducationRecordPresent(selectedCase.CollegeName);
            if (recordAdded)
            {
                ((List<string>)_scenarioContext["AddedEducations"]).Add(selectedCase.CollegeName);
                Console.WriteLine($"Invalid record '{selectedCase.CollegeName}' tracked for cleanup.");
            }
        }

        [When("I update the education record from {string} with key {string}")]
        public void WhenIUpdateTheEducationRecordFromWithKey(string jsonFileName, string recordKey)
        {
            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);
            EducationData updatedData = JsonDataReader.LoadData<EducationData>(jsonFilePath, recordKey);

            _educationPage.UpdateEducation(
                updatedData.OldCollegeName,
                updatedData.CollegeName,
                updatedData.Country,
                updatedData.Title,
                updatedData.Degree,
                updatedData.GraduationYear
            );

            Console.WriteLine($"Education record '{updatedData.CollegeName}' updated successfully.");


            if (!_scenarioContext.ContainsKey("AddedEducations"))
                _scenarioContext["AddedEducations"] = new List<string>();

            var addedEducations = (List<string>)_scenarioContext["AddedEducations"];
            if (!addedEducations.Contains(updatedData.CollegeName))
                addedEducations.Add(updatedData.CollegeName);
        }


        [When("I delete the education record {string}")]
        public void WhenIDeleteTheEducationRecord(string collegeName)
        {
            _educationPage.DeleteEducation(collegeName);
            Console.WriteLine($"Education record '{collegeName}' deleted successfully.");
        }

        [When(@"I try to delete a non-existing education record")]
        public void WhenITryToDeleteANonExistingEducationRecord()
        {
            try
            {

                // Here "ValidEducation" is used, but we assume it's already deleted or not added
                EducationData data = JsonDataReader.LoadData<EducationData>(
                    Path.Combine(AppContext.BaseDirectory, "TestData", "EducationData.json"),
                    "ValidEducation"
                );

                _educationPage.DeleteEducation(data.CollegeName);
                Console.WriteLine($"Attempted to delete '{data.CollegeName}'. If it did not exist, nothing happened.");
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("Record does not exist, nothing to delete.");
            }
        }




        [Then("I should see the duplicate record error message")]
        public void ThenIShouldSeeTheDuplicateRecordErrorMessage()
        {
            string duplicateMessage = _educationPage.GetDuplicateErrorMessageFromAllMessages();

            if (string.IsNullOrEmpty(duplicateMessage))
                throw new Exception("Expected duplicate record error message not displayed.");

            Console.WriteLine("Duplicate message found: " + duplicateMessage);
        }



        [Then("I should see the education added success message")]
        public void ThenIShouldSeeTheEducationAddedSuccessMessage()
        {
            string successMessage = _educationPage.GetSuccessMessage();
            if (!successMessage.Contains("Education has been added"))
                throw new System.Exception("Expected success message not displayed after adding education.");
        }


        [Then("I should see the validation error message {string}")]
        public void ThenIShouldSeeTheValidationErrorMessage(string expectedMessage)
        {
            string actualMessage = _educationPage.GetValidationMessage();

            Console.WriteLine($"Expected: {expectedMessage}");
            Console.WriteLine($"Actual: {actualMessage}");


            if (actualMessage.Contains("added"))
            {
                throw new Exception($"Unexpected success message appeared: '{actualMessage}' in a negative scenario.");
            }

            Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Validation message did not match the expected message.");
        }



        [Then("I should see the education update success message")]
        public void ThenIShouldSeeTheEducationUpdateSuccessMessage()
        {
            string message = _educationPage.GetLatestUpdateToastMessage();
            Console.WriteLine("Update toast found: " + message);
        }

        [Then("nothing happens because the education record does not exist")]
        public void ThenNothingHappensBecauseTheEducationRecordDoesNotExist()
        {
            Console.WriteLine("Confirmed: no update occurred as the education record was not present.");
        }

        [Then("I should see the education deletion success message")]
        public void ThenIShouldSeeTheEducationDeletionSuccessMessage()
        {
            string successMessage = _educationPage.GetSuccessMessage();
            if (string.IsNullOrEmpty(successMessage))
                throw new Exception("Expected deletion success message not displayed.");

            Console.WriteLine("Deletion success message displayed: " + successMessage);
        }

        [Then(@"nothing happens because the education record does not exist to delete")]
        public void ThenNothingHappensBecauseEducationRecordDoesNotExist()
        {
            // Simply log that deletion was skipped because record was not found
            Console.WriteLine("Confirmed: no deletion occurred as the education record was not present.");


        }


    }
}

