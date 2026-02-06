using Mediator.In.Core.PersonalAccessible.Models;
using Mediator.In.Core.PersonalAccessible.Models.ResultModels;
using Mediator.In.Core.PersonalAccessible.Shared;
using System.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public static Result CreateSuccessfull(string response)
        {
            var useCaseService = response.LoadXml().Element("accessibleUseCaseServiceVOList").Elements().Where(x => x.Name == "com.fanap.business.management.valueobjects.SharedSystemOperationVO").ToList();
            return new Result
            {
                IsSuccess = true,
                RsCode = (int)RsCodeTypes.SuccessResult,
                ErrorList = null,
                Message = RandomGenerator.StringMaker.GetNumeric(5),
                ResultData = useCaseService.Select(x => new ResultData()
                {
                    SequenceCode = x.Element("sequenceCode").Value,
                    Name = x.Element("name").Value,
                    Subsystem = x.Element("subSystem").Value
                }).ToList()
            };
        }
    }
}
