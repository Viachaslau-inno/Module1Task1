using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module1Task1
{
    class Data
    {
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string CurrencyCode { get; private set; } = string.Empty;

        public Data (string FirstName, string LastName, string CurrencyCode)
        {
            this.FirstName = DataFormater.FormatName(FirstName);
            this.LastName = DataFormater.FormatName(LastName);
            this.CurrencyCode = DataValidator.ValidateCurrencyCode(CurrencyCode);
        }

        public override string ToString()
        {
            return $"{{\"FirstName\": \"{FirstName}\", \"LastName\": \"{LastName}\", \"CurrencyCode\": \"{CurrencyCode}\"}}";
        }
    }
}
