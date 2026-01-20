using OrganizationManagement.Tests;

namespace OrganizationManagement
{
    /// <summary>
    /// Test runner to execute all test cases
    /// </summary>
    public class TestRunner
    {
        public static void RunTests()
        {
            var tests = new OrganizationTests();
            tests.RunAllTests();
        }
    }
}
