using Simulator.Shared.Enums;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Simulator.Shared.Models.CacheModels
{
    public class CacheCondition
    {
        public string Description { get; set; }
        public Operator? Operator { get; set; }
        public KeyCell? KeyCell { get; set; }
        public string KeyValue { get; set; }
        public bool? IgnoreCase { get; set; }
        public long ScenarioId { get; set; }
        public long? ParentId { get; set; }
        public virtual List<Condition> Conditions { get; set; }
        public bool? IsInclusive { get; set; }

        #region ScenarionMetaData
        public string ScenarioName { get; set; }
        public string ScenarioDescription { get; set; }
        public HttpStatusCode ScenarioHttpStatusCode { get; set; }
        public string ScenarioResponseBody { get; set; }
        public string ScenarioContentType { get; set; }
        public State ScenarioState { get; set; }
        public string ScenarioResponseHeader { get; set; }
        #endregion

        public Condition ToEntity()
        {
            return new Condition()
            {
                Conditions = Conditions,
                Description = Description,
                IgnoreCase = IgnoreCase,
                IsInclusive = IsInclusive,
                KeyCell = KeyCell,
                KeyValue = KeyValue,
                Operator = Operator,
                ParentId = ParentId,
                ScenarioId = ScenarioId
            };
        }
    }
}
