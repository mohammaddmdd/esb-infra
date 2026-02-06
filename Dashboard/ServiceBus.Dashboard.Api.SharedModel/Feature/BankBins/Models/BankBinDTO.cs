using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BankBins.Models
{
    public class BankBinDTO
    {
        public Guid Id { get; set; }
        public int Bin { get; set; }
        public string EnName { get; set; }
        public string FaName { get; set; }
        public string BinText { get { return Bin.ToString(); } }
    }
}
