using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record RequestEndPointModel
    {
        public string Url { get; set; }
        public string Address { get; set; }
        public Guid? Id { get; set; }
        public string ThumbPrint { get; set; }
        public bool IncludeCertificate { get; set; }
		public CommunicationType CommunicationType { get; set; }
        public string QueueUsername { get; set; }
        public string QueuePassword { get; set; }
        public DateTime? UpdateAt { get; set; }
        public static RequestEndPointModel Set(ModuleApiStep dbModel)
        {
            if (dbModel == null)
                return null;
            return new RequestEndPointModel
            {
                Url = dbModel.RequestEndPoint?.Address?.Trim('/') + "/" + dbModel.AttachPath?.Trim('/'),
				Address = dbModel.RequestEndPoint?.Address?.Trim('/'),
				Id = dbModel.RequestEndPoint?.Id,
                ThumbPrint = dbModel.RequestEndPoint?.ThumbPrint,
                IncludeCertificate=dbModel.RequestEndPoint?.IncludeCertificate??false,
				CommunicationType = dbModel.RequestEndPoint?.CommunicationType??CommunicationType.Http,
                QueueUsername = dbModel.RequestEndPoint?.QueueUsername,
                QueuePassword = dbModel.RequestEndPoint?.QueuePassword,
                UpdateAt = dbModel.RequestEndPoint?.UpdateAt,
			};
        }

        public static RequestEndPointModel Set(RequestEndPoint dbModel)
        {
            if (dbModel == null)
                return null;
            return new RequestEndPointModel
            {
                Url = dbModel.Address?.Trim('/') ,
				Address = dbModel?.Address?.Trim('/'),
				ThumbPrint = dbModel.ThumbPrint,
                IncludeCertificate = dbModel?.IncludeCertificate ?? false,
				CommunicationType = dbModel.CommunicationType,
                QueueUsername = dbModel.QueueUsername,
                QueuePassword = dbModel.QueuePassword,
                UpdateAt = dbModel.UpdateAt,
			};
        }
    }
}
