namespace Mediator.Ipg.PinChange
{
    public class PinChangeRequest
    {
        public string CardNumber { get; set; }        
        public string Pin2 { get; set; }        
        public string Cvv2 { get; set; }        
        public string ExpireMonth { get; set; }        
        public string ExpireYear { get; set; }        
        public string Email { get; set; }        
        public string ClientIP { get; set; }        
        public string Terminal { get; set; }
        public string OldPin { get; set; }
        public string PinType { get; set; }
        public string NewPin { get; set; }
        public string CardHolderMobileNo { get; set; }
    }
}
