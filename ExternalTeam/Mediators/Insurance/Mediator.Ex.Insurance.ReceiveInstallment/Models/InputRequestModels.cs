using Mediator.Ex.Insurance.ReceiveInstallment.Models.SubModels;

namespace Mediator.Ex.Insurance.ReceiveInstallment.Models
{
    public class InputRequest
    {
        public string ControlCode { get; set; }

        public string AccountNumber { get; set; }        

        public string BankCode { get; set; }

        public string GatewayTypeCode { get; set; }

        public List<SystemMetaData> DebtorSystemMetaData { get; set; }

        public List<SystemMetaData> CreditorSystemMetaData { get; set; }
    }    
}
