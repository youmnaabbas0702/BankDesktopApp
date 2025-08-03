using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BankDataAccessLayer
{
    public class clsClientDataAccess
    {
        public static bool FindClientInfoByAccountNumber(string accountNumber, ref int id, ref string name, ref string phone, ref string email, ref string pinCode, ref decimal balance)
        {
            string query = "SELECT * FROM Clients WHERE AccountNumber = @AccountNumber";
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AccountNumber", accountNumber);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            id = (int)reader["ID"];
                            name = (string)reader["Name"];
                            phone = (string)reader["Phone"];
                            email = (string)reader["Email"];
                            pinCode = (string)reader["PinCode"];
                            balance = (decimal)reader["Balance"];
                            isFound = true;
                        }
                    }
                }
            }

            return isFound;
        }

        public static int AddNewClient(string accountNumber, string name, string phone,
                               string email, string pinCode, decimal balance)
        {
            int ID = -1;

            string query = @"
        INSERT INTO [dbo].[Clients]
            (AccountNumber, Name, Phone, Email, PinCode, Balance)
        VALUES
            (@AccountNumber, @Name, @Phone, @Email, @PinCode, @Balance);
        SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@AccountNumber", accountNumber);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Phone", phone);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@PinCode", pinCode);
                        command.Parameters.AddWithValue("@Balance", balance);

                        conn.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            ID = id;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                ID = -1;
            }

            return ID;
        }

        public static bool UpdateClient(string accountNumber, string name, string phone, string email,
                                string pinCode, decimal balance)
        {
            bool updated = false;

            string query = @"
        UPDATE [dbo].[Clients]
        SET Name = @Name,
            Phone = @Phone,
            Email = @Email,
            PinCode = @PinCode,
            Balance = @Balance
        WHERE AccountNumber = @AccountNumber";

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Phone", phone);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@PinCode", pinCode);
                        command.Parameters.AddWithValue("@Balance", balance);
                        command.Parameters.AddWithValue("@AccountNumber", accountNumber);

                        conn.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            updated = true;
                    }
                }
            }
            catch (SqlException ex)
            {
                updated = false;
            }

            return updated;
        }

        public static bool DeleteClient(string accountNumber)
        {
            string query = @"DELETE FROM Clients WHERE AccountNumber = @AccountNumber";
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AccountNumber", accountNumber);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                return false;
            }

            return (rowsAffected > 0);
        }

        public static bool ClientExists(string accountNumber)
        {
            string query = "SELECT Found = 1 FROM Clients WHERE AccountNumber = @AccountNumber";
            bool isFound = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@AccountNumber", accountNumber);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            isFound = reader.HasRows;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                isFound = false;
            }

            return isFound;
        }

        public static DataTable GetAllClients()
        {
            string query = "SELECT * FROM Clients";
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
            }

            return dt;
        }

        public static List<string> GetAllAccountNumbers()
        {
            List<string> accountNumbers = new List<string>();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT AccountNumber FROM Clients", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        accountNumbers.Add(reader["AccountNumber"].ToString());
                    }
                }
            }

            return accountNumbers;
        }

        public static DataTable GetBalancesList()
        {
            string query = "SELECT AccountNumber, Name, Balance FROM Clients";
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
            }

            return dt;
        }

        public static decimal GetTotalBalances()
        {
            decimal Balance = -1;

            string query = @"Select Sum(Balance) from Clients";

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && decimal.TryParse(result.ToString(), out decimal balance))
                        {
                            Balance = balance;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Balance = -1;
            }

            return Balance;
        }

        
    }

}
