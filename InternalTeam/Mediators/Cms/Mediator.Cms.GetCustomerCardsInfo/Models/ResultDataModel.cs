using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCustomerCardsInfo.Models
{
    public class ResultDataModel
    {
        public string AccountType { get; set; }
        public string CardAccountCreditType { get; set; }
        public string CardPan { get; set; }
        public string CardType { get; set; }
        public string Cvv2 { get; set; }
        public string ExpireDate { get; set; }
        public bool HasPhysicalCard { get; set; }
        public bool HasPin3 { get; set; }
        public string Pin3ExpireDate { get; set; }
        public string HotCardRequestSrc { get; set; }
        public string MainDepositNumber { get; set; }
        public string Pin1ValidationType { get; set; }
        public string Pin2State { get; set; }
        public string Pin2ValidationType { get; set; }
        public bool ReadyToDeliver { get; set; }
        public string Status { get; set; }
        public bool SupportQRCode { get; set; }
        public List<string> SubsidiaryAccountNumbers { get; set; }
        public string ChangeStateCause { get; set; }
        public string PhysicalCardState { get; set; }
        public string CardState { get; set; }
        public string ProviderType { get; set; }

        public static List<ResultDataModel> Set(ResponseModel responseModel, string cryptographyResponsePublicKey)
        {

            return responseModel.Cards?.CardVO?.Select(x => new ResultDataModel
            {
                AccountType = x.AccountType,
                CardAccountCreditType = x.CardAccountCreditType,
                CardPan = x.CardPAN,
                CardType = x.CardType,
                Cvv2 = Encrypt(x.Cvv2, cryptographyResponsePublicKey),
                ExpireDate = x.ExpireDate,
                HasPhysicalCard = x.HasPhysicalCard,
                HasPin3 = x.HasPin3,
                Pin3ExpireDate = x.Pin3ExpireDate,
                HotCardRequestSrc = x.HotCardRequestSrc,
                MainDepositNumber = x.MainDepositNumber,
                Pin1ValidationType = x.Pin1ValidationType,
                Pin2State = x.Pin2State,
                Pin2ValidationType = x.Pin2ValidationType,
                ReadyToDeliver = x.ReadyToDeliver,
                Status = x.State,
                SupportQRCode = x.SupportQRCode,
                SubsidiaryAccountNumbers = x.SubsidiaryAccountNumbers?.String,
                ChangeStateCause = x.ChangeStateCause,
                PhysicalCardState = x.PhysicalCardState,
                CardState = x.CardState,
                ProviderType = x.ProviderType
            }).ToList();
        }

        private static string Encrypt(string data, string key)
        {
            byte[] encryptedData;
            var byteData = data.ConvertToBytes();
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(key);
                encryptedData = rsa.Encrypt(byteData, false);
            }
            return Convert.ToBase64String(encryptedData);
        }
    }
}
