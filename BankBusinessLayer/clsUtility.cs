using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankBusinessLayer
{
    public class clsUtility
    {
        public static string NumberToText(int Number)
        {
            if (Number == 0)
                return "";
            
            if (Number >= 1 && Number <= 19)
            {
                string[] arr = { "", "One", "Tow", "Three", "Four", "Five", "Six", "Seven",
            "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourtheen", "Fifteen",
            "Sixteen", "Seventeen", "Eighteen", "Nineteen" };

                return arr[Number] + " ";
            }

            if (Number >= 20 && Number <= 99)
            {
                string[] arr = { "", "", "Twenty", "Thirty","Forty", "Fifty", "Sixty",
            "Seventy", "Eighty", "Ninety" };
                return arr[Number / 10] + NumberToText(Number % 10);
            }

            if (Number >= 100 && Number <= 199)
            {
                return "One Hundred " + NumberToText(Number % 100);
            }

            if (Number >= 200 && Number <= 999)
            {
                return NumberToText(Number / 100) + "Hundreds " + NumberToText(Number % 100);
            }

            if (Number >= 1000 && Number <= 1999)
            {
                return "One Thousand " + NumberToText(Number % 1000);
            }

            if (Number >= 2000 && Number <= 999999)
            {
                return NumberToText(Number / 1000) + "Thousands " + NumberToText(Number % 1000);
            }

            if (Number >= 1000000 && Number <= 1999999)
            {
                return "One Million " + NumberToText(Number % 1000000);
            }

            if (Number >= 2000000 && Number <= 999999999)
            {
                return NumberToText(Number / 1000000) + "Millions " + NumberToText(Number % 1000000);
            }

            if (Number >= 1000000000 && Number <= 1999999999)
            {
                return "One Billion " + NumberToText(Number % 1000000000);
            }

            return "";
        }

        public static string EncryptText(string Text, int EncryptionKey = 2)
        {
            string OriginalText = Text;
            string EncryptedText = "";

            for (int i = 0; i < OriginalText.Length; i++)
            {
                int index = (int)OriginalText[i] + EncryptionKey;
                EncryptedText += (char)index;
            }

            return EncryptedText;
        }

        public static string DecryptText(string Text, int EncryptionKey = 2)
        {
            string EncryptedText = Text;
            string OriginalText = "";

            for (int i = 0; i < EncryptedText.Length; i++)
            {
                int index = (int)EncryptedText[i] - EncryptionKey;
                OriginalText += (char)index;
            }

            return OriginalText;
        }
    }
}
