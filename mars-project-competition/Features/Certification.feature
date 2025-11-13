Feature: Add Certification
  As a registered user
  I want to add my certifications
  So that they are displayed on my profile

# --------------------------
# ADD CERTIFICATION SCENARIO
# --------------------------


# Positive Test - Valid Input


@Certification @Add
Scenario: Successfully add a new certification record
   Given I am on the Certification tab
   When I add a new certification record from "CertificationData.json" with key "ValidCertification"
   Then I should see the certification added success message


# Negative Test - Valid Input


@Certification @Add @Negative @Valid
Scenario Outline: Add duplicate certification record with different case should show error message
  Given I am on the Certification tab
  When I add a new certification record from "CertificationData.json" with key "ValidCertification"
  And I add the same certification record again from "CertificationData.json" with key "<DuplicateKey>"
  Then I should see the duplicate certification error message

  Examples:
    | DuplicateKey           |
    | UpperCaseCertification |
    | LowerCaseCertification |
    | ValidCertification     |



# Negative Test - Invalid Input


@Certification @Add @Negative @Invalid
Scenario Outline: Add invalid certification records
    Given I am on the Certification tab
    When I add an invalid certification record from "CertificationData.json" with key "<TestCase>"
    Then I should see the certification validation error message "<ExpectedMessage>"

    Examples:
      | TestCase                 | ExpectedMessage                                      |
      | NumericCertificate        | Certificate name cannot contain numbers             |
      | NumericCertifiedFrom      | Certified From cannot contain numbers               |
      | SpecialCharCertificate    | Certificate name cannot contain special characters  |
      | SpecialCharCertifiedFrom  | Certified From cannot contain special characters    |
      | MaxLengthFields           | Certificate/Certified From cannot exceed 100 chars  |
      | MissingAnyField           | Please enter Certification Name, Certification From and Certification Year                         |



# Negative Test - Destructive Input


@Certification @Add @Negative @Destructive
Scenario Outline: Add destructive Certification records
   Given I am on the Certification tab
   When I add an invalid certification record from "CertificationData.json" with key "<TestCase>"
   Then I should see the certification validation error message "<ExpectedMessage>"

    Examples:
      | TestCase           | ExpectedMessage                        |
      | XSSCertificate     | Please enter a valid Degree name       |
      | SQLCertifiedFrom   | Please enter a valid university name   |




# -----------------------------
# UPDATE CERTIFICATION SCENARIO
# -----------------------------


# Positive Test - Valid Input


@Certification @Update @Valid
Scenario: Successfully update an existing certification record
  Given I am on the Certification tab
  When I add a new certification record from "CertificationData.json" with key "ValidCertification"
  And I update the certification record from "CertificationData.json" with key "ValidUpdatedCertification"
  Then I should see the certification update success message


# Negative Test - Valid Input


@Certification @Update @Negative 
Scenario: Attempt to update a non-existing certification record
  Given I am on the Certification tab
  When I update the certification record from "CertificationData.json" with key "ValidUpdatedCertification"
  Then nothing happens because the certification record does not exist



# -----------------------------
# DELETE CERTIFICATION SCENARIO
# -----------------------------


# Positive Test - Valid Input


@Certification @Delete @Positive @Valid
Scenario: Successfully delete an existing certification record
  Given I am on the Certification tab
  When I add a new certification record from "CertificationData.json" with key "ValidCertification"
  And I delete the certification record "AWS Solutions Architect"
  Then I should see the certification deletion success message


# Negative Test - Valid Input


@Certification @Delete @Negative @Valid
Scenario: Attempt to delete a non-existing certification record
  Given I am on the Certification tab
  When I try to delete a non-existing certification record
  Then nothing happens because the certification record does not exist to delete


