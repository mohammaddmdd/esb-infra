using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchPayaAllState.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            return new ResultDataModel
            {
                Result = response.AchAllStateSearchInfoVOs.ACHAllStateSearchInfoVO.Select(x => new Result
                {
                    CtPersianState = x.CtPersianState,
                    CtForeignState = x.CtForeignState,
                    FrPersianState = x.FrPersianState,
                    FrForeignState = x.FrForeignState,
                    IctPersianState = x.IctPersianState,
                    IctForeignState = x.IctForeignState,
                    RctPersianState = x.RctPersianState,
                    RctForeignState = x.RctForeignState
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string CtPersianState { get; set; }
        public string CtForeignState { get; set; }
        public string FrPersianState { get; set; }
        public string FrForeignState { get; set; }
        public string IctPersianState { get; set; }
        public string IctForeignState { get; set; }
        public string RctPersianState { get; set; }
        public string RctForeignState { get; set; }
    }
}
