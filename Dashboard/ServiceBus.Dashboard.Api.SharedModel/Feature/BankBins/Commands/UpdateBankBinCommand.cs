
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BankBins.Commands
{
    public class UpdateBankBinCommand : CreateBankBinCommand
    {
        public Guid Id { get; set; }
    }
}
