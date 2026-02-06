using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models
{
    public class TestSuccessResponse
    {
        public string sayadId { get; set; }
        public string branchCode { get; set; }
        public string bankCode { get; set; }
        public long amount { get; set; }
        public string dueDate { get; set; }
        public string description { get; set; }
        public string serialNo { get; set; }
        public string seriesNo { get; set; }
        public string fromIban { get; set; }
        public string giveBack { get; set; }
        public string reason { get; set; }
        public int currency { get; set; }
        public int chequeStatus { get; set; }
        public int chequeType { get; set; }
        public int chequeMedia { get; set; }
        public int blockStatus { get; set; }
        public int guaranteeStatus { get; set; }
        public int locked { get; set; }
        public List<TestHolder> holders { get; set; }
        public List<TestReceiver> receivers { get; set; }
        public string curTransferDescription { get; set; }
        public string curTransferReason { get; set; }
    }

    public class TestHolder
    {
        public string name { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }
        public int acceptTransfer { get; set; }
        public string lastActionDate { get; set; }

        internal static TestHolder Create()
        {
            return new TestHolder
            {
                name = RandomGenerator.StringMaker.Get(),
                idCode = RandomGenerator.StringMaker.Get(),
                idType = RandomGenerator.IntegerMaker.Get(),
                acceptTransfer = RandomGenerator.IntegerMaker.Get(),
                lastActionDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
            };
        }
    }

    public class TestReceiver
    {
        public string name { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }
        public string shahabId { get; set; }

        internal static TestReceiver Create()
        {
            return new TestReceiver
            {
                name = RandomGenerator.StringMaker.Get(),
                shahabId = RandomGenerator.StringMaker.Get(16),
                idCode = RandomGenerator.StringMaker.Get(),
                idType = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }
}
