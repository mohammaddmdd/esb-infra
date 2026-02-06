using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultLegalInquireStatus
    {
        public string Status { get; set; }

        public long? LastUpdateTime { get; set; }

        public long? InquiryTime { get; set; }

        public long? InsertTime { get; set; }

        public string LegalAuthority { get; set; }

        public string NationalCode { get; set; }

        public string BirthDate { get; set; }

        public string PhoneNumber { get; set; }

        public string SerialNumber { get; set; }

        public string ForeignCode { get; set; }

        public string LegalAuthorityResult { get; set; }

        public string TrackerId { get; set; }

        public string LegalImageUrl { get; set; }

        public string LegalVideoUrl { get; set; }

        public ResultUser User { get; set; }

        public long? TryCount { get; set; }

        public string InquiryTimeShamsi { get; set; }

        public string InquiryType { get; set; }

        public string InsertTimeShamsi { get; set; }

        public string LastUpdateTimeShamsi { get; set; }

        public static ResultLegalInquireStatus Set(ResponseLegalInquireStatus response)
        {
            if (response == null)
                return null;

            return new ResultLegalInquireStatus()
            {
                BirthDate = response.BirthDate,
                ForeignCode = response.ForeignCode,
                InquiryTime = response.InquiryTime,
                InsertTime = response.InsertTime,
                LastUpdateTime = response.LastUpdateTime,
                LegalAuthority = response.LegalAuthority,
                LegalAuthorityResult = response.LegalAuthorityResult,
                LegalImageUrl = response.LegalImageUrl,
                LegalVideoUrl = response.LegalVideoUrl,
                NationalCode = response.NationalCode,
                PhoneNumber = response.PhoneNumber,
                SerialNumber = response.SerialNumber,
                Status = response.Status,
                TrackerId = response.TrackerId,
                TryCount = response.TryCount,
                User = ResultUser.Set(response.User),
                InquiryTimeShamsi = response.InquiryTimeShamsi,
                InquiryType = response.InquiryType,
                InsertTimeShamsi = response.InsertTimeShamsi,
                LastUpdateTimeShamsi = response.LastUpdateTimeShamsi
            };
        }
    }
}
