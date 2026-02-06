using System;
using Mediator.Shaparak.PayaTransferRequest.Start.Shared;

namespace Mediator.Shaparak.PayaTransferRequest.Start.Models.SubModels
{
    public class SystemMetaData
    {
        public string Key { get; set; }
        public string Value { get; set; }

        public static List<SystemMetaData> Create(string referenceNumber, string trxTypeCode, string trxCauseTypeCode, string srcToolTypeCode, string srcToolId, string destToolTypeCode, string destToolId, string trxChannel)
        {
            return new List<SystemMetaData>()
            {
                    new SystemMetaData{ Key= MediatorConst.ReferenceNumberKey ,Value= referenceNumber},
                    new SystemMetaData{ Key= MediatorConst.TrxCauseTypeCodeKey ,Value= trxCauseTypeCode},
                    new SystemMetaData{ Key= MediatorConst.SrcToolTypeCodeKey ,Value= srcToolTypeCode},
                    new SystemMetaData{ Key= MediatorConst.DestToolTypeCodeKey ,Value= destToolTypeCode},
                    new SystemMetaData{ Key= MediatorConst.TrxTypeCodeKey ,Value= trxTypeCode},
                    new SystemMetaData{ Key= MediatorConst.DestToolIdKey ,Value= destToolId},
                    new SystemMetaData{ Key= MediatorConst.TrxChannelKey ,Value= trxChannel},
                    new SystemMetaData{ Key= MediatorConst.SrcToolIdKey ,Value= srcToolId},
            };
        }
    }
}
