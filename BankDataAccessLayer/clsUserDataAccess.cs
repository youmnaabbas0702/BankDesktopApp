using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BankDataAccessLayer
{
    public class clsUserDataAccess
    {
        public static bool Find(string UserName, ref int ID, ref string FullName,
            ref string Phone, ref string Email, ref string Password, ref int Permissions)
        {
            bool isFound = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = "SELECT * FROM Users WHERE UserName = @UserName";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserName", UserName);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        ID = (int)reader["ID"];
                        FullName = (string)reader["FullName"];
                        Phone = (string)reader["Phone"];
                        Email = (string)reader["Email"];
                        Password = (string)reader["Password"];
                        Permissions = (int)reader["Permissions"];
                        isFound = true;
                    }
                }
            }
            catch (Exception)
            {
                isFound = false;
            }
            return isFound;
        }

        public static int AddNewUser(string UserName, string FullName, string Phone,
            string Email, string Password, int Permissions)
        {
            int ID = -1;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"INSERT INTO Users (UserName, FullName, Phone, Email, Password, Permissions)
                                 VALUES (@UserName, @FullName, @Phone, @Email, @Password, @Permissions);
                                 SELECT SCOPE_IDENTITY();";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@FullName", FullName);
                    command.Parameters.AddWithValue("@Phone", Phone);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@Permissions", Permissions);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                    {
                        ID = id;
                    }
                }
            }
            catch (SqlException ex)
            {
                ID = -1;
            }
            return ID;
        }

        public static bool UpdateUser(int ID, string UserName, string FullName, string Phone,
            string Email, string Password, int Permissions)
        {
            bool isUpdated = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"UPDATE Users 
                                 SET UserName = @UserName,
                                     FullName = @FullName,
                                     Phone = @Phone,
                                     Email = @Email,
                                     Password = @Password,
                                     Permissions = @Permissions
                                 WHERE ID = @ID";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ID", ID);
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@FullName", FullName);
                    command.Parameters.AddWithValue("@Phone", Phone);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@Permissions", Permissions);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    isUpdated = (rowsAffected > 0);
                }
            }
            catch (SqlException ex)
            {
                isUpdated = false;
            }
            return isUpdated;
        }

        public static bool DeleteUser(string userName)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Users WHERE UserName = @UserName";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserName", userName);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    isDeleted = (rowsAffected > 0);
                }
                catch (SqlException ex)
                {
                }
            }

            return isDeleted;
        }

        public static bool UserExists(string UserName)
        {
            bool exists = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = "SELECT COUNT(*) FROM Users WHERE UserName = @UserName";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserName", UserName);

                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    exists = (count > 0);
                }
            }
            catch (SqlException ex)
            {
                exists = false;
            }
            return exists;
        }

        public static bool UserExists(string UserName, string Password)
        {
            bool exists = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = "SELECT COUNT(*) FROM Users WHERE UserName = @UserName AND Password = @Password";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);

                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    exists = (count > 0);
                }
            }
            catch (SqlException ex)
            {
                exists = false;
            }
            return exists;
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = "SELECT * FROM Users";
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (SqlException ex)
            {
            }
            return dt;
        }

        public static List<string> GetAllUserNames()
        {
            List<string> userNames = new List<string>();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT UserName FROM Users";

                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        userNames.Add(reader["UserName"].ToString());
                    }

                    reader.Close();
                }
                catch(SqlException ex)
                {
                   
                }
            }

            return userNames;
        }
    }

}
