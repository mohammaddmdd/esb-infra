namespace Mediator.Ex.FavaCar.SaveAdvocacyUsersFromBank.Models
{
    public class InputRequest
    {       
        public string Nationalcode { get; set; }        
             
        public long Price { get; set; }
       
        public string DateTime { get; set; }
        
        public string AccountNumber { get; set; }
       
        public string ShabaNumber { get; set; }

        public string Mobile { get; set; }

        public int? Status { get; set; }
    }
}
