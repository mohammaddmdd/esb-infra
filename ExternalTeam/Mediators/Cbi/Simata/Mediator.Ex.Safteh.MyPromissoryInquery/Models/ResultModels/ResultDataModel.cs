using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResultModels
{
    public class ResultData
    {
        public List<SaftehInfo> SaftehInfoList { get; set; }

        internal static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                SaftehInfoList = response.Info?.Select(SaftehInfo.Set).ToList()
            };
        }
    }
}
