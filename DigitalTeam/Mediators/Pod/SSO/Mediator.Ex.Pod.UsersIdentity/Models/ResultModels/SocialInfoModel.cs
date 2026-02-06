using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultSocialInfo
    {
        public string Type { get; set; }

        public ResultToken Tokens { get; set; }

        public bool? Main { get; set; }

        public long? Timestamp { get; set; }

        public ResultBpiProfile BpiProfile { get; set; }

        public ResultPodProfile PodProfile { get; set; }

        public static ResultSocialInfo Set(ResponseSocialInfo response)
        {
            if (response == null)
                return null;

            return new ResultSocialInfo()
            {
                BpiProfile = ResultBpiProfile.Set(response.BpiProfile),
                Main = response.Main,
                PodProfile = ResultPodProfile.Set(response.PodProfile),
                Timestamp = response.Timestamp,
                Tokens = ResultToken.Set(response.Tokens),
                Type = response.Type
            };
        }
    }
}
