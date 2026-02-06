using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Models;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.RequestModelBuilder
{
    public class OutputRequestModelBuilder
    {
        public static OutputRequestTest Create(InputRequestTest inputModel)
        {
            return new OutputRequestTest
            {
                ChequeSerial = inputModel.ChequeSerial,
            };
        }
    }
}
