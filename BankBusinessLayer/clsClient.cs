using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankBusinessLayer
{
    public class clsClient
    {
        public enum enMode
        {
            AddNew,
            Update
        }
        public enMode Mode { get; set; }

        public int ID { get; set; }              
        public string AccountNumber { get; set; }
        public string Name { get; set; }         
        public string Phone { get; set; }        
        public string Email { get; set; }        
        public string PinCode { get; set; }      
        public decimal Balance { get; set; }

        public clsClient()
        {
            ID = -1;
            AccountNumber = string.Empty;
            Name = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            PinCode = string.Empty;
            Balance = 0;
            Mode = enMode.AddNew;
        }

        private clsClient(int id, string accountNumber, string name,
                        string phone, string email, string pinCode, decimal balance)
        {
            ID = id;
            AccountNumber = accountNumber;
            Name = name;
            Phone = phone;
            Email = email;
            PinCode = pinCode;
            Balance = balance;
            Mode = enMode.Update;
        }

        public static clsClient Find(string accountNumber)
        {
            int id = -1;
            string name = "", phone = "", email = "", pinCode = "";
            decimal balance = 0;

            if (clsClientDataAccess.FindClientInfoByAccountNumber(accountNumber, ref id, ref name, ref phone, ref email, ref pinCode, ref balance))
            {
                return new clsClient(id, accountNumber, name, phone, email, pinCode, balance);
            }
            else
                return null;
        }

        private bool _AddNewClient()
        {
            this.ID = clsClientDataAccess.AddNewClient(this.AccountNumber, this.Name, this.Phone,
                                       this.Email, this.PinCode, this.Balance);

            return this.ID != -1;
            
        }

        private bool _UpdateClient()
        {
            return clsClientDataAccess.UpdateClient(this.AccountNumber, this.Name, this.Phone,
                                                this.Email, this.PinCode, this.Balance);
        }


        public bool Deposit(decimal amount)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pTransactions))
                return false;
            if (amount <= 0) return false;
            this.Balance += amount;
            return this.Save();
        }

        public bool Withdraw(decimal amount)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pTransactions))
                return false;
            if (amount <= 0 || amount > this.Balance) return false;
            this.Balance -= amount;
            return this.Save();
        }

        public bool TransferTo(clsClient destinationClient, decimal amount)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pTransactions))
                return false;

            decimal sourceOldBalance = this.Balance;
            decimal destinationOldBalance = destinationClient.Balance;

            if (this.Withdraw(amount))
            {
                if (destinationClient.Deposit(amount))
                {
                    return LogTransfer(this.AccountNumber, destinationClient.AccountNumber, amount, this.Balance, destinationClient.Balance);
                }
                else
                {
                    this.Deposit(amount);
                }
            }
            return false;
        }


        private static bool LogTransfer(string sourceAccount, string destinationAccount, decimal amount, decimal sourceBalance, decimal destinationBalance)
        {
            clsTransferLog transferLog = new clsTransferLog(
                DateTime.Now,
                sourceAccount,
                destinationAccount,
                amount,
                sourceBalance,
                destinationBalance,
                clsLoginManager.CurrentUser.UserName
            );

            return transferLog.LogTransfer();

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageClients))
                        return false;
                    if (_AddNewClient())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageClients))
                        return false;

                    return _UpdateClient();
                default:
                    return false;
            }
        }

        public static bool DeleteClient(string accountNumber)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageClients))
                return false;
            return clsClientDataAccess.DeleteClient(accountNumber);
        }

        public static bool ClientExists(string accountNumber)
        {
            return clsClientDataAccess.ClientExists(accountNumber);
        }
        
        public static DataTable GetAllClients()
        {
            if(clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageClients))
                return clsClientDataAccess.GetAllClients();
            return null;
        }

        public static List<string> GetAllAccountNumbers()
        {
            return clsClientDataAccess.GetAllAccountNumbers();
        }

        public static DataTable GetBalancesList()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pTransactions))
                return null;
            return clsClientDataAccess.GetBalancesList();
        }

        public static decimal GetTotalBalances()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pTransactions))
                return 0;
            decimal balances = clsClientDataAccess.GetTotalBalances();
            if(balances == -1)
                balances = 0;
            return balances;
        }

        public static string GetTotalBalancesText()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pTransactions))
                return "";
            return clsUtility.NumberToText((int)GetTotalBalances());
        }
    }
}
