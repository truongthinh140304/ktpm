using OrganizationManagement.Business;
using OrganizationManagement.Data;
using OrganizationManagement.Models;

namespace OrganizationManagement.Tests
{
    /// <summary>
    /// Test class for Organization functionality
    /// Contains at least 15 test cases as required
    /// </summary>
    public class OrganizationTests
    {
        private readonly OrganizationValidator _validator;
        private readonly OrganizationRepository _repository;
        private readonly OrganizationService _service;

        public OrganizationTests()
        {
            _validator = new OrganizationValidator();
            _repository = new OrganizationRepository();
            _service = new OrganizationService();

            // Initialize database for testing
            DatabaseHelper.InitializeDatabase();
        }

        /// <summary>
        /// Run all test cases
        /// </summary>
        public void RunAllTests()
        {
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("ORGANIZATION MANAGEMENT - TEST EXECUTION REPORT");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine($"Execution Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();

            var results = new List<TestResult>();

            // Test valid data
            results.Add(TC001_ValidData_AllFieldsFilled());
            results.Add(TC002_ValidData_OnlyRequiredFields());
            results.Add(TC003_ValidData_OrgNameMinLength());
            results.Add(TC004_ValidData_OrgNameMaxLength());

            // Test invalid data - OrgName
            results.Add(TC005_InvalidData_OrgNameEmpty());
            results.Add(TC006_InvalidData_OrgNameTooShort());
            results.Add(TC007_InvalidData_OrgNameTooLong());

            // Test duplicate OrgName
            results.Add(TC008_DuplicateOrgName_ExactMatch());
            results.Add(TC009_DuplicateOrgName_CaseInsensitive());

            // Test Email validation
            results.Add(TC010_InvalidEmail_NoAtSymbol());
            results.Add(TC011_InvalidEmail_NoDomain());
            results.Add(TC012_ValidEmail_CorrectFormat());

            // Test Phone validation
            results.Add(TC013_InvalidPhone_TooShort());
            results.Add(TC014_InvalidPhone_TooLong());
            results.Add(TC015_InvalidPhone_ContainsLetters());
            results.Add(TC016_ValidPhone_CorrectFormat());

            // Test boundary
            results.Add(TC017_BoundaryTest_Phone9Digits());
            results.Add(TC018_BoundaryTest_Phone12Digits());

            // Print summary
            PrintTestSummary(results);
        }

        #region Test Cases - Valid Data

        /// <summary>
        /// TC001: Test with all valid fields filled
        /// </summary>
        public TestResult TC001_ValidData_AllFieldsFilled()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC001",
                Description = "Save organization with all valid fields filled",
                InputData = "OrgName='Test Company ABC', Address='123 Main St', Phone='0123456789', Email='test@company.com'",
                ExpectedResult = "Validation passes, data is valid",
                Steps = "1. Enter all fields with valid data\n2. Click Save button"
            };

            try
            {
                var org = new Organization("Test Company ABC", "123 Main St", "0123456789", "test@company.com");
                var result = _validator.Validate(org);

                testCase.ActualResult = result.IsValid ? "Validation passed" : $"Validation failed: {string.Join(", ", result.Errors.Values)}";
                testCase.Status = result.IsValid ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC002: Test with only required fields
        /// </summary>
        public TestResult TC002_ValidData_OnlyRequiredFields()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC002",
                Description = "Save organization with only required field (OrgName)",
                InputData = "OrgName='Minimal Company', Address=null, Phone=null, Email=null",
                ExpectedResult = "Validation passes, data is valid",
                Steps = "1. Enter only OrgName\n2. Leave optional fields empty\n3. Click Save"
            };

            try
            {
                var org = new Organization("Minimal Company", null, null, null);
                var result = _validator.Validate(org);

                testCase.ActualResult = result.IsValid ? "Validation passed" : $"Validation failed: {string.Join(", ", result.Errors.Values)}";
                testCase.Status = result.IsValid ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC003: Test OrgName with minimum length (3 characters)
        /// </summary>
        public TestResult TC003_ValidData_OrgNameMinLength()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC003",
                Description = "Test OrgName with minimum valid length (3 characters)",
                InputData = "OrgName='ABC'",
                ExpectedResult = "Validation passes",
                Steps = "1. Enter OrgName with exactly 3 characters\n2. Click Save"
            };

