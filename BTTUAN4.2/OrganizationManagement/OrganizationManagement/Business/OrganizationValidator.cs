using System.Text.RegularExpressions;
using OrganizationManagement.Models;

namespace OrganizationManagement.Business
{
    /// <summary>
    /// Validator class for Organization data validation
    /// </summary>
    public class OrganizationValidator
    {
        /// <summary>
        /// Validate organization data according to business rules
        /// </summary>
        /// <param name="organization">Organization to validate</param>
        /// <returns>ValidationResult containing validation status and errors</returns>
        public ValidationResult Validate(Organization organization)
        {
            var result = new ValidationResult();

            // Validate OrgName - Required
            if (string.IsNullOrWhiteSpace(organization.OrgName))
            {
                result.AddError("OrgName", "Organization Name is required.");
            }
            // Validate OrgName - Length (3-255 characters)
            else if (organization.OrgName.Length < 3)
            {
                result.AddError("OrgName", "Organization Name must be at least 3 characters.");
            }
            else if (organization.OrgName.Length > 255)
            {
                result.AddError("OrgName", "Organization Name must not exceed 255 characters.");
            }

            // Validate Email - Format (if provided)
            if (!string.IsNullOrWhiteSpace(organization.Email))
            {
                if (!IsValidEmail(organization.Email))
                {
                    result.AddError("Email", "Email format is invalid.");
                }
            }

            // Validate Phone - Numeric only, 9-12 digits (if provided)
            if (!string.IsNullOrWhiteSpace(organization.Phone))
            {
                if (!IsValidPhone(organization.Phone))
                {
                    result.AddError("Phone", "Phone must contain only digits and be 9-12 characters long.");
                }
            }

            return result;
        }

        /// <summary>
        /// Check if email format is valid
        /// </summary>
        /// <param name="email">Email to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Email regex pattern
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        /// <summary>
        /// Check if phone format is valid (numeric only, 9-12 digits)
        /// </summary>
        /// <param name="phone">Phone to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Phone must contain only digits and be 9-12 characters
            string pattern = @"^\d{9,12}$";
            return Regex.IsMatch(phone, pattern);
        }
    }
}
