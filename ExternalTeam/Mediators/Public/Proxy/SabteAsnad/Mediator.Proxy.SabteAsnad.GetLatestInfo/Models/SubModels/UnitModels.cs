using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class UnitResponse
    {
        public string Code { get; set; }

        public int? State { get; set; }

        public string UnitName { get; set; }
    }

    public class UnitResult
    {
        public string Code { get; set; }

        public string State { get; set; }

        public string UnitName { get; set; }

        public static UnitResult Create(UnitResponse unit)
        {
            if (unit is null)
                return null;

            return new UnitResult
            {
                Code = unit.Code,
                State = unit.State != null ? unit.State.ToString() : null,
                UnitName = unit.UnitName,
            };
        }
    }
}
