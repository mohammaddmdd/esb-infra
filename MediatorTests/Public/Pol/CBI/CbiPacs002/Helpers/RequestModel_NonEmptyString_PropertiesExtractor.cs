using Mediator.Pol.CbiPacs002;
using MediatorTests.Shared;
using System;
using System.Collections;
using System.Collections.Generic;

namespace MediatorTests.Public.Pol.CBI.CbiPacs002.Helpers
{
    public class RequestModel_NonEmptyString_PropertiesExtractor : IEnumerable<object[]>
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
                nameof(instance.OriginalMessageIdentification),
                nameof(instance.OriginalMessageNameIdentification),
                nameof(instance.StatusIdentification),
                nameof(instance.OriginalEndToEndIdentification),
                nameof(instance.OriginalTransactionIdentification),
                nameof(instance.TransactionStatus),
                nameof(instance.InterBankSettlementCcy),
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
