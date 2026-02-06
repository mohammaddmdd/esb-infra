using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.In.InquiryIbanReceiveCbi.Helpers;
using Mediator.Ex.In.InquiryIbanReceiveCbi.Shares;
using System.Collections.Generic;
using SharedLibrary_Temp;
using System.Linq;

namespace Mediator.Ex.In.InquiryIbanReceiveCbi.Models
{
    public class InputRequest
    {
        public string Iban { get; set; }
        public string PaymentCode { get; set; }
        public string ReferenceNumber { get; set; }
        public string ApplicantBicCode { get; set; }
        public string Reserve01 { get; set; }
        public string Reserve02 { get; set; }
        public string Reserve03 { get; set; }

        public void Validate(string bankIds, string bankBicCodeStr)
        {
            if (string.IsNullOrWhiteSpace(Iban))
                throw new MediatorException("IbanIsNullEmpty", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.NotEnteredRequiredParam, ParamName = nameof(Iban) } });

            if (!Iban.Remove(0, 2).All(char.IsDigit) || !Iban.ToLower().StartsWith("ir"))
                throw new MediatorException("InvalidIban", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidIBANNumber } });

            if (Iban.Length != 26)
                throw new MediatorException("InvalidIbanLength", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidIbanLength } });

            if (CommonHelper.IsSheba(Iban))
            {
                if (!bankIds.SplitString(",").Any(x => x == Iban.Substring(4, 3)))
                    throw new MediatorException("InvalidIBANNumber", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidIBANNumber } });
            }
            else
                throw new MediatorException("InvalidIBANNumber", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidIBANNumber } });

            //if (string.IsNullOrWhiteSpace(ReferenceNumber))
            //    throw new MediatorException("RefNumIsNullOrEmpty", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.NotEnteredRequiredParam, ParamName = nameof(ReferenceNumber) } });


            //if (ReferenceNumber.Length > 20)
            //    throw new MediatorException("InvalidRefNumLength", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidRefNumLength } });


            //if (!ReferenceNumber.All(char.IsDigit))
            //    throw new MediatorException("InvalidRefNum", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidRefrenceNumber } });

            if (!string.IsNullOrWhiteSpace(PaymentCode) && PaymentCode.Length > 30)
                throw new MediatorException("PaymentCodeInvalidLength", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidPaymentCodeLength } });

            if (!string.IsNullOrWhiteSpace(Reserve01) && Reserve01.Length > 30)
                throw new MediatorException("Reserve01InvalidLength", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidReserve01Length } });


            if (!string.IsNullOrWhiteSpace(Reserve02) && Reserve02.Length > 30)
                throw new MediatorException("Reserve02InvalidLength", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidReserve02Length } });

            if (!string.IsNullOrWhiteSpace(Reserve03) && Reserve03.Length > 30)
                throw new MediatorException("Reserve03InvalidLength", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidReserve03Length } });

            if (string.IsNullOrWhiteSpace(ApplicantBicCode))
                throw new MediatorException("AppBicCodeNullOrEmpty", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.NotEnteredRequiredParam, ParamName = nameof(ApplicantBicCode) } });

            if (ApplicantBicCode.Length != 11)
                throw new MediatorException("AppBicCodeInvalidLength", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidBankBicCodeLength } });

            //if (!bankBicCodeStr.SplitString(",").Select(b => b.ToLower()).ToList().Contains(ApplicantBicCode.ToLower()))
            //    throw new MediatorException("InvalidApplicantBicCode", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.InvalidBankBicCode } });

        }
    }
}