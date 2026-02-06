using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Client : Entity
    {
        public Client()
        {
            ClientIps = new List<ClientIp>();
            StaticValues = new List<StaticValue>();
            ClientAccounts=new List<ClientAccount>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string ApiKey { get; set; }
        public string PublicKey { get; set; }
        public bool Enabled { get; set; }
        public DateTime RegisterDate { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public List<Subscription> Subscriptions { get; set; }
        public string CryptographyResponsePublicKey { get; set; }
        public string CIFAuthNickname { get; set; }
        public string CIFAuthPassword { get; set; }
        public string BasicAuthUsername { get; set; }
        public string BasicAuthPassword { get; set; }
        public string BasicAuthGateIndex { get; set; }
        public string BasicAuthGateType { get; set; }
        public string RedirectAddresses { get; set; }
        public int? ArdInvoiceVerificationTimeout { get; set; }
        public string SharedSecret { get; set; }
        public string OrganizationCode { get; set; }
        public string ValidAccounts { get; set; }
        public string SSOClientId { get; set; }
        public List<ClientIp> ClientIps { get; set; }
        public string MobileNumber { get; set; }
        public string CIFStaticPassword { get; set; }
        public List<StaticValue> StaticValues { get; set; }
        public List<ClientAccount> ClientAccounts { get; set; }

        public List<ClientBusinessRuleAccess> Childs { get; set; }

        //public List<ClientBusinessRuleAccess> Parents { get; set; }

    }
}