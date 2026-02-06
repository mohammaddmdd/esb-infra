namespace Fanap.IPG.Common.Models
{
    public class ThirdPartyGetCardInfoInputModel
    {
        public string Cardnumber { get; set; }
        public string DestinationCardNumber { get; set; }
        public  string Pin2 { get; set; } 
        public string Cvv2 { get; set; } 
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; } 
        public int Amount { get; set; } 
        public string ClientIp { get; set; } 
        public int Terminal { get; set; } 
        public string Mobile { get; set; } 
        public string JsonData { get; set; }
        public string TransactionId { get; set; }
    }

    public class ThirdPartyTransferInputModel
    {
        public string Cardnumber { get; set; }
        public string DestinationCardNumber { get; set; }
        public  string Pin2 { get; set; } 
        public string Cvv2 { get; set; } 
        public int ExpireMonth { get; set; }
        public int ExpireYear { get; set; } 
        public int Amount { get; set; } 
        public string ClientIp { get; set; } 
        public int Terminal { get; set; } 
        public long AuthorizeRefrenceNum { get; set; } 
        public string TransactionId { get; set; } 
    }


    
}
