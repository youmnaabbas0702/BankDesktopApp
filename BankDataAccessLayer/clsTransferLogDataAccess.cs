using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDataAccessLayer
{
    public class clsTransferLogDataAccess
    {
        public static int LogTransfer(DateTime transferDate, string sourceAccount, string destinationAccount, decimal amount, decimal sourceBalance, decimal destinationBalance, string userName)
        {
            int ID = -1;

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            INSERT INTO TransferLog 
            (DateTime, SourceAccount, DestinationAccount, Amount, SourceBalance, DestinationBalance, UserName) 
            VALUES 
            (@TransferDate, @SourceAccountNumber, @DestinationAccountNumber, @Amount, @SourceBalance, @DestinationBalance, @UserName);
            
            SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TransferDate", transferDate);
                    cmd.Parameters.AddWithValue("@SourceAccountNumber", sourceAccount);
                    cmd.Parameters.AddWithValue("@DestinationAccountNumber", destinationAccount);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@SourceBalance", sourceBalance);
                    cmd.Parameters.AddWithValue("@DestinationBalance", destinationBalance);
                    cmd.Parameters.AddWithValue("@UserName", userName);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int insertedId))
                        {
                            ID = insertedId;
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

        public static DataTable GetTransferLogList()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT 
                DateTime, 
                SourceAccount, 
                DestinationAccount, 
                Amount, 
                SourceBalance, 
                DestinationBalance, 
                UserName
            FROM TransferLog";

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