            try
            {
                var org = new Organization { OrgName = "ABC" };
                var result = _validator.Validate(org);

                testCase.ActualResult = result.IsValid ? "Validation passed" : $"Validation failed: {string.Join(", ", result.Errors.Values)}";
                testCase.Status = result.IsValid ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC004: Test OrgName with maximum length (255 characters)
        /// </summary>
        public TestResult TC004_ValidData_OrgNameMaxLength()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC004",
                Description = "Test OrgName with maximum valid length (255 characters)",
                InputData = "OrgName='A' x 255 times",
                ExpectedResult = "Validation passes",
                Steps = "1. Enter OrgName with exactly 255 characters\n2. Click Save"
            };

            try
            {
                var org = new Organization { OrgName = new string('A', 255) };
                var result = _validator.Validate(org);

                testCase.ActualResult = result.IsValid ? "Validation passed" : $"Validation failed: {string.Join(", ", result.Errors.Values)}";
                testCase.Status = result.IsValid ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        #endregion

        #region Test Cases - Invalid OrgName

        /// <summary>
        /// TC005: Test with empty OrgName
        /// </summary>
        public TestResult TC005_InvalidData_OrgNameEmpty()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC005",
                Description = "Test with empty OrgName (required field)",
                InputData = "OrgName='' (empty)",
                ExpectedResult = "Validation fails with error: 'Organization Name is required'",
                Steps = "1. Leave OrgName empty\n2. Click Save\n3. Verify error message"
            };

            try
            {
                var org = new Organization { OrgName = "" };
                var result = _validator.Validate(org);

                bool hasCorrectError = !result.IsValid && result.Errors.ContainsKey("OrgName");
                testCase.ActualResult = hasCorrectError ? "Validation failed with correct error" : "Unexpected result";
                testCase.Status = hasCorrectError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC006: Test with OrgName too short (2 characters)
        /// </summary>
        public TestResult TC006_InvalidData_OrgNameTooShort()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC006",
                Description = "Test OrgName with less than minimum length (2 characters)",
                InputData = "OrgName='AB'",
                ExpectedResult = "Validation fails with error about minimum length",
                Steps = "1. Enter OrgName with 2 characters\n2. Click Save\n3. Verify error message"
            };

            try
            {
                var org = new Organization { OrgName = "AB" };
                var result = _validator.Validate(org);

                bool hasCorrectError = !result.IsValid && result.Errors.ContainsKey("OrgName");
                testCase.ActualResult = hasCorrectError ? "Validation failed with correct error" : "Unexpected result";
                testCase.Status = hasCorrectError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC007: Test with OrgName too long (256 characters)
        /// </summary>
        public TestResult TC007_InvalidData_OrgNameTooLong()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC007",
                Description = "Test OrgName exceeding maximum length (256 characters)",
                InputData = "OrgName='A' x 256 times",
                ExpectedResult = "Validation fails with error about maximum length",
                Steps = "1. Enter OrgName with 256 characters\n2. Click Save\n3. Verify error message"
            };

            try
            {
                var org = new Organization { OrgName = new string('A', 256) };
                var result = _validator.Validate(org);

                bool hasCorrectError = !result.IsValid && result.Errors.ContainsKey("OrgName");
                testCase.ActualResult = hasCorrectError ? "Validation failed with correct error" : "Unexpected result";
                testCase.Status = hasCorrectError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        #endregion

        #region Test Cases - Duplicate OrgName

        /// <summary>
        /// TC008: Test duplicate OrgName (exact match)
        /// </summary>
        public TestResult TC008_DuplicateOrgName_ExactMatch()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC008",
                Description = "Test saving duplicate OrgName (exact match)",
                InputData = "OrgName='Duplicate Test Company' (already exists)",
                ExpectedResult = "Error: 'Organization Name already exists'",
                Steps = "1. Save organization 'Duplicate Test Company'\n2. Try to save again with same name\n3. Verify error"
            };

            try
            {
                // First, add an organization
                var org1 = new Organization { OrgName = "Duplicate Test Company " + Guid.NewGuid().ToString().Substring(0, 8) };
                _repository.Add(org1);

                // Check if duplicate is detected
                bool exists = _repository.IsOrgNameExists(org1.OrgName);

                testCase.ActualResult = exists ? "Duplicate detected correctly" : "Duplicate not detected";
                testCase.Status = exists ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC009: Test duplicate OrgName (case insensitive)
        /// </summary>
        public TestResult TC009_DuplicateOrgName_CaseInsensitive()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC009",
                Description = "Test duplicate OrgName detection is case-insensitive",
                InputData = "Existing: 'Test Company', New: 'TEST COMPANY'",
                ExpectedResult = "Error: 'Organization Name already exists'",
                Steps = "1. Save 'Test Company'\n2. Try to save 'TEST COMPANY'\n3. Verify case-insensitive duplicate check"
            };

