Feature: Add Education
  As a registered user
  I want to add my education details
  So that they are displayed on my profile

 
# -----------------------
# ADD EDUCATION SCENARIO
# -----------------------
 
 
# Positive Test - Valid Input 
 

@Education @Add
Scenario: Successfully add a new education record
  Given I am on the Education tab
  When I add a new education record from "EducationData.json" with key "ValidEducation"
  Then I should see the education added success message


 # Negative Test - Valid Input 


@Education @Add @Negative @Valid
Scenario: Add duplicate education record should show error message
  Given I am on the Education tab
  When I add a new education record from "EducationData.json" with key "ValidEducation"
  And I add the same education record again from "EducationData.json" with key "ValidEducation"
  Then I should see the duplicate record error message


 # Negative Test - Invalid Input 


@Education @Add @Negative @Invalid
Scenario Outline: Add invalid education records
   Given I am on the Education tab
   When I add an invalid education record from "EducationData.json" with key "<TestCase>"
   Then I should see the validation error message "<ExpectedMessage>"

    Examples:
      | TestCase                  | ExpectedMessage                                         |
      | NumericUniversity          | University name cannot contain numbers                 |
      | NumericDegree              | Degree name cannot contain numbers                     |
      | SpecialCharUniversity      | University name cannot contain special characters      |
      | SpecialCharDegree          | Degree name cannot contain special characters          |
      | MaxLengthFields            | University/Degree cannot exceed 500 characters         |
      | MissingAnyField            | Please enter all the fields                            |




# Negative Test - Destructive Input


@Education @Add @Negative @Destructive
Scenario Outline: Add destructive education records
   Given I am on the Education tab
   When I add an invalid education record from "EducationData.json" with key "<TestCase>"
   Then I should see the validation error message "<ExpectedMessage>"

    Examples:
      | TestCase      | ExpectedMessage                        |
      | XSSDegree     | Please enter a valid Degree name       |
      | SQLUniversity | Please enter a valid university name  |



# -------------------------
# UPDATE EDUCATION SCENARIO
# -------------------------


# Positive Test - Valid Input 


@Education @Update @Valid
Scenario: Successfully update an existing education record
  Given I am on the Education tab
  When I add a new education record from "EducationData.json" with key "ValidEducation"
  And I update the education record from "EducationData.json" with key "ValidUpdatedEducation"
  Then I should see the education update success message


# Negative Test - Valid Input 


@Education @Update @Negative
Scenario: Attempt to update a non-existing education record
    Given I am on the Education tab
    When I update the education record from "EducationData.json" with key "ValidUpdatedEducation"
    Then nothing happens because the education record does not exist



# -------------------------
# DELETE EDUCATION SCENARIO
# -------------------------


# Positive Test - Valid Input 


@Education @Delete @Positive @Valid
Scenario: Successfully delete an existing education record
  Given I am on the Education tab
  When I add a new education record from "EducationData.json" with key "ValidEducation"
  And I delete the education record "Auckland University of Technology"
  Then I should see the education deletion success message


# Negative Test - Valid Input 


@Education @Delete @Negative @Valid
Scenario: Attempt to delete a non-existing education record
    Given I am on the Education tab
    When I try to delete a non-existing education record
    Then nothing happens because the education record does not exist to delete


