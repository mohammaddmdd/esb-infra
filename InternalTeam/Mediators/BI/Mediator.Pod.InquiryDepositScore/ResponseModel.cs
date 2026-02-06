using System.Collections.Generic;

namespace Mediator.Pod.InquiryDepositScore
{
    public class ResponseModel
    {
        public List<Report> Report { get; set; }

    }
    public class Report
    {
        public string DataDataSource_SCORE { get; set; }
        public string DataDataSource_DEPOSIT_CLOSE_DATE { get; set; }
        public string DataDataSource_DEPOSIT_STATUS { get; set; }
        public string DataDataSource_DEPOSIT_TYPE_NAME { get; set; }
        public string DataDataSource_CUSTOMER_NUMBER { get; set; }
        public string DataDataSource_DEPOSIT_NUMBER { get; set; }
        public string DataDataSource_STATUS_ID { get; set; }
        public string DataDataSource_DEPOSITTYPE_NUMBER { get; set; }
    }
}