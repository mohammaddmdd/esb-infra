namespace Mediator.In.Sayah.SelfDeclaredResidenceInquiry.Models
{
    public class OutputRequestModel
    {

        public string NationalCode { get; set; }
        public string PostCode { get; set; }
        public bool? IsForeigner { get; set; }
        public static OutputRequestModel Create(InputRequestModel inputRequestModel)
        {
            var nationalCode = !string.IsNullOrEmpty(inputRequestModel.Customer.NationalCd) ? inputRequestModel.Customer.NationalCd : inputRequestModel.Customer.LegalId;

            return new OutputRequestModel 
            {
            IsForeigner =( inputRequestModel.Customer.CustomerType =="3" || inputRequestModel.Customer.CustomerType == "4"),
            NationalCode = nationalCode,
            PostCode = inputRequestModel.Customer.PostCode,
            };
        }
    }
}
