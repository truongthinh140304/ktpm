using OrganizationManagement.Business;
using OrganizationManagement.Models;

namespace OrganizationManagement
{
    /// <summary>
    /// Main form for Organization Management
    /// </summary>
    public partial class FormOrganization : Form
    {
        private readonly OrganizationService _organizationService;
        private Organization? _savedOrganization;

        public FormOrganization()
        {
            InitializeComponent();
            _organizationService = new OrganizationService();
            _savedOrganization = null;
        }

        /// <summary>
        /// Handle Save button click
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Clear previous errors
            errorProvider.Clear();

            // Create organization object from form data
            var organization = new Organization
            {
                OrgName = txtOrgName.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
            };

            // Validate data
            var validationResult = _organizationService.ValidateOrganization(organization);

            if (!validationResult.IsValid)
            {
                // Show validation errors
                ShowValidationErrors(validationResult);
                return;
            }

            // Check for duplicate OrgName
            if (_organizationService.IsOrgNameExists(organization.OrgName))
            {
                errorProvider.SetError(txtOrgName, "Organization Name already exists.");
                MessageBox.Show("Organization Name already exists.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOrgName.Focus();
                return;
            }

            // Save to database
            var (success, message, orgId) = _organizationService.SaveOrganization(organization);

            if (success)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Get the saved organization with ID
                _savedOrganization = _organizationService.GetOrganizationById(orgId);

                // Enable Director button
                btnDirector.Enabled = true;

                // Disable textboxes and Save button after successful save
                DisableInputControls();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Show validation errors on form
        /// </summary>
        private void ShowValidationErrors(ValidationResult validationResult)
        {
            foreach (var error in validationResult.Errors)
            {
                switch (error.Key)
                {
                    case "OrgName":
                        errorProvider.SetError(txtOrgName, error.Value);
                        break;
                    case "Email":
                        errorProvider.SetError(txtEmail, error.Value);
                        break;
                    case "Phone":
                        errorProvider.SetError(txtPhone, error.Value);
                        break;
                    case "Address":
                        errorProvider.SetError(txtAddress, error.Value);
                        break;
                }
            }

            // Show first error message
            if (validationResult.Errors.Count > 0)
            {
                var firstError = validationResult.Errors.First();
                MessageBox.Show(firstError.Value, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Disable input controls after successful save
        /// </summary>
        private void DisableInputControls()
        {
            txtOrgName.ReadOnly = true;
            txtAddress.ReadOnly = true;
            txtPhone.ReadOnly = true;
            txtEmail.ReadOnly = true;
            btnSave.Enabled = false;
        }

        /// <summary>
        /// Handle Back button click
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Handle Director button click
        /// </summary>
        private void btnDirector_Click(object sender, EventArgs e)
        {
            if (_savedOrganization != null)
            {
                // Open Director Management form with the saved organization
                var directorForm = new FormDirectorManagement(_savedOrganization);
                this.Hide();
                directorForm.ShowDialog();
                this.Show();
            }
        }
    }
}
