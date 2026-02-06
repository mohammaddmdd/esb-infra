
namespace Mediator.Ipg.GetVoucher.Models
{
    public class InputRequest
    {
        public string CardNumber { get; set; }
        
        public string Pin2 { get; set; }
        
        public string Cvv2 { get; set; }
        
        public string ExpireMonth { get; set; }
        
        public string ExpireYear { get; set; }
        
        public string Email { get; set; }
        
        public string ClientIP { get; set; }
        
        public string TransactionId { get; set; }
        
        public int DestCommandID { get; set; }
        
        public string Terminal { get; set; }
        
        public int MerchantCode { get; set; }
        
        public int TerminalCode { get; set; }
        
        public int VoucherType { get; set; }
        
        public decimal CardAmount { get; set; }
        
        public string Mobile { get; set; }
    }
}
