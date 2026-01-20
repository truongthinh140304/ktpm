namespace OrganizationManagement.Models
{
    /// <summary>
    /// Model class representing an Organization entity
    /// </summary>
    public class Organization
    {
        public int OrgID { get; set; }
        public string OrgName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedDate { get; set; }

        public Organization()
        {
            CreatedDate = DateTime.Now;
        }

        public Organization(string orgName, string? address, string? phone, string? email)
        {
            OrgName = orgName;
            Address = address;
            Phone = phone;
            Email = email;
            CreatedDate = DateTime.Now;
        }
    }
}
