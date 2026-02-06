using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchAssuranceWithCustomerNumber.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.AssuranceDTOList?.AssuranceDTO?
                .Select(item => new ResultData
                {
                    AssuranceSerial = item.AssuranceSerial,
                    AssuranceName = item.AssuranceName,
                    AssurancePrice = item.AssurancePrice,
                    UsedAssurancePrice = item.UsedAssurancePrice,
                    SubSystem = item.SubSystem,
                    Identifier = item.Identifier,
                    UsedPerIdentifier = item.UsedPerIdentifier
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string AssuranceSerial { get; set; }
        public string AssuranceName { get; set; }
        public string AssurancePrice { get; set; }
        public string UsedAssurancePrice { get; set; }
        public string SubSystem { get; set; }
        public string Identifier { get; set; }
        public string UsedPerIdentifier { get; set; }
    }
}
