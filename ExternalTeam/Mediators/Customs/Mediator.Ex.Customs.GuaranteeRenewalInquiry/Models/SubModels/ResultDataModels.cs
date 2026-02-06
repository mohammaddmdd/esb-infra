
namespace Mediator.Ex.Customs.GuaranteeRenewalInquiry.Models.SubModels
{
    public class ResultDataModel
    {
        public string CustomsGuaranteeNumbe { get; set; }

        public static ResultDataModel Set(Response response)
        {
            return new ResultDataModel();
        }
    }
}
