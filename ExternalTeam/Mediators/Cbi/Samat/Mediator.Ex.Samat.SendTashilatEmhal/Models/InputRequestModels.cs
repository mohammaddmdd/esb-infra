namespace Mediator.Ex.Samat.SendTashilatEmhal.Models
{
    public class InputRequest
    {
        public string RequestNum { get; set; }

        public int EmhalType { get; set; }

        public int EmhalBase { get; set; }

        public int ContractType { get; set; }

        public string EmhalDate { get; set; }

        public decimal EmhalAmount { get; set; }

        public decimal EmhalBnft { get; set; }

        public string EndDate { get; set; }
    }
}
