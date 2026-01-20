using Microsoft.Data.Sqlite;
using OrganizationManagement.Models;

namespace OrganizationManagement.Data
{
    /// <summary>
    /// Repository class for Organization CRUD operations
    /// </summary>
    public class OrganizationRepository
    {
        /// <summary>
        /// Add a new organization to the database
        /// </summary>
        /// <param name="organization">Organization to add</param>
        /// <returns>The ID of the newly created organization</returns>
        public int Add(Organization organization)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO ORGANIZATION (OrgName, Address, Phone, Email, CreatedDate)
                VALUES (@OrgName, @Address, @Phone, @Email, @CreatedDate);
                SELECT last_insert_rowid();";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@OrgName", organization.OrgName);
            command.Parameters.AddWithValue("@Address", organization.Address ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Phone", organization.Phone ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Email", organization.Email ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@CreatedDate", organization.CreatedDate);

            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Check if an organization name already exists (case-insensitive)
        /// </summary>
        /// <param name="orgName">Organization name to check</param>
        /// <returns>True if exists, false otherwise</returns>
        public bool IsOrgNameExists(string orgName)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT COUNT(*) FROM ORGANIZATION WHERE LOWER(OrgName) = LOWER(@OrgName)";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@OrgName", orgName);

            var result = command.ExecuteScalar();
            return Convert.ToInt32(result) > 0;
        }

        /// <summary>
        /// Get an organization by ID
        /// </summary>
        /// <param name="orgId">Organization ID</param>
        /// <returns>Organization object or null</returns>
        public Organization? GetById(int orgId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT * FROM ORGANIZATION WHERE OrgID = @OrgID";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@OrgID", orgId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Organization
                {
                    OrgID = reader.GetInt32(0),
                    OrgName = reader.GetString(1),
                    Address = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Email = reader.IsDBNull(4) ? null : reader.GetString(4),
                    CreatedDate = reader.GetDateTime(5)
                };
            }

            return null;
        }

        /// <summary>
        /// Get all organizations
        /// </summary>
        /// <returns>List of all organizations</returns>
        public List<Organization> GetAll()
        {
            var organizations = new List<Organization>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT * FROM ORGANIZATION ORDER BY OrgName";

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                organizations.Add(new Organization
                {
                    OrgID = reader.GetInt32(0),
                    OrgName = reader.GetString(1),
                    Address = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Email = reader.IsDBNull(4) ? null : reader.GetString(4),
                    CreatedDate = reader.GetDateTime(5)
                });
            }

            return organizations;
        }

        /// <summary>
        /// Delete an organization by ID
        /// </summary>
        /// <param name="orgId">Organization ID to delete</param>
        /// <returns>True if deleted, false otherwise</returns>
        public bool Delete(int orgId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "DELETE FROM ORGANIZATION WHERE OrgID = @OrgID";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@OrgID", orgId);

            return command.ExecuteNonQuery() > 0;
        }
    }
}
