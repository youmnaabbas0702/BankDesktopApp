using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDataAccessLayer
{
    public class clsCurrencyDataAccess
    {
        public static bool Find(string columnName, string value, ref int id, ref string code, ref string countryName,ref string name, ref decimal rate)
        {
            bool isFound = false;

            try
            {
                string query = $"SELECT * FROM Currencies WHERE {columnName} = @Value";

                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Value", value);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            id = Convert.ToInt32(reader["ID"]);
                            code = reader["Code"].ToString();
                            countryName = reader["CountryName"].ToString();
                            name = reader["CurrencyName"].ToString();
                            rate = Convert.ToDecimal(reader["Rate"]);
                            isFound = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return isFound;
        }

        public static bool UpdateRate(string code, decimal newRate)
        {
            bool isUpdated = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = "UPDATE Currencies SET Rate = @Rate WHERE Code = @Code";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Rate", newRate);
                        command.Parameters.AddWithValue("@Code", code);

                        connection.Open();

                        int rowsAffected = command.ExecuteNonQuery();

                        isUpdated = (rowsAffected > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                
            }

            return isUpdated;
        }

        public static DataTable GetAllCurrencies()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Currencies", conn))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllCurrencies Error] {ex.Message}");
            }

            return dt;
        }

        public static List<string> GetAllCurrencyCodes()
        {
            List<string> currencyCodes = new List<string>();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Code FROM Currencies", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        currencyCodes.Add(reader["Code"].ToString());
                    }
                }
            }

            return currencyCodes;
        }

    }
}
