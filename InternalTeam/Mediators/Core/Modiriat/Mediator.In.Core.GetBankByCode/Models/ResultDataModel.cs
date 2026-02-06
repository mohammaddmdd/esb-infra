using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetBankByCode.Models
{
    public class ResultDataModel
    {
        public List<BankVO> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.BankVOS == null ||
                response.BankVOS?.BankVO == null ||
                !response.BankVOS.BankVO.AnyNotNull())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.BankVOS?.BankVO?.Select(x => new BankVO
                {
                    Code = x.Code,
                    ForeignName = x.ForeignName,
                    GlobalCode = x.GlobalCode,
                    Name = x.Name,
                    SwiftCode = x.SwiftCode
                }).ToList()
            };
        }
    }
}

