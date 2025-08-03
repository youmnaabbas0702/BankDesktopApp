using System.Data.SqlClient;
using System.Data;
using System;

namespace BankDataAccessLayer
{
    public static class clsLoginRegisterDataAccess
    {
        public static int RegisterLogin(DateTime loginTime, string userName, string password, int permissions)
        {
            int ID = -1;

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO LoginRegister (LoginTime, UserName, Password, Permissions) 
                             VALUES (@LoginTime, @UserName, @Password, @Permissions);
                             SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@LoginTime", loginTime);
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Permissions", permissions);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            ID = id;
                        }
                    }
                    catch (SqlException ex)
                    {
                        ID = -1;
                    }
                }
            }

            return ID;
        }

        public static DataTable GetLoginRegisterList()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT LoginTime, UserName, Password, Permissions FROM LoginRegister";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (SqlException ex)
                    {
                    }
                }
            }

            return dt;
        }

    }

}