            try
            {
                string uniqueSuffix = Guid.NewGuid().ToString().Substring(0, 8);
                var org1 = new Organization { OrgName = "Case Test " + uniqueSuffix };
                _repository.Add(org1);

                // Check with different case
                bool exists = _repository.IsOrgNameExists("CASE TEST " + uniqueSuffix);

                testCase.ActualResult = exists ? "Case-insensitive duplicate detected" : "Case-insensitive check not working";
                testCase.Status = exists ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        #endregion

        #region Test Cases - Email Validation

        /// <summary>
        /// TC010: Test invalid email (no @ symbol)
        /// </summary>
        public TestResult TC010_InvalidEmail_NoAtSymbol()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC010",
                Description = "Test invalid email format (missing @ symbol)",
                InputData = "Email='testcompany.com'",
                ExpectedResult = "Validation fails with email format error",
                Steps = "1. Enter email without @ symbol\n2. Click Save\n3. Verify error"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Email = "testcompany.com" };
                var result = _validator.Validate(org);

                bool hasEmailError = !result.IsValid && result.Errors.ContainsKey("Email");
                testCase.ActualResult = hasEmailError ? "Email validation failed correctly" : "Email validation did not catch error";
                testCase.Status = hasEmailError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC011: Test invalid email (no domain)
        /// </summary>
        public TestResult TC011_InvalidEmail_NoDomain()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC011",
                Description = "Test invalid email format (missing domain)",
                InputData = "Email='test@'",
                ExpectedResult = "Validation fails with email format error",
                Steps = "1. Enter email without domain\n2. Click Save\n3. Verify error"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Email = "test@" };
                var result = _validator.Validate(org);

