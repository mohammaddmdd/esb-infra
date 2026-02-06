using System.Collections.Generic;

namespace Mediator.Hamyari.GetRequestDeposit
{

    public class SuccessResponseModel
    {
        public List<Customer> customers { get; set; }
        public BaseClass noeHesab { get; set; }
        public string sepordehJadid { get; set; }
        public int amount { get; set; }
        public string hesabeBardashteMablagheEftetah { get; set; }
        public int state { get; set; }
        public string createTime { get; set; }
        public string stateTime { get; set; }
        public string comment { get; set; }
        public string agentBranchCode { get; set; }
        public string serialNumber { get; set; }
        public string creatorPanelType { get; set; }
        public BaseClass approverSupervisor { get; set; }
        public BaseClass project { get; set; }
        public BaseClass banker { get; set; }
        public BaseClass creatorKanon { get; set; }
        public BaseClass creatorHamyar { get; set; }
        public BaseClass referenceKanon { get; set; }
        public BaseClass referenceHamyar { get; set; }
        public int requestVersion { get; set; }
       
        public string commentForCustomer { get; set; }
        public BaseClass creatorDesk { get; set; }
        public BaseClass referenceDesk { get; set; }
        public List<incapableCustomerModel> incapableCustomerModels { get; set; }
        public List<string> incapableWithdrawToolsTypes { get; set; }

    }

    public class BaseClass
    {
        public int status { get; set; }
        public string name { get; set; }
        public string code { get; set; }

    }
    public class Customer
    {
        public string name { get; set; }
        public string number { get; set; }
    }
    public class incapableCustomerModel
    {
        public string name { get; set; }
        public string number { get; set; }
        public string relationType { get; set; }
        public string portion { get; set; }
    }
}
