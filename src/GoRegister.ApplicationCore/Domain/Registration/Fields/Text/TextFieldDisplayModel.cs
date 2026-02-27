using Amazon.S3.Model;
using GoRegister.ApplicationCore.Domain.Registration.Framework;
using System.Collections.Generic;

namespace GoRegister.ApplicationCore.Domain.Registration.Fields.Text
{
    public class TextFieldDisplayModel : BaseSingleFieldDisplayModel, IFieldDisplayModel<string>
    {
        public string Value { get; set; }
        public string Placeholder { get; set; }
        public string InputType { get; set; } = "text";
        public string rates { get; set; }
    }
    public class ExchangeRate
    {
        public string base_currency { get; set; }
        public string transaction_currency { get; set; }
        public string transaction_country { get; set; }
        public string currency_rate { get; set; }
    }

    public class rate
    {
        public List<ExchangeRate> exchange_rates { get; set; }
    }

    public class currencyrates
    {
       public decimal id { get; set; }
       public string name { get; set; }
    }
    public class PostCurrency
    {
        public List<string> countries_iso { get; set; }
    }

}