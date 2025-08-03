using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankBusinessLayer
{
    public class clsLoginRegister
    {
        public int ID { get; set; }
        public DateTime LoginTime { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int Permissions { get; set; }

        public clsLoginRegister(DateTime loginTime, string userName, string password, int permissions)
        {
            this.ID = -1;
            LoginTime = loginTime;
            UserName = userName;
            Password = password;
            Permissions = permissions;
        }

        public bool RegisterLogin()
        {
            this.ID = clsLoginRegisterDataAccess.RegisterLogin(LoginTime, UserName, Password, Permissions);
            return this.ID != -1;
        }

        public static DataTable GetLoginRegisterList()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageUsers))
                return null;
            return clsLoginRegisterDataAccess.GetLoginRegisterList();
        }
    }

}
