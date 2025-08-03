using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankBusinessLayer
{
    public static class clsLoginManager
    {
        public static clsUser CurrentUser { get; private set; }
        public static int Trials { get; private set; } = 0;
        public static bool IsLocked { get; private set; } = false;

        public static bool Login(string userName, string password)
        {
            if (IsLocked)
                return false;

            if (!clsUser.UserExists(userName, password))
            {
                Trials++;

                if (Trials >= 3)
                {
                    IsLocked = true;
                }

                return false;
            }

            CurrentUser = clsUser.Find(userName);
            Trials = 0;
            IsLocked = false;

            LogLogin();

            return true;
        }

        public static void Logout()
        {
            CurrentUser = null;
            Trials = 0;
            IsLocked = false;
        }

        private static void LogLogin()
        {
            string encryptedPassword = clsUtility.EncryptText(CurrentUser.Password);
            clsLoginRegister login = new clsLoginRegister(
                DateTime.Now,
                CurrentUser.UserName,
                encryptedPassword,
                CurrentUser.Permissions
            );

            login.RegisterLogin();
        }
    }

}
