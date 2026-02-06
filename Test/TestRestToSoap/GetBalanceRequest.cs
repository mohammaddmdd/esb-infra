using System;
using System.Collections.Generic;
using System.Text;

namespace TestRestToSoap
{
    public class GetBalanceRequest
    {
        public string CardNumber { get; set; }        
        public string Pin2 { get; set; }        
        public string Cvv2 { get; set; }        
        public string ExpireMonth { get; set; }        
        public string ExpireYear { get; set; }        
        public string Email { get; set; }        
        public string ClientIP { get; set; }        
        public string LoadCard { get; set; }        
        public string Terminal { get; set; }        
        public string AppName { get; set; }        
        public string CardHolderMobileNo { get; set; }        
      }
}
