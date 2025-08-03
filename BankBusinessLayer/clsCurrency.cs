using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BankBusinessLayer
{
    public class clsCurrency
    {
        public int ID { get; private set; }
        public string Code { get; private set; }
        public string CountryName { get; private set; }
        public string Name { get; private set; }
        public decimal Rate { get; set; }

        private clsCurrency(int id, string code, string countryName, string name, decimal rate)
        {
            ID = id;
            Code = code;
            CountryName = countryName;
            Name = name;
            Rate = rate;
        }

        public static clsCurrency FindByCode(string code)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pCurrencyExchange))
                return null;
            int id = 0;
            string dbCode = "", dbCountry = "", dbName = "";
            decimal dbRate = 0;

            if (clsCurrencyDataAccess.Find("Code", code, ref id, ref dbCode, ref dbCountry, ref dbName, ref dbRate))
                return new clsCurrency(id, dbCode, dbCountry,dbName, dbRate);

            return null;
        }

        public static clsCurrency FindByCountry(string countryName)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pCurrencyExchange))
                return null;
            int id = 0;
            string dbCode = "", dbCountry = "", dbName = "";
            decimal dbRate = 0;

            if (clsCurrencyDataAccess.Find("CountryName", countryName, ref id, ref dbCode, ref dbCountry,ref dbName, ref dbRate))
                return new clsCurrency(id, dbCode, dbCountry, dbName, dbRate);

            return null;
        }

        public bool Save()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pCurrencyExchange))
                return false;
            return clsCurrencyDataAccess.UpdateRate(this.Code, Rate);
        }

        public static DataTable GetAllCurrencies()
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pCurrencyExchange))
                return null;
            return clsCurrencyDataAccess.GetAllCurrencies();
        }

        public decimal Convert(decimal amount, clsCurrency targetCurrency)
        {
            if (!clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pCurrencyExchange))
                return 0;

            if (targetCurrency == null)
                return 0;

            decimal amountInUSD = ConvertToUSD(amount);

            if (targetCurrency.Code == "USD")
                return amountInUSD;

            return ConvertFromUSD(amountInUSD, targetCurrency);
        }

        private decimal ConvertToUSD(decimal amount)
        {
            if (Rate == 0)
                return 0;

            return amount / Rate;
        }

        private decimal ConvertFromUSD(decimal amountInUSD, clsCurrency currency)
        {
            return amountInUSD * currency.Rate;
        }

        public static List<string> GetAllCurrencyCodes()
        {
            return clsCurrencyDataAccess.GetAllCurrencyCodes();
        }
    }
}
