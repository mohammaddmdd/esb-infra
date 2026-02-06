using Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Helpers;
using Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Shared;
using Microsoft.Extensions.Logging;


namespace Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Models.ResultModels;

public class ResultDepositType
{
    public long? Id { get; set; }

    public string TreeRoot { get; set; }

    public string Code { get; set; }

    public string Name { get; set; }

    public long? LongTermPeriod { get; set; }

    public long? CountAccount { get; set; }
    
    public ResultCurrency Currency { get; set; }

    public bool? Active { get; set; }

    public string CreationDate { get; set; }

    public string ChangeDate { get; set; }

    public string SayyahCode { get; set; }

    public static ResultDepositType Create(ResponseDepositType data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultDepositType()
        {
            Id = data.Id,
            TreeRoot = data.TreeRoot,
            Code = data.Code,
            Name = data.Name,
            LongTermPeriod = data.LongTermPeriod,
            CountAccount = data.CountAccount,
            Currency = ResultCurrency.Create(data.Currency),
            Active = data.Active,
            CreationDate = data.CreationDate.ToDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate(),
            ChangeDate = data.ChangeDate.ToDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate(),
            SayyahCode = data.SayyahCode,
        };
    }
}
