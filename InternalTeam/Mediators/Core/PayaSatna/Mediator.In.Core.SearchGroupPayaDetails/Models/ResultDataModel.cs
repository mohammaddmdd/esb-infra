using Mediator.In.Core.SearchGroupPayaDetails.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchGroupPayaDetails.Models
{
    internal class ResultData
    {
        public List<ResultSearchGroupPaya> SearchGroupPaya { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                SearchGroupPaya = data.AchAsyncGroupCTServiceVO?.SearchAsyncGroupCTServiceVO?.Select(ResultSearchGroupPaya.Create).ToList()
            };
        }
    }
}