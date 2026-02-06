using System.Collections.Generic;


namespace Mediator.Pol.PolDebtorTransactionReport.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(string serviceName, string userName, string password, InputRequest request)
        {
            if (request == null)
                return null;

            return new Dictionary<string, string>
            {
                {"serviceName", serviceName},
                {"userName", userName},
                {"password", password},
                { "referenceNumber", request.ReferenceNumber },
                { "transactionIdentification", request.TransactionIdentification },
                { "customerNumber", request.CustomerNumber },
                { "depositNumber", request.DepositNumber },
                { "iBAN", request.IBAN },
                { "destIBAN", request.DestIBAN },
                { "dateFrom", request.DateFrom },
                { "dateTo", request.DateTo },
                { "amountFrom", request.AmountFrom?.ToString() ?? string.Empty },
                { "amountTo", request.AmountTo?.ToString() ?? string.Empty },
                { "numberOfTransactions", request.NumberOfTransactions.ToString() ?? string.Empty },
                { "terminalType", request.TerminalType.ToString() ?? string.Empty },
                { "paymentOrderIdentity", request.PaymentOrderIdentity },
            };
        }
    }
}
