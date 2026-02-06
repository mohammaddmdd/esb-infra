using System.Collections.Generic;

namespace Mediator.Hamyari.GetRequestDeposit
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public Resultdata ResultData { get; set; }
    }

    public class Resultdata
    {
        public ResultCustomer[] Customers { get; set; }
        public BaseResultClass NoeHesab { get; set; }
        public string NewDepositNumber { get; set; }
        public int Amount { get; set; }
        public string DepositNumber { get; set; }
        public int State { get; set; }
        public string CreateTime { get; set; }
        public string StateTime { get; set; }
        public string Comment { get; set; }
        public string AgentBranchCode { get; set; }
        public string SerialNumber { get; set; }
        public string CreatorPanelType { get; set; }
        public BaseResultClass ApproverSupervisor { get; set; }
        public BaseResultClass Project { get; set; }
        public BaseResultClass Banker { get; set; }
        public BaseResultClass CreatorKanon { get; set; }
        public BaseResultClass CreatorHamyar { get; set; }
        public BaseResultClass ReferenceKanon { get; set; }
        public BaseResultClass ReferenceHamyar { get; set; }
        public int RequestVersion { get; set; }

        public string CommentForCustomer { get; set; }
        public BaseResultClass CreatorDesk { get; set; }
        public BaseResultClass ReferenceDesk { get; set; }
        public List<IncapableCustomer> IncapableCustomerModels { get; set; }
        public List<string> IncapableWithdrawToolsTypes { get; set; }
    }

    public class BaseResultClass
    {
        public int Status { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }

    public class ResultCustomer
    {
        public string Name { get; set; }
        public string Number { get; set; }
    }

    public class ErrorResult
    {
        public string Message { get; set; }
        public int ErrorCode { get; set; }
    }

    public class IncapableCustomer
    {
        public string Name { get; set; }
        public string Number { get; set; }
        public string RelationType { get; set; }
        public string Portion { get; set; }
    }

}
