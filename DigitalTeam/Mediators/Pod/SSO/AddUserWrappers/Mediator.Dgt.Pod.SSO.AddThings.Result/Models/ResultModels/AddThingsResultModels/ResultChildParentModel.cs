namespace Mediator.Dgt.Pod.SSO.AddThings.Result.Models.ResultModels.AddThingsResultModels
{
    public class ResultChildParent
    {
        public string NationalCode { get; set; }

        public bool? BcocrValid { get; set; }

        public string ImageUrl { get; set; }

        public string RelationType { get; set; }

        public ResultParentInfo ParentInfo { get; set; }
    }
}