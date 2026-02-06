using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.SearchLoanFileByFileNumber
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
    public class InstallmentVO
    {
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "interest")]
        public string Interest { get; set; }
        [XmlElement(ElementName = "penalty")]
        public string Penalty { get; set; }
        //[XmlElement(ElementName = "isPayed")]
        //public string IsPayed { get; set; }
        [XmlElement(ElementName = "deliveryDate")]
        public string DeliveryDate { get; set; }
        [XmlElement(ElementName = "mainAmount")]
        public string MainAmount { get; set; }
        [XmlElement(ElementName = "payedAmount")]
        public string PayedAmount { get; set; }


        //    Status0 = 0,//جاری
        //    Status1 = 1,//سررسید
        //    Status2 = 2, //معوق
        //    Status3 = 3,//مشکوک الوصول 
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }

        [XmlElement(ElementName = "lastPaymentDate")]
        public string LastPaymentDate { get; set; }
        //[XmlElement(ElementName = "installmentPaymentVOs")]
        //public string InstallmentPaymentVOs { get; set; }
    }

    [XmlRoot(ElementName = "installmentVOs")]
    public class InstallmentVOs
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
        public List<InstallmentVO> InstallmentVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.LoanFileReturnVO")]
    public class LoanFileReturnVO
    {
        [XmlElement(ElementName = "installmentVOs")]
        public InstallmentVOs InstallmentVOs { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    public class InstallmentVOResult
    {
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public string DeliveryDate { get; set; }
        public string MainAmount { get; set; }
        public string PayedAmount { get; set; }
        public string LastPaymentDate { get; set; }

        public InstallmentVOResult(InstallmentVO installmentVO)
        {
            Amount = installmentVO.Amount;
            Interest = installmentVO.Interest;
            Penalty = installmentVO.Penalty;
            DeliveryDate = installmentVO.DeliveryDate;
            LastPaymentDate = installmentVO.LastPaymentDate;
            MainAmount = installmentVO.MainAmount;
            PayedAmount = installmentVO.PayedAmount;         
        }
    }

    public class InstallmentVOsResult
    {
        public List<InstallmentVOResult> InstallmentVOListResult { get; set; }

        public InstallmentVOsResult(List<InstallmentVO> list)
        {
            InstallmentVOListResult = new List<InstallmentVOResult>();
            foreach (var item in list)
            {
                InstallmentVOListResult.Add(new InstallmentVOResult(item));
            }
        }
    }
}