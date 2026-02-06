using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models
{
    public class InputRequestTest
    {
        private DateTime _gregorianTransactionDate;
        private string _registerDate;

        public string ShaparakTID { get; set; }

        public string RegistrationDate
        {
            get => _registerDate;
            set
            {
                _registerDate = value;
                _gregorianTransactionDate = PersianDateTimeHelper.TryParse(value, out var persianDateTime) ? persianDateTime.ToDateTime() : DateTime.MinValue;
            }
        }
        public DateTime GregorianTransactionDate => _gregorianTransactionDate;

        public string TransactionId { get; set; }
    }
}
