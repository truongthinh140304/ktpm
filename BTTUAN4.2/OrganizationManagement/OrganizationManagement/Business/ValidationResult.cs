namespace OrganizationManagement.Business
{
    /// <summary>
    /// Class to hold validation result
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public Dictionary<string, string> Errors { get; set; }

        public ValidationResult()
        {
            IsValid = true;
            Errors = new Dictionary<string, string>();
        }

        public void AddError(string field, string message)
        {
            IsValid = false;
            Errors[field] = message;
        }
    }
}
