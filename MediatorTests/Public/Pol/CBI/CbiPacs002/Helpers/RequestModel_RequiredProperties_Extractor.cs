using System;
using System.Collections;
using System.Collections.Generic;
using Mediator.Pol.CbiPacs002;
using MediatorTests.Shared;

namespace MediatorTests.Public.Pol.CBI.CbiPacs002.Helpers
{
    internal class RequestModel_RequiredProperties_Extractor : IEnumerable<object[]>
    {
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public IEnumerator<object[]> GetEnumerator()
        {
            var dictionary = new Dictionary<Type, List<string>>();
            AddRequestModelProperties(dictionary);          
            return dictionary.AsMemberData();
        }

        #region private methods

        private void AddRequestModelProperties(Dictionary<Type, List<string>> dictionary)
        {
            var instance = new RequestModel();
            var list = new List<string> {
                nameof(instance.MessageIdentification),
                nameof(instance.CreationDateTime),
                nameof(instance.OriginalMessageIdentification),
                nameof(instance.OriginalMessageNameIdentification),
                nameof(instance.StatusIdentification),
                nameof(instance.OriginalEndToEndIdentification),
                nameof(instance.OriginalTransactionIdentification),
                nameof(instance.TransactionStatus),
                nameof(instance.AcceptanceDateTime),
                nameof(instance.InterBankSettlementCcy),
                nameof(instance.InterBankSettlementAmount),
                nameof(instance.InterBankSettlementDate),
                nameof(instance.RequestedExecutionDate),
                nameof(instance.ServiceLevelCode),
                nameof(instance.PurposeCode),
                nameof(instance.DebtorName),
                nameof(instance.DebtorAccountIban),
                nameof(instance.DebtorAgentBic),
                nameof(instance.CreditorName),               
                nameof(instance.CreditorAgentBic),
                nameof(instance.CreditorAccountIban),
            };
            dictionary.Add(typeof(RequestModel), list);
        }
        #endregion
    }
}
