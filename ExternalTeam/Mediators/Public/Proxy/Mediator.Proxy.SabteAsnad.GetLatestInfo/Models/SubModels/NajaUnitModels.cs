using Microsoft.Identity.Client;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class NajaUnitResponse
    {
        public string Code { get; set; }

        public int? State { get; set; }

        public string UnitName { get; set; }
    }

    public class NajaUnitResult
    {
        public string Code { get; set; }

        public string State { get; set; }

        public string UnitName { get; set; }

        public static NajaUnitResult Create(NajaUnitResponse najaUnit)
        {
            if (najaUnit is null)
                return null;
            return new NajaUnitResult
            {
                Code = najaUnit.Code,
                State = najaUnit.State != null ? najaUnit.State.ToString() :null,
                UnitName = najaUnit.UnitName,
            };
        }

    }
}
