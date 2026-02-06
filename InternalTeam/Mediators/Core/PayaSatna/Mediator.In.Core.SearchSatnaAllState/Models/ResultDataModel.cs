using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchSatnaAllState.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            return new ResultDataModel
            {
                Result = response.SatnaAllStateSearchInfoVOs.SatnaAllStateSearchInfoVO.Select(x => new Result
                {
                    C2cPersianState = x.C2cPersianState,
                    C2cForeignState = x.C2cForeignState,
                    B2cPersianState = x.B2cPersianState,
                    B2cForeignState = x.B2cForeignState,
                    B2bPersianState = x.B2bPersianState,
                    B2bForeignState = x.B2bForeignState,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string C2cPersianState { get; set; }
        public string C2cForeignState { get; set; }
        public string B2cPersianState { get; set; }
        public string B2cForeignState { get; set; }
        public string B2bPersianState { get; set; }
        public string B2bForeignState { get; set; }
    }
}