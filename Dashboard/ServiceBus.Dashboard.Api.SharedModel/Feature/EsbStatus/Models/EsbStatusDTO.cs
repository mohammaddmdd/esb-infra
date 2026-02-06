using Microsoft.Extensions.Diagnostics.HealthChecks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Feature.EsbStatus.Models
{
    public class EsbStatusDTO
    {
        public string Status { get; set; }
        public List<EsbStatusItem> EsbStatusItems { get; set; }

        public EsbStatusDTO(string json)
        {
            var healthReport = JsonConvert.DeserializeObject<HealthReport>(json);
            Status = healthReport.Status.ToString();
            List<EsbStatusItem> esbStatusItems = new List<EsbStatusItem>();
            foreach (var key in healthReport.Entries.Keys)
            {
                EsbStatusItem esbStatusItem = new EsbStatusItem()
                {
                    Name = key,
                    Description = healthReport.Entries[key].Description,
                    Status = healthReport.Entries[key].Status.ToString(),
                    Exception = healthReport.Entries[key].Exception?.Message,
                };

                if (healthReport.Entries[key].Data != null && healthReport.Entries[key].Data.Count > 0)
                {
                    esbStatusItem.Data = new Dictionary<string, object>();
                    foreach (var item in healthReport.Entries[key].Data)
                    {
                        esbStatusItem.Data.Add(item.Key, item.Value);
                    }
                }
                esbStatusItems.Add(esbStatusItem);
            }
            EsbStatusItems = esbStatusItems;
        }
    }

    public class EsbStatusItem
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public string Exception { get; set; }
        public Dictionary<string, object> Data { get; set; }
    }

}