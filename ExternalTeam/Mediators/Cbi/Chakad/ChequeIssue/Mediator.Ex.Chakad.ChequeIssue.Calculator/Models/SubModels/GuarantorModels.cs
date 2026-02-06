namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels
{
    public class InputGuarantor
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class OutputGuarantor
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputGuarantor Set(InputGuarantor inputGuarantor)
        {
            if (inputGuarantor == null)
                return null;

            return new OutputGuarantor()
            {
                IdCode = inputGuarantor.IdCode,
                IdType = inputGuarantor.IdType,
                Name = inputGuarantor.Name,
                ShahabId = inputGuarantor.ShahabId
            };
        }
    }
}
