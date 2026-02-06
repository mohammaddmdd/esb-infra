using System;
using System.Collections.Generic;
using System.Text;
using MediatorTests.Shared;

namespace MediatorTests.Public.Pichak.TransferCheque
{
    internal class ResponseBuilder
    {
        #region properties & constructors
        private readonly string endNew = "9902310572630114";
        private readonly string endNew2 = "9902310572630113";
        private readonly string execDate = ValidTestData.AShamsiDate;
        private readonly string execDate2 = ValidTestData.AShamsiDate;
        private readonly string amount = Faker.RandomNumber.Next(1, 100).ToString();
        private readonly string amount2 = Faker.RandomNumber.Next(1, 100).ToString();
        private readonly string bank = "TTBIIRTHXXX";
        private readonly string state = "registered";
        private readonly string datetime = "1399/02/31-13:27.32.558";
        private readonly string datetime2 = "1399/01/31-13:27.32.558";
        private readonly string sheb = ValidTestData.IbanWithIR;
        private readonly string sheb2 = ValidTestData.IbanWithIR;
        private readonly string branchId = "0";
        private readonly string branchId2 = "2";
        private readonly string srcDepositNumber = ValidTestData.DepositNumber;
        private readonly string srcDepositNumber2 = ValidTestData.DepositNumber;
        private readonly string srcIban = ValidTestData.IbanWithIR;
        private readonly string srcIban2 = ValidTestData.IbanWithIR;

        #endregion

        internal string BuildEmptyCoreSuccessResponse()
        {
            return $@"<list>
                      </list>";
        }

        internal string BuildCoreSuccessResponse()
        {
            return $@"<list>
                      <com.fanap.ach.classes.OrderPack>
                        <endNew>{endNew}</endNew>
                        <execDate>{execDate}</execDate>
                        <amount>{amount}</amount>
                        <bank>{bank}</bank>
                        <state>{state}</state>
                        <datetime>{datetime}</datetime>
                        <sheb>{sheb}</sheb>
                        <branchId>{branchId}</branchId>
                        <srcIban>{srcIban}</srcIban>
                        <srcDepositNumber>{srcDepositNumber}</srcDepositNumber>
                      </com.fanap.ach.classes.OrderPack>
                      <com.fanap.ach.classes.OrderPack>
                        <endNew>{endNew2}</endNew>
                        <execDate>{execDate2}</execDate>
                        <amount>{amount2}</amount>
                        <bank>{bank}</bank>
                        <state>{state}</state>
                        <datetime>{datetime2}</datetime>
                        <sheb>{sheb2}</sheb>
                        <branchId>{branchId2}</branchId>
                        <srcIban>{srcIban2}</srcIban>
                        <srcDepositNumber>{srcDepositNumber2}</srcDepositNumber>
                      </com.fanap.ach.classes.OrderPack>
                    </list>";
        }

        internal List<ResultData> BuildSuccessExpectedEsbResponse()
        {
            return new List<ResultData>
            {
                new ResultData
                {
                     TransactionNumber = endNew,
                     TransactionDate = datetime.ExtractDatePartOfShamsiDate(),
                     TransactionTime = datetime.ExtractTimePartOfShamsiDate(),
                     Amount =  amount,
                     BankName = bank,
                     State = state,
                     BranchId = branchId,
                     SrcIban = srcIban,
                     SrcDepositNumber = srcDepositNumber,
                     Sheb = sheb
                },
                new ResultData
                {
                   TransactionNumber = endNew2,
                     TransactionDate = datetime2.ExtractDatePartOfShamsiDate(),
                     TransactionTime = datetime2.ExtractTimePartOfShamsiDate(),
                     Amount =  amount2,
                     BankName = bank,
                     State = state,
                     BranchId = branchId2,
                     SrcIban = srcIban2,
                     SrcDepositNumber = srcDepositNumber2,
                     Sheb = sheb2
                }
            };


        }

    }

    internal class ResultData
    {
        public string TransactionNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public string Amount { get; set; }
        public string BankName { get; set; }
        public string State { get; set; }
        public string BranchId { get; set; }
        public string SrcIban { get; set; }
        public string SrcDepositNumber { get; set; }
        public string Sheb { get; set; }
                     
    }
}
