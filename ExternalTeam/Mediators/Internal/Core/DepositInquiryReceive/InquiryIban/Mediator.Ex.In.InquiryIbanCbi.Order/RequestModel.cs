using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;

namespace Mediator.Ex.In.InquiryIbanCbi.Order
{
    public class RequestModel
    {
        public string Iban { get; set; }
        public string PaymentCode { get; set; }
        public string ReferenceNumber { get; set; }
        public string ApplicantBicCode { get; set; }
        public string Reserve01 { get; set; }
        public string Reserve02 { get; set; }
        public string Reserve03 { get; set; }

        internal void Validate()
        {

            if (string.IsNullOrWhiteSpace(Iban) || Iban.Length != 26 || !Iban.Remove(0, 2).All(char.IsDigit) || !Iban.ToLower().StartsWith("ir"))
                throw new MediatorException("IbanIsNullEmptyOrInvalid", 1038, new object[] { "InvalidParam", "Iban" });

            if (string.IsNullOrWhiteSpace(ReferenceNumber) || ReferenceNumber.Length > 20 || !ReferenceNumber.All(char.IsDigit))
                throw new MediatorException("ReferenceNumberIsNullEmptyOrInvalid", 1038, new object[] { "InvalidParam", "ReferenceNumber" });

            if (!string.IsNullOrWhiteSpace(PaymentCode) && PaymentCode.Length > 30)
                throw new MediatorException("PaymentCodeHasInvalidLength", 1038, new object[] { "InvalidParam", "PaymentCode" });

            if (!string.IsNullOrWhiteSpace(Reserve01) && Reserve01.Length > 30)
                throw new MediatorException("Reserve01HasInvalidLength", 1038, new object[] { "InvalidParam", "Reserve01" });

            if (!string.IsNullOrWhiteSpace(Reserve02) && Reserve02.Length > 30)
                throw new MediatorException("Reserve02HasInvalidLength", 1038, new object[] { "InvalidParam", "Reserve02" });

            if (!string.IsNullOrWhiteSpace(Reserve03) && Reserve03.Length > 30)
                throw new MediatorException("Reserve03HasInvalidLength", 1038, new object[] { "InvalidParam", "Reserve03" });

            if (string.IsNullOrWhiteSpace(ApplicantBicCode) || ApplicantBicCode.Length != 11)
                throw new MediatorException("ApplicantBicCodeIsNullEmptyOrHasInvalidLength", 1038, new object[] { "InvalidParam", "ApplicantBicCode" });

            //var bankBicList = dispatcherMessage.ApiOptions["BankBicCode"]
            //                   .SplitString(",").Select(b => b.ToLower()).ToList();

            //if (!bankBicList.Contains(ApplicantBicCode.ToLower()))
            //    throw new MediatorException("InvalidApplicantBicCode", 1038, new object[] { "InvalidParam", "ApplicantBicCode" });
        }
    }
}