                bool hasEmailError = !result.IsValid && result.Errors.ContainsKey("Email");
                testCase.ActualResult = hasEmailError ? "Email validation failed correctly" : "Email validation did not catch error";
                testCase.Status = hasEmailError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC012: Test valid email format
        /// </summary>
        public TestResult TC012_ValidEmail_CorrectFormat()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC012",
                Description = "Test valid email format",
                InputData = "Email='test@company.com'",
                ExpectedResult = "Validation passes",
                Steps = "1. Enter valid email\n2. Click Save\n3. Verify no email error"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Email = "test@company.com" };
                var result = _validator.Validate(org);

                bool noEmailError = !result.Errors.ContainsKey("Email");
                testCase.ActualResult = noEmailError ? "Valid email accepted" : "Valid email rejected incorrectly";
                testCase.Status = noEmailError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        #endregion

        #region Test Cases - Phone Validation

        /// <summary>
        /// TC013: Test invalid phone (too short - 8 digits)
        /// </summary>
        public TestResult TC013_InvalidPhone_TooShort()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC013",
                Description = "Test invalid phone (less than 9 digits)",
                InputData = "Phone='12345678' (8 digits)",
                ExpectedResult = "Validation fails with phone format error",
                Steps = "1. Enter phone with 8 digits\n2. Click Save\n3. Verify error"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Phone = "12345678" };
                var result = _validator.Validate(org);

                bool hasPhoneError = !result.IsValid && result.Errors.ContainsKey("Phone");
                testCase.ActualResult = hasPhoneError ? "Phone validation failed correctly" : "Phone validation did not catch error";
                testCase.Status = hasPhoneError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC014: Test invalid phone (too long - 13 digits)
        /// </summary>
        public TestResult TC014_InvalidPhone_TooLong()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC014",
                Description = "Test invalid phone (more than 12 digits)",
                InputData = "Phone='1234567890123' (13 digits)",
                ExpectedResult = "Validation fails with phone format error",
                Steps = "1. Enter phone with 13 digits\n2. Click Save\n3. Verify error"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Phone = "1234567890123" };
                var result = _validator.Validate(org);

                bool hasPhoneError = !result.IsValid && result.Errors.ContainsKey("Phone");
                testCase.ActualResult = hasPhoneError ? "Phone validation failed correctly" : "Phone validation did not catch error";
                testCase.Status = hasPhoneError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC015: Test invalid phone (contains letters)
        /// </summary>
        public TestResult TC015_InvalidPhone_ContainsLetters()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC015",
                Description = "Test invalid phone (contains non-numeric characters)",
                InputData = "Phone='0123456ABC'",
                ExpectedResult = "Validation fails with phone format error",
                Steps = "1. Enter phone with letters\n2. Click Save\n3. Verify error"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Phone = "0123456ABC" };
                var result = _validator.Validate(org);

                bool hasPhoneError = !result.IsValid && result.Errors.ContainsKey("Phone");
                testCase.ActualResult = hasPhoneError ? "Phone validation failed correctly" : "Phone validation did not catch error";
                testCase.Status = hasPhoneError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC016: Test valid phone format
        /// </summary>
        public TestResult TC016_ValidPhone_CorrectFormat()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC016",
                Description = "Test valid phone format (10 digits)",
                InputData = "Phone='0123456789'",
                ExpectedResult = "Validation passes",
                Steps = "1. Enter valid phone\n2. Click Save\n3. Verify no phone error"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Phone = "0123456789" };
                var result = _validator.Validate(org);

                bool noPhoneError = !result.Errors.ContainsKey("Phone");
                testCase.ActualResult = noPhoneError ? "Valid phone accepted" : "Valid phone rejected incorrectly";
                testCase.Status = noPhoneError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        #endregion

        #region Test Cases - Boundary Tests

        /// <summary>
        /// TC017: Test phone boundary (minimum 9 digits)
        /// </summary>
        public TestResult TC017_BoundaryTest_Phone9Digits()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC017",
                Description = "Test phone at minimum boundary (9 digits)",
                InputData = "Phone='123456789'",
                ExpectedResult = "Validation passes",
                Steps = "1. Enter phone with exactly 9 digits\n2. Click Save\n3. Verify acceptance"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Phone = "123456789" };
                var result = _validator.Validate(org);

                bool noPhoneError = !result.Errors.ContainsKey("Phone");
                testCase.ActualResult = noPhoneError ? "9-digit phone accepted" : "9-digit phone rejected incorrectly";
                testCase.Status = noPhoneError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        /// <summary>
        /// TC018: Test phone boundary (maximum 12 digits)
        /// </summary>
        public TestResult TC018_BoundaryTest_Phone12Digits()
        {
            var testCase = new TestResult
            {
                TestCaseId = "TC018",
                Description = "Test phone at maximum boundary (12 digits)",
                InputData = "Phone='123456789012'",
                ExpectedResult = "Validation passes",
                Steps = "1. Enter phone with exactly 12 digits\n2. Click Save\n3. Verify acceptance"
            };

            try
            {
                var org = new Organization { OrgName = "Test Org", Phone = "123456789012" };
                var result = _validator.Validate(org);

                bool noPhoneError = !result.Errors.ContainsKey("Phone");
                testCase.ActualResult = noPhoneError ? "12-digit phone accepted" : "12-digit phone rejected incorrectly";
                testCase.Status = noPhoneError ? "PASS" : "FAIL";
            }
            catch (Exception ex)
            {
                testCase.ActualResult = $"Exception: {ex.Message}";
                testCase.Status = "FAIL";
            }

            PrintTestResult(testCase);
            return testCase;
        }

        #endregion

        #region Helper Methods

        private void PrintTestResult(TestResult result)
        {
            Console.WriteLine($"[{result.TestCaseId}] {result.Description}");
            Console.WriteLine($"  Input: {result.InputData}");
            Console.WriteLine($"  Expected: {result.ExpectedResult}");
            Console.WriteLine($"  Actual: {result.ActualResult}");
            Console.WriteLine($"  Status: {(result.Status == "PASS" ? "✓ PASS" : "✗ FAIL")}");
            Console.WriteLine();
        }

        private void PrintTestSummary(List<TestResult> results)
        {
            int passed = results.Count(r => r.Status == "PASS");
            int failed = results.Count(r => r.Status == "FAIL");
            int total = results.Count;

            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("TEST EXECUTION SUMMARY");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine($"Total Test Cases: {total}");
            Console.WriteLine($"Passed: {passed}");
            Console.WriteLine($"Failed: {failed}");
            Console.WriteLine($"Pass Rate: {(passed * 100.0 / total):F1}%");
            Console.WriteLine("=".PadRight(60, '='));

            if (failed > 0)
            {
                Console.WriteLine("\nFailed Test Cases:");
                foreach (var result in results.Where(r => r.Status == "FAIL"))
                {
                    Console.WriteLine($"  - {result.TestCaseId}: {result.Description}");
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// Class to hold test result information
    /// </summary>
    public class TestResult
    {
        public string TestCaseId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string InputData { get; set; } = string.Empty;
        public string Steps { get; set; } = string.Empty;
        public string ExpectedResult { get; set; } = string.Empty;
        public string ActualResult { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
