using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Models.SubModels
{
    public class ResultData
    {
        public string ApplicantId { get; set; }

        public string CaptivityDurationDays { get; set; }

        public string FirstName { get; set; }

        public bool? IsAsr { get; set; }

        public bool? IsAsrChild { get; set; }

        public bool? IsAsrParent { get; set; }

        public bool? IsAsrSibling { get; set; }

        public bool? IsAsrSpouse { get; set; }

        public bool? IsAzd { get; set; }

        public bool? IsAzdChild { get; set; }

        public bool? IsAzdSpouse { get; set; }

        public bool? IsJbz { get; set; }

        public bool? IsJbzChild { get; set; }
        
        public bool? IsJbzSpouse { get; set; }

        public bool? IsMfq { get; set; }

        public bool? IsMfqChild { get; set; }

        public bool? IsMfqParent { get; set; }

        public bool? IsMfqSibling { get; set; }

        public bool? IsMfqSpouse { get; set; }

        public bool? IsShd { get; set; }

        public bool? IsShdChild { get; set; }

        public bool? IsShdParent { get; set; }

        public bool? IsShdRelated { get; set; }

        public bool? IsShdSibling { get; set; }

        public bool? IsShdSpouse { get; set; }

        public int? JbzPercent { get; set; }

        public string LastName { get; set; }

        public int? ParentCaptivityDurationDays { get; set; }

        public int? ParentJbzPercent { get; set; }

        public int? SpouseCaptivityDurationDays { get; set; }

        public int? SpouseJbzPercent { get; set; }

        public static ResultData Create(ResponseResultData response)
        {
            if(response is null)
                return null;

            return new ResultData
            {
                ApplicantId = response.ApplicantId,
                CaptivityDurationDays = response.CaptivityDurationDays?.LastOrDefault(),
                FirstName = !string.IsNullOrWhiteSpace(response.FirstName) ? response.FirstName : string.Empty,
                LastName = !string.IsNullOrWhiteSpace(response.LastName) ? response.LastName : string.Empty ,
                IsAsr = !string.IsNullOrWhiteSpace(response.IsAsr) ? response.IsAsr.ToSafeBool() : false,
                IsAsrChild = !string.IsNullOrWhiteSpace(response.IsAsrChild) ? response.IsAsrChild.ToSafeBool() : false,
                IsAsrParent = !string.IsNullOrWhiteSpace(response.IsAsrParent) ? response.IsAsrParent.ToSafeBool() : false,
                IsAsrSibling = !string.IsNullOrWhiteSpace(response.IsAsrSibling) ? response.IsAsrSibling.ToSafeBool() : false,
                IsAsrSpouse = !string.IsNullOrWhiteSpace(response.IsAsrSpouse) ? response.IsAsrSpouse.ToSafeBool() : false,
                IsAzd = !string.IsNullOrWhiteSpace(response.IsAzd) ? response.IsAzd.ToSafeBool() : false,
                IsAzdChild = !string.IsNullOrWhiteSpace(response.IsAzdChild) ? response.IsAzdChild.ToSafeBool() : false,
                IsAzdSpouse = !string.IsNullOrWhiteSpace(response.IsAzdSpouse) ? response.IsAzdSpouse.ToSafeBool() : false,
                IsJbz = !string.IsNullOrWhiteSpace(response.IsJbz) ? response.IsJbz?.ToSafeBool() : false,
                IsMfqChild = !string.IsNullOrWhiteSpace(response.IsMfqChild) ? response.IsMfqChild.ToSafeBool() : false,
                IsJbzChild = !string.IsNullOrWhiteSpace(response.IsJbzChild) ? response.IsJbzChild.ToSafeBool() : false,
                IsJbzSpouse = !string.IsNullOrWhiteSpace(response.IsJbzSpouse) ? response.IsJbzSpouse.ToSafeBool() : false,
                IsMfqParent = !string.IsNullOrWhiteSpace(response.IsMfqParent) ? response.IsMfqParent.ToSafeBool() : false,
                IsMfqSibling = !string.IsNullOrWhiteSpace(response.IsMfqSibling) ? response.IsMfqSibling.ToSafeBool() : false,
                IsMfqSpouse = !string.IsNullOrWhiteSpace(response.IsMfqSpouse) ? response.IsMfqSpouse.ToSafeBool() : false,
                IsShdChild = !string.IsNullOrWhiteSpace(response.IsShdChild) ? response.IsShdChild.ToSafeBool() : false,
                IsShdParent = !string.IsNullOrWhiteSpace(response.IsShdParent) ? response.IsShdParent.ToSafeBool() : false,
                IsShdRelated = !string.IsNullOrWhiteSpace(response.IsShdRelated) ? response.IsShdRelated.ToSafeBool() : false,
                IsShdSibling = !string.IsNullOrWhiteSpace(response.IsShdSibling) ? response.IsShdSibling.ToSafeBool() : false,
                IsShdSpouse = !string.IsNullOrWhiteSpace(response.IsShdSpouse) ? response.IsShdSpouse.ToSafeBool() : false,
                IsMfq = !string.IsNullOrWhiteSpace(response.IsMfq) ? response.IsMfq.ToSafeBool() : false,
                IsShd = !string.IsNullOrWhiteSpace(response.IsShd) ? response.IsShd.ToSafeBool() : false,
                JbzPercent = !string.IsNullOrWhiteSpace(response.JbzPercent) ? response.JbzPercent.ToSafeInt() : null,
                ParentCaptivityDurationDays = response.ParentCaptivityDurationDays != null && response.ParentCaptivityDurationDays.Count != 0 ? response.ParentCaptivityDurationDays.LastOrDefault().ToSafeInt() : null,
                ParentJbzPercent = !string.IsNullOrWhiteSpace(response.ParentJbzPercent) ? response.ParentJbzPercent.ToSafeInt() : null,
                SpouseCaptivityDurationDays = response.SpouseCaptivityDurationDays != null && response.SpouseCaptivityDurationDays.Count != 0 ? response.SpouseCaptivityDurationDays.LastOrDefault().ToSafeInt() : null,
                SpouseJbzPercent = !string.IsNullOrWhiteSpace(response.SpouseJbzPercent) ? response.SpouseJbzPercent.ToSafeInt() : null,                
            };
        }
    }
}
