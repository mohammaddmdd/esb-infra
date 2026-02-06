namespace Mediator.In.Ach.InquiryCeilingAndFloorAmount.Models
{
    public class ResponseModel
    {
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public decimal BranchMaxAmount { get; set; }
        public bool IS_SUCCESS { get; set; }
        public int RS_CODE { get; set; }
        public string MESSAGE { get; set; }
    }
}
