using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BranchGateWebService.InquiryAccountInfo
{
    public class Person : GeneralVO
    {
        private string _cid;
        private string _id;
        private string _approveDate;
        private string _createDate;
        private string _createTime;
        private string _createBranchCode;
        private string _shahab;
        private string _customerId;


        public string cid { get => _cid.ToSafeDigit(); set => _cid = value; }
        public string id { get => _id.ToSafeDigit(); set => _id = value; }
        public string approveDate { get => MakeGregorianDateString(_approveDate); set => _approveDate = value; }
        public string createDate { get => MakeCreateDateString(_createDate); set => _createDate = value; }
        public string createTime { get => MakeCreateTimeString(_createTime); set => _createTime = value; }
        public string createBranchCode { get => _createBranchCode.ToSafeDigit(); set => _createBranchCode = value; }
        public string shahab { get => _shahab.ToSafeDigit(); set => _shahab = value; }
        public string customerId { get => _customerId.ToSafeDigit(); set => _customerId = value; }







        private string MakeGregorianDateString(string approverString)
        {
            if (DateTime.TryParse(approverString, out var persianDate))
            {
                var date = new DateTime(persianDate.Year, persianDate.Month, persianDate.Day, new System.Globalization.PersianCalendar());
                return date.ToString("yyyyMMdd");
            }
            return "0";
        }


        private string MakeCreateDateString(string dateString)
        {
            return dateString.Replace("/", "");
        }

        private string MakeCreateTimeString(string timeString)
        {
            return timeString.Replace(":", "").Substring(0, 6);
        }

    }
}
