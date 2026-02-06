using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.PersonnelAccessibleUsecase.Models
{
    public class ResultData
    {
        public List<ResultDataModel> Result { get; set; }
        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Result = ResultDataModel.Set(response)
            };
        }
    }
    public class ResultDataModel
    {
        public string Name { get; set; }
        public string SequenceCode { get; set; }
        public static List<ResultDataModel> Set(Response response)
        {
            return response.AccessibleUseCaseServiceVOList?.SharedSystemOperationVO?.Select(x => new ResultDataModel
            {
                Name = x.Name,
                SequenceCode = x.SequenceCode
            }).ToList();
        }
    }
}
