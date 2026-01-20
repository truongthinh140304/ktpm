using OrganizationManagement.Data;
using OrganizationManagement.Models;

namespace OrganizationManagement.Business
{
    /// <summary>
    /// Service class for Organization business logic
    /// </summary>
    public class OrganizationService
    {
        private readonly OrganizationRepository _repository;
        private readonly OrganizationValidator _validator;

        public OrganizationService()
        {
            _repository = new OrganizationRepository();
            _validator = new OrganizationValidator();
        }

        /// <summary>
        /// Save a new organization
        /// </summary>
        /// <param name="organization">Organization to save</param>
        /// <returns>Tuple containing success status, message, and organization ID</returns>
        public (bool Success, string Message, int OrgId) SaveOrganization(Organization organization)
        {
            // Validate data
            var validationResult = _validator.Validate(organization);
            if (!validationResult.IsValid)
            {
                var errorMessages = string.Join("\n", validationResult.Errors.Values);
                return (false, errorMessages, 0);
            }

            // Check if OrgName already exists (case-insensitive)
            if (_repository.IsOrgNameExists(organization.OrgName))
            {
                return (false, "Organization Name already exists.", 0);
            }

            // Save to database
            try
            {
                int orgId = _repository.Add(organization);
                return (true, "Save successfully.", orgId);
            }
            catch (Exception ex)
            {
                return (false, $"Error saving organization: {ex.Message}", 0);
            }
        }

        /// <summary>
        /// Get organization by ID
        /// </summary>
        /// <param name="orgId">Organization ID</param>
        /// <returns>Organization object or null</returns>
        public Organization? GetOrganizationById(int orgId)
        {
            return _repository.GetById(orgId);
        }

        /// <summary>
        /// Get all organizations
        /// </summary>
        /// <returns>List of all organizations</returns>
        public List<Organization> GetAllOrganizations()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Check if organization name exists
        /// </summary>
        /// <param name="orgName">Organization name to check</param>
        /// <returns>True if exists, false otherwise</returns>
        public bool IsOrgNameExists(string orgName)
        {
            return _repository.IsOrgNameExists(orgName);
        }

        /// <summary>
        /// Validate organization data
        /// </summary>
        /// <param name="organization">Organization to validate</param>
        /// <returns>ValidationResult</returns>
        public ValidationResult ValidateOrganization(Organization organization)
        {
            return _validator.Validate(organization);
        }
    }
}
