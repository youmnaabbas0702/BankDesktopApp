using BankDataAccessLayer;
using System.Collections.Generic;
using System.Data;

namespace BankBusinessLayer
{
    public class clsUser
    {
        public enum enPermissions
        {
            eAll = -1, pManageClients = 1, pTransactions = 2, pManageUsers = 4,
            pCurrencyExchange = 8
        }

        public enum enMode { AddNew, Update }

        public enMode Mode { get; private set; }

        public int ID { get; private set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int Permissions { get; set; }

        public clsUser()
        {
            this.ID = -1;
            this.UserName = string.Empty;
            this.FullName = string.Empty;
            this.Phone = string.Empty;
            this.Email = string.Empty;
            this.Password = string.Empty;
            this.Permissions = 0;
            this.Mode = enMode.AddNew;

        }

        private clsUser(int id, string userName, string fullName, string phone,
                        string email, string password, int permissions)
        {
            this.ID = id;
            this.Mode = enMode.Update;

            this.UserName = userName;
            this.FullName = fullName;
            this.Phone = phone;
            this.Email = email;
            this.Password = clsUtility.DecryptText(password);
            this.Permissions = permissions;
        }

        public static clsUser Find(string userName)
        {
            int id = -1, permissions = 0;
            string fullName = "", phone = "", email = "", password = "";

            if (clsUserDataAccess.Find(userName, ref id, ref fullName, ref phone, ref email, ref password, ref permissions))
            {
                return new clsUser(id, userName, fullName, phone, email, password, permissions);
            }
            else
            {
                return null;
            }
        }


        public static bool DeleteUser(string userName)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageUsers))
                return false;
            return clsUserDataAccess.DeleteUser(userName);
        }

        public bool AddNewUser()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageUsers))
                return false;

            if (this.Mode != enMode.AddNew)
                return false;

            string encryptedPassword = clsUtility.EncryptText(this.Password);
            this.ID = clsUserDataAccess.AddNewUser(this.UserName, this.FullName, this.Phone,
                this.Email, encryptedPassword, this.Permissions);

            return this.ID != -1;
        }

        public bool UpdateUser()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageUsers))
                return false;

            if (this.Mode != enMode.Update)
                return false;

            string encryptedPassword = clsUtility.EncryptText(this.Password);
            return clsUserDataAccess.UpdateUser(this.ID, this.UserName, this.FullName, this.Phone,
                this.Email, encryptedPassword, this.Permissions);
        }

        public bool Save()
        {
            if (this.Mode == enMode.AddNew)
                return this.AddNewUser();
            else
                return this.UpdateUser();
        }

        public static bool UserExists(string userName)
        {
            return clsUserDataAccess.UserExists(userName);
        }

        public static bool UserExists(string userName, string password)
        {
            string encryptedPassword = clsUtility.EncryptText(password);
            return clsUserDataAccess.UserExists(userName, encryptedPassword);
        }

        public static DataTable GetAllUsers()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageUsers))
                return null;
            return clsUserDataAccess.GetAllUsers();
        }

        public bool CheckAccessPermission(enPermissions Permission)
        {
            if (this.Permissions == (int)enPermissions.eAll)
                return true;
            if (((int)Permission & this.Permissions) == (int)Permission)
                return true;
            else
                return false;
        }

        public static List<string> GetAllUserNames()
        {
            return clsUserDataAccess.GetAllUserNames();
        }
    }

}
