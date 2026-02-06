using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.LoadSystemOperations.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.SystemOperationVOS == null ||
                response.SystemOperationVOS.LoadSystemOperationVOList == null ||
                !response.SystemOperationVOS.LoadSystemOperationVOList.AnyNotNull())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.SystemOperationVOS.LoadSystemOperationVOList.Select(x => new ResultData
                {
                    Id = x.Id,
                    Name = x.Name,
                    SequenceCode = x.SequenceCode,
                    SubSystemId = x.SubSystemId
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string Id { get; set; }
        public string SubSystemId { get; set; }
        public string Name { get; set; }
        public string SequenceCode { get; set; }
    }

}
