using Mediator.Pol.CbiPacs002;
using MediatorTests.Shared;
using System;
using System.Collections;
using System.Collections.Generic;

namespace MediatorTests.Public.Pol.CBI.CbiPacs002.Helpers
{
    public class RequestModel_OptionalProperties_Extractor : IEnumerable<object[]>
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
                nameof(instance.OriginalInstructionIdentification),
                nameof(instance.StatusReasonCode),
                nameof(instance.StatusReasonProprietary),
                nameof(instance.AdditionalInformation),
                nameof(instance.RemittanceUnstructured),
                nameof(instance.DebtorAddressLine),
                nameof(instance.DebtorCountry),
                nameof(instance.DebtorId),
                nameof(instance.DebtorIdType),
                nameof(instance.CreditorAddressLine),
                nameof(instance.CreditorCountry),
                nameof(instance.CreditorId),
                nameof(instance.CreditorIdType),
            };
            dictionary.Add(typeof(RequestModel), list);
        }

        #endregion
    }

}
