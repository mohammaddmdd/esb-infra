using Mediator.Dgt.Pod.SSO.AddThings.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models.ResultModels
{
    public class ResultChildParent
    {
        public string NationalCode { get; set; }

        public bool? BcocrValid { get; set; }

        public string ImageUrl { get; set; }

        public string RelationType { get; set; }

        public ResultParentInfo ParentInfo { get; set; }

        public static ResultChildParent Create(ResponseChildParent data)
        {
            if (data == null)
                return null;

            return new ResultChildParent()
            {
                NationalCode = data.NationalCode,
                BcocrValid = data.BcocrValid,
                ImageUrl = data.ImageUrl,
                RelationType = data.RelationType,
                ParentInfo = ResultParentInfo.Create(data.ParentInfo)
            };
        }
    }
}
