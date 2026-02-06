using Newtonsoft.Json;
using System.Collections.Generic;
using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.ParsianTopupSale
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        public long ReferenceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Amount { get; set; }

        public string MobileNumber { get; set; }

        public string MobileNoSender { get; set; }

        public string ProductName { get; set; }

        public string OptionalMerchantData { get; set; }

        public string CardNumber { get; set; }

        public int TerminalNo { get; set; }

        //public string Poscondition { get; set; }

        public TerminalTypeEnum TerminalType { get; set; }

        public OperatorNameEnum OperatorName { get; set; }

        public void Validate(List<string> organizationCodes)
        {            
            if (string.IsNullOrEmpty(CardNumber))
                throw new MediatorException("CardNumber Invalid", 1038);

            if (string.IsNullOrEmpty(MobileNumber) || MobileNumber.ToSafeString().Length != 11 || (!string.IsNullOrEmpty(MobileNoSender) && MobileNoSender.ToSafeString().Length != 11))            
                throw new MediatorException("MobileNumber Invalid", 1051);
            
            if (string.IsNullOrEmpty(TerminalType.ToSafeString()))            
                throw new MediatorException("TerminalType Invalid", 1212);
                
            if (string.IsNullOrEmpty(ProductName) || !Enum.IsDefined(typeof(ProductNameEnum), ProductName))            
                throw new MediatorException("ProductName Invalid", 1741);            

            if (!Enum.IsDefined(typeof(OperatorNameEnum), OperatorName) || !Enum.IsDefined(typeof(OperatorAndProductNameEnum), OperatorName + "_" + ProductName))            
                throw new MediatorException("OperatorName Invalid", 1739);
            
            if (!Enum.IsDefined(typeof(TerminalTypeEnum), TerminalType))            
                throw new MediatorException("TerminalType Invalid", 1740);
            
            if (!IsValidAmount())            
                throw new MediatorException("Amount Invalid", 1685);
            
            var referenceId = ReferenceId.ToSafeString();

            if (string.IsNullOrEmpty(referenceId) || referenceId?.Length > 12 || referenceId?.Length < 8 || !organizationCodes.Any())            
                throw new MediatorException("ReferenceId Invalid", 1149);
            

            bool isNotValidOrgCode = true;
            foreach (var item in organizationCodes)
            {
                if (referenceId.StartsWith(item))
                {
                    isNotValidOrgCode = false;
                    break;
                }
            }

            if (isNotValidOrgCode)            
                throw new MediatorException("ReferenceId Invalid ClientOrgCode", 1149);          
        }

        private bool IsValidAmount()
        {
            int[] mtnAmazing = { 10000, 20000, 50000, 100000, 200000 };

            Enum.TryParse(OperatorName + "_" + ProductName, out OperatorAndProductNameEnum operatorAndProduct);

            switch (operatorAndProduct)
            {
                case OperatorAndProductNameEnum.MTN_Normal:
                    if (Amount >= 10000 && Amount <= 500000)
                        return true;
                    break;
                case OperatorAndProductNameEnum.MTN_Amazing:
                    if (Array.IndexOf(mtnAmazing, Amount) != -1)
                        return true;
                    break;
                case OperatorAndProductNameEnum.MTN_Eternal:
                    return true;
                case OperatorAndProductNameEnum.MCI_Normal:
                    if (Amount >= 10000 && Amount <= 2000000 && ((Amount % 10000) == 0))
                        return true;
                    break;
                case OperatorAndProductNameEnum.RAY_Normal:
                    if (Amount >= 10000 && Amount <= 500000)
                        return true;
                    break;
                default:
                    return false;
            }
            return false;
        }
    }

    public enum OperatorAndProductNameEnum
    {
        MTN_Normal = 3,
        MTN_Amazing = 41,
        MTN_Eternal = 40,
        MCI_Normal = 350,
        RAY_Normal = 25

    }

    public enum ProductNameEnum
    {
        Normal = 1,
        Amazing = 2,
        Eternal = 3
    }

    public enum OperatorNameEnum
    {
        MCI = 1,
        MTN = 2,
        RAY = 3
    }

    public enum TerminalTypeEnum
    {
        Internet = 59,
        Mobile = 5,
        Pos = 14,
        ATM = 2,
        Kiosk = 43,
        Pinpad = 45
    }

}
