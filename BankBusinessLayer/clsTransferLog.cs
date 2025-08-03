using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankBusinessLayer
{
    public class clsTransferLog
    {
        public int ID { get; set; }
        public DateTime TransferDate { get; set; }
        public string SourceAccount { get; set; }
        public string DestinationAccount { get; set; }
        public Decimal Amount { get; set; }
        public Decimal SourceBalance { get; set; }
        public Decimal DestinationBalance { get; set; }
        public string UserName { get; set; }

        public clsTransferLog(DateTime transferDate, string sourceAccount, string destinationAccount, decimal amount, decimal sourceBalance, decimal destinationBalance, string userName)
        {
            TransferDate = transferDate;
            SourceAccount = sourceAccount;
            DestinationAccount = destinationAccount;
            Amount = amount;
            SourceBalance = sourceBalance;
            DestinationBalance = destinationBalance;
            UserName = userName;
        }

        public bool LogTransfer()
        {
            this.ID = clsTransferLogDataAccess.LogTransfer(TransferDate, SourceAccount, DestinationAccount, Amount, SourceBalance, DestinationBalance, UserName);
            return this.ID != -1;
        }

        public static DataTable GetTransferLogList()
        {
            return clsTransferLogDataAccess.GetTransferLogList();
        }
    }
}
