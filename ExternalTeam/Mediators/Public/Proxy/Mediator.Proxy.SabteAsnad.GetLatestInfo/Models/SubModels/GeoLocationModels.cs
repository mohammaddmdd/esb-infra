using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class GeoLocationResponse
    {
        public string LocationCode { get; set; }

        public string LocationName { get; set; }

        public int? LocationType { get; set; }

        public int? State { get; set; }
    }

    public class GeoLocationResult
    {
        public string State { get; set; }

        public string LocationCode { get; set; }

        public string LocationName { get; set; }

        public string LocationType { get; set; }

        public static GeoLocationResult Create(GeoLocationResponse geoLocation)
        {
            if (geoLocation is null)
                return null;
            return new GeoLocationResult
            {
                LocationCode = geoLocation.LocationCode,
                LocationName = geoLocation.LocationName,
                State = geoLocation.State != null ? geoLocation.State.ToString() : null,
                LocationType = geoLocation.LocationType != null ? geoLocation.LocationType.ToString() : null,
            };
        }
    }
}
