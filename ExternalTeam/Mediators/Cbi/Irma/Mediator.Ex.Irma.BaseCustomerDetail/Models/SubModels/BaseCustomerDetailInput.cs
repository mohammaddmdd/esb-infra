using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.BaseCustomerDetail.Models.SubModels
{
    public class BaseCustomerDetailInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long CustomerId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:75)=>1114")]
        public string ManagerFirstName { get; set; } 
        
        [JsonConverter(typeof(ESBJsonConverter), "Length(:125)=>1114")]
        public string ManagerLastName { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1114")]
        public string PhoneNumber { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "Length(:11)=>1114")]
        public string MobileNumber { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1114")]
        public string FaxNumber { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "Length(:256)=>1114")]
        public string Address { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int LocationId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:75)=>1114")]
        public string Email { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:75)=>1114")]
        public string WebSite { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:10)=>1114")]
        public string InternalCode { get; set; }

        public int? SendSMS { get; set; }

        public int? SendEmail { get; set; }

        public int? CustomerRole { get; set; }

        public int? EventProfile { get; set; }

        public int? SMSInterval { get; set; }
    }

    public class BaseCustomerDetailOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public long CustomerId { get; set; }

        public string ManagerFirstName { get; set; }

        public string ManagerLastName { get; set; }

        public string PhoneNumber { get; set; }

        public string MobileNumber { get; set; }

        public string FaxNumber { get; set; }

        public string Address { get; set; }

        public int LocationId { get; set; }

        public string Email { get; set; }

        public string WebSite { get; set; }

        public bool IsDeleted { get; set; }

        public string InternalCode { get; set; }

        public int? SendSMS { get; set; }

        public int? SendEmail { get; set; }

        public int? CustomerRole { get; set; }

        public int? EventProfile { get; set; }

        public int? SMSInterval { get; set; }


        public static BaseCustomerDetailOutput Set(BaseCustomerDetailInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseCustomerDetailOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                CustomerId=inputRequest.CustomerId,
                ManagerFirstName=inputRequest.ManagerFirstName,
                ManagerLastName=inputRequest.ManagerLastName,   
                PhoneNumber=inputRequest.PhoneNumber,
                MobileNumber=inputRequest.MobileNumber,
                FaxNumber=inputRequest.FaxNumber,   
                Address=inputRequest.Address,
                LocationId=inputRequest.LocationId,
                Email=inputRequest.Email,
                WebSite=inputRequest.WebSite,   
                IsDeleted=inputRequest.IsDeleted,
                InternalCode=inputRequest.InternalCode, 
                SendSMS=inputRequest.SendSMS,   
                SendEmail=inputRequest.SendEmail,
                CustomerRole=inputRequest.CustomerRole, 
                EventProfile=inputRequest.EventProfile, 
                SMSInterval=inputRequest.SMSInterval
            };
        }
    }
}
