using Newtonsoft.Json;

namespace Mediator.BillCharge.TransactionDetails.Models
{
    public class OutputRequestModel
    {
        public string Guid { get; set; }
        public string Sender { get; set; }
        //bill=1 charge=2 charity = 4 topup =3
        public string OrigGuid { get; set; }
    }

}
