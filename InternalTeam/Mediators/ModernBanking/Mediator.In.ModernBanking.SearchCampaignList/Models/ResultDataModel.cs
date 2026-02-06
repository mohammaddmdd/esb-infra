namespace Mediator.In.ModernBanking.SearchCampaignList.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(List<BatchSearchCampaignResponse> responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel
                .Select(x => new ResultData
                {
                    UniqueNumber = x.UniqueNumber,
                    CampaignName = x.CampaignName,
                    Description = x.Description,
                    OrganizationRelationUniqueNumber = x.OrganizationRelationUniqueNumber,
                    ParentOrganizationUniqueNumber = x.ParentOrganizationUniqueNumber,
                    ChildOrganizationUniqueNumber = x.ChildOrganizationUniqueNumber,
                    ParentOrganizationName = x.ParentOrganizationName,
                    ChildOrganizationName = x.ChildOrganizationName,
                    CreateDate = x.CreateDate,
                    ExpireDate = x.ExpireDate,
                    RecordStatus = x.RecordStatus,
                    RecordVersion = x.RecordVersion,
                    Limitations = x.Limitations?.Select(y => new Limitation
                    {
                        Value = y?.Value,
                        ActionType = y?.ActionType,
                        PeriodType = y?.PeriodType,
                        ValueType = y?.ValueType,
                    }).ToList()
                }).ToList()
            };
        }
    }
    public class ResultData
    {
        public string UniqueNumber { get; set; }

        public string CampaignName { get; set; }

        public string Description { get; set; }

        public string OrganizationRelationUniqueNumber { get; set; }

        public string ParentOrganizationUniqueNumber { get; set; }

        public string ChildOrganizationUniqueNumber { get; set; }

        public string ParentOrganizationName { get; set; }

        public string ChildOrganizationName { get; set; }

        public string CreateDate { get; set; }

        public string ExpireDate { get; set; }

        public string RecordStatus { get; set; }

        public string RecordVersion { get; set; }

        public List<Limitation> Limitations { get; set; }
    }
}
