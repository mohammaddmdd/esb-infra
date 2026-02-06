using System;
using System.Collections.Generic;

namespace Mediator.Core.LimitGetCustomerAccountList.End
{
    public class Rootobject
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<Resultdata> ResultData { get; set; } = new List<Resultdata>();
    }

    public class Resultdata
    {
        public string AcountNumber { get; set; }
        public string Iban { get; set; }
        public Accounttype AccountType { get; set; }
        public string CreateDate { get; set; }
        public Accountstatus AccountStatus { get; set; }
        public string LastChangeDate { get; set; }
        public string ActualAmount { get; set; }
        public string AvailableAmount { get; set; }
        public string BesAmount { get; set; }
        public string BedAmount { get; set; }
        public string BlockAmount { get; set; }
        public string BlockDate { get; set; }
        public string StampCount { get; set; }
        public string SignCount { get; set; }
        public string SignDescription { get; set; }
        public Accountownershiptype AccountOwnershipType { get; set; }
        public string CreateBranchCode { get; set; }
        public Accounthavesupporttype AccountHaveSupportType { get; set; }
        public Rightofwithdrawaltype RightOfWithdrawalType { get; set; }
        public string TrusteeBranchCode { get; set; }
    }

    public class Accounttype
    {
        public string Description { get; set; }
        public string Code { get; set; }
    }

    public class Accountstatus
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }

    public class Accountownershiptype
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }

    public class Accounthavesupporttype
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }

    public class Rightofwithdrawaltype
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }
}
