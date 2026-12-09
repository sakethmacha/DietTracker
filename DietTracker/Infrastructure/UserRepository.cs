using System;
using System.Data;
using System.Data.SqlClient;

namespace DietTracker
{
    public sealed class UserAuthRecord
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }
    }

    public static class UserRepository
    {
        public static UserAuthRecord GetAuthRecordByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            using (var con = Db.Open())
            using (var cmd = new SqlCommand(@"
                SELECT UserId, UserName, PasswordHash, IsActive
                FROM dbo.Users
                WHERE Email = @Email;", con))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email.Trim().ToLowerInvariant();

                using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                        return null;

                    return new UserAuthRecord
                    {
                        UserId = reader.GetInt32(0),
                        UserName = reader.GetString(1),
                        PasswordHash = reader.GetString(2),
                        IsActive = reader.GetBoolean(3)
                    };
                }
            }
        }

        public static int? GetActiveUserIdByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            using (var con = Db.Open())
            using (var cmd = new SqlCommand(@"
                SELECT UserId
                FROM dbo.Users
                WHERE Email = @Email AND IsActive = 1;", con))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email.Trim().ToLowerInvariant();
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
            }
        }

        public static string GetUserNameById(int userId)
        {
            using (var con = Db.Open())
            using (var cmd = new SqlCommand(@"
                SELECT UserName
                FROM dbo.Users
                WHERE UserId = @UserId;", con))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
            }
        }

        public static bool CreateUser(string userName, string email, string passwordHash)
        {
            using (var con = Db.Open())
            using (var cmd = new SqlCommand(@"
                INSERT INTO dbo.Users (UserName, Email, PasswordHash)
                VALUES (@Name, @Email, @Hash);", con))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = userName.Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email.Trim().ToLowerInvariant();
                cmd.Parameters.Add("@Hash", SqlDbType.NVarChar, 500).Value = passwordHash;

                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}

