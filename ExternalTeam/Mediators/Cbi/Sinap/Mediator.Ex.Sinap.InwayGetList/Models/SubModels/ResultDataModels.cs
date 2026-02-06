using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Sinap.InwayGetList.Models.SubModels
{
    public class ResultData
    {
        public List<InwayInfoResult> InwayInfoList { get; set; }

        public static ResultData Set(InwayGetListResult response)
        {
            if ( response?.InwayInfo == null || !response.InwayInfo.Any()) 
                return null;

            return new ResultData
            {
                InwayInfoList = response.InwayInfo.Select(InwayInfoResult.Set).ToList()
            };
        }
    }
}
