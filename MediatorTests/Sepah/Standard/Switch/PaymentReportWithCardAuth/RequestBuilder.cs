using Mediator.Switch.PaymentReportWithCardAuth;
using MediatorTests.Shared;
using ServiceBus.ApiGateway.BTM.Helpers;
using System;
using System.Text;

namespace MediatorTests.Sepah.Standard.Switch.PaymentReportWithCardAuth
{
    internal class RequestBuilder
    {
        private string _cardNumber = ValidTestData.CardNumber;
        private string _pin2 = ValidTestData.Pin2;
        private string _cvv2 =  ValidTestData.CVV2;
        private string _expireMonth = ValidTestData.ExpireMonth;
        private string _expireYear = ValidTestData.ExpireYear;
        private string _clientIp = ValidTestData.ClientIp;
        private string _type = "1002";
        private string _dateFrom = "13991010";
        private string _datetTo = "13991020";
        private string _timeFrom = "090000";
        private string _timeTo = "230000";
        private string _terminal = "Internet";


        internal RequestBuilder WithCardNumber(string cardNumber)
        {
            this._cardNumber = cardNumber;
            return this;
        }

        internal RequestBuilder WithPin2(string pin2)
        {
            this._pin2 = pin2;
            return this;
        }

        internal RequestBuilder WithCVV2(string cvv2)
        {
            this._cvv2 = cvv2;
            return this;
        }

        internal RequestBuilder WithClientIP(string clientIp)
        {
            this._clientIp = clientIp;
            return this;
        }

        internal RequestBuilder WithExpireMonth(string expireMonth)
        {
            this._expireMonth = expireMonth;
            return this;
        }

        internal RequestBuilder WithExpireYear(string expireYear)
        {
            this._expireYear = expireYear;
            return this;
        }

        internal RequestBuilder WithType(string type)
        {
            this._type = type;
            return this;
        }

        internal RequestBuilder WithDateFrom(string dateFrom)
        {
            this._dateFrom = dateFrom;
            return this;
        }

        internal RequestBuilder WithDateTo(string dateTo)
        {
            this._datetTo = dateTo;
            return this;
        }

        internal RequestBuilder WithTimeFrom(string timeFrom)
        {
            this._timeFrom = timeFrom;
            return this;
        }

        internal RequestBuilder WithTimeTo(string timeTo)
        {
            this._timeTo = timeTo;
            return this;
        }

        internal RequestBuilder WithTerminal(string terminal)
        {
            this._terminal = terminal;
            return this;
        }

        internal RequestModel Build()
        {
            return new RequestModel
            {
                CardNumber = _cardNumber,
                Pin2 = _pin2,
                CVV2 = _cvv2,
                ClientIp = _clientIp,
                ExpireYear = _expireYear,
                ExpireMonth = _expireMonth,
                Type =_type,
                DateFrom = _dateFrom,
                DateTo = _datetTo,
                TimeFrom = _timeFrom,
                TimeTo = _timeTo,
                Terminal = _terminal
            };
        }

        internal byte[] BuildRequestAsBytes() 
        {
            return Encoding.UTF8.GetBytes(Build().ToJson());
        }

    }


}
