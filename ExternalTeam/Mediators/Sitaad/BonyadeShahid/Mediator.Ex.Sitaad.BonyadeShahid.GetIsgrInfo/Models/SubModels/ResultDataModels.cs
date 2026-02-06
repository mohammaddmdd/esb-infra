using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.SubModels
{
    public class ResultData
    {
        public string IsAzdSpouse { get; set; }

        public string IsAsrSpouse { get; set; }

        public string IsShdRelated { get; set; }

        public string IsShdParent { get; set; }

        public string ApplicantId { get; set; }

        public string IsAsrChild { get; set; }

        public string IsAzd { get; set; }

        public string IsMfqSibling { get; set; }

        public string IsJbzChild { get; set; }

        public string IsShdSibling { get; set; }

        public string IsMfqSpouse { get; set; }

        public string IsAzdChild { get; set; }

        public string IsJbz { get; set; }

        public string SpouseJbzPercent { get; set; }

        public string IsJbzSpouse { get; set; }

        public string FirstName { get; set; }

        public string IsShdChild { get; set; }

        public string IsMfqParent { get; set; }

        public string ParentJbzPercent { get; set; }

        public string IsAsr { get; set; }

        public string IsAsrParent { get; set; }

        public string IsMfq { get; set; }

        public string IsShdSpouse { get; set; }

        public string IsMfqChild { get; set; }

        public string IsError { get; set; }

        public string ErrorCode { get; set; }

        public string IsAsrSibling { get; set; }

        public string LastName { get; set; }

        public string JbzPercent { get; set; }

        public string IsShd { get; set; }

        public List<string> ParentCaptivityDurationDays { get; set; }

        public List<string> CaptivityDurationDays { get; set; }

        public List<string> SpouseCaptivityDurationDays { get; set; }

        public static ResultData Set(IsargarResult data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                IsAsr = data.IsAsr,
                IsAzd = data.IsAzd,
                IsJbz = data.IsJbz,
                IsMfq = data.IsMfq,
                IsShd = data.IsShd,
                IsError = data.IsError, 
                LastName = data.LastName,
                FirstName = data.FirstName,
                ErrorCode = data.ErrorCode, 
                IsAsrChild = data.IsAsrChild,   
                IsAzdChild = data.IsAzdChild,
                IsJbzChild = data.IsJbzChild,   
                IsMfqChild = data.IsMfqChild,   
                IsShdChild = data.IsShdChild,
                JbzPercent = data.JbzPercent,
                ApplicantId = data.ApplicantId,
                IsAzdSpouse = data.IsAzdSpouse,
                IsAsrParent = data.IsAsrParent, 
                IsAsrSpouse = data.IsAsrSpouse, 
                IsJbzSpouse = data.IsJbzSpouse,
                IsMfqParent = data.IsMfqParent,
                IsMfqSpouse = data.IsMfqSpouse,
                IsShdSpouse = data.IsShdSpouse,
                IsShdParent = data.IsShdParent, 
                IsMfqSibling = data.IsMfqSibling,
                IsAsrSibling = data.IsAsrSibling,
                IsShdRelated = data.IsShdRelated,   
                IsShdSibling = data.IsShdSibling,
                SpouseJbzPercent = data.SpouseJbzPercent,
                ParentJbzPercent = data.ParentJbzPercent,
                CaptivityDurationDays = data.CaptivityDurationDays,
                SpouseCaptivityDurationDays = data.SpouseCaptivityDurationDays,
                ParentCaptivityDurationDays = data.ParentCaptivityDurationDays,
            };
        }
    }
}
