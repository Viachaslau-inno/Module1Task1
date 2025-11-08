using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module1Task1
{
    class Data
    {
        private string FirstName = string.Empty;
        private string LastName = string.Empty;
        private string CurrencyCode = string.Empty;

        public Data (string FirstName, string LastName, string CurrencyCode)
        {
            this.FirstName = DataFormater.FormatName(FirstName);
            this.LastName = DataFormater.FormatName(LastName);
            this.CurrencyCode = DataValidator.ValidateCurrencyCode(CurrencyCode);
        }

        public string firstName
        {
            get => FirstName;
        }

        public string secondName
        {
            get => LastName;
        }

        public string currencyCode
        {
            get => CurrencyCode;
        }

        public override string ToString()
        {
            return $"{{\"FirstName\": \"{FirstName}\", \"LastName\": \"{LastName}\", \"CurrencyCode\": \"{currencyCode}\"}}";
        }
    }
}
