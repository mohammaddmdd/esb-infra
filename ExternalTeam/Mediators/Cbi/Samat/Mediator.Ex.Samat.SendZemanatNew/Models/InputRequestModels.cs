using Mediator.Ex.Samat.SendZemanatNew.Models.SubModels;

namespace Mediator.Ex.Samat.SendZemanatNew.Models
{   
    public class InputRequest 
    {
        public InputCustomer Customer { get; set; }

        public InputZemanatNew ZemanatNew { get; set; }
    }
}
