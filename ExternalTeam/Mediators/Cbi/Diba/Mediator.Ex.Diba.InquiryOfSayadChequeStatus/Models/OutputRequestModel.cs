namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models
{
    public class OutputRequest
    {
        public string ChequeSerial { get; set; }

        internal static OutputRequest Create(InputRequest model)
        {
            if (model == null)
                return null;

            return new OutputRequest
            {
                ChequeSerial = model.ChequeSerial
            };
        }
    }
}
