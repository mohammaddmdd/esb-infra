using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ClientUpdateModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ApiKey { get; set; }
        public string PublicKey { get; set; }
        public string CryptographyResponsePublicKey { get; set; }
        public bool IsEnabled { get; set; }
        public EntityStatus EntityStatus { get; set; }
        public string Nickname { get; set; }
        public string Password { get; set; }
        public string PasswordMain { get; set; }
        public string ValidAccounts { get; set; }
        public string OrganizationCode { get; set; }
        public string SSOClientId { get; set; }
        public string MobileNumber { get; set; }
        public string CIFStaticPassword { get; set; }
        public string CIFStaticPasswordMain { get; set; }
        public string BasicAuthUsername { get; set; }
        public string BasicAuthPassword { get; set; }
        public string BasicAuthPasswordMain { get; set; }
        public string BasicAuthGateIndex { get; set; }
        public string BasicAuthGateType { get; set; }

    }
}