using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public abstract class ResultBaseVariable
    {
        public string DisplayName { get; set; }

        public long? EventId { get; set; }

        public string EventName { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public List<ResultOperator> Operators { get; set; }

        public string Regex { get; set; }

        public string Scope { get; set; }

        public bool? SystemDefined { get; set; }

        public long? TypeId { get; set; }

        public string TypeName { get; set; }

        public string TypePersianName { get; set; }

        public string UpdateTime { get; set; }
    }
}
