using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BankVersion.Commands
{
    public class UpdateBankVersionCommand : CreateBankVersionCommand
    {
        public Guid Id { get; set; }
    }
}
