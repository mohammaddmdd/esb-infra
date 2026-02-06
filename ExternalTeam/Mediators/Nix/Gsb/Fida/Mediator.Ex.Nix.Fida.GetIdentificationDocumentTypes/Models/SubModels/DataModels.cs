using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Models.SubModels
{
    public class DataResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }
    }

    public class DataResult
    {
        public string Title { get; set; }

        public long? Id { get; set; }

        public static DataResult Create(DataResponse data)
        {
            if (data is null)
                return null;
            return new DataResult
            {
                Title = data.Title,
                Id = data.Id,
            };
        }
    }
}
