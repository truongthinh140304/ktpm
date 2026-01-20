using OrganizationManagement.Models;

namespace OrganizationManagement
{
    /// <summary>
    /// Form for Director Management
    /// </summary>
    public partial class FormDirectorManagement : Form
    {
        private readonly Organization _organization;

        public FormDirectorManagement(Organization organization)
        {
            InitializeComponent();
            _organization = organization;
            LoadOrganizationInfo();
        }

        /// <summary>
        /// Load organization information to display
        /// </summary>
        private void LoadOrganizationInfo()
        {
            lblOrgInfo.Text = $"Organization: {_organization.OrgName} (ID: {_organization.OrgID})";
        }

        /// <summary>
        /// Handle Save button click
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate Director Name
            if (string.IsNullOrWhiteSpace(txtDirectorName.Text))
            {
                MessageBox.Show("Director Name is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDirectorName.Focus();
                return;
            }

            // Here you would save the director information
            // For now, just show success message
            MessageBox.Show($"Director '{txtDirectorName.Text}' saved successfully for {_organization.OrgName}!",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Handle Back button click
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
