namespace Mediator.In.ModernBanking.CreateCampaignByOrganization.Models
{
    public class ResultDataModel
    {
        public string UniqueNumber { get; set; }
        public string RecordVersion { get; set; }



        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                UniqueNumber = response.UniqueNumber,
                RecordVersion = response.RecordVersion
            };
        }
    }
}
