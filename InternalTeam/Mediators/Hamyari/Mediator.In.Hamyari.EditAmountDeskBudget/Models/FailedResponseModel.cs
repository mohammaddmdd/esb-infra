using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Mediator.In.Hamyari.EditAmountDeskBudget.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("modelStateErrors")]
        public ModelStateErrors ModelStateErrors { get; set; }
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
    public class ModelStateErrors
    {
        public string[] ExpireDate { get; set; }
        public string[] ExpireTime { get; set; }
        public string[] Description { get; set; }
        public string[] DeskBudgetId { get; set; }
        public string[] Amount { get; set; }
        public string[] RowVersion { get; set; }
        public string[] BankerCode { get; set; }
    }
}

