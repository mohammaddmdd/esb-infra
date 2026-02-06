using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Sinap.InwayInfo.Models.SubModels
{
    public class ResultData
    {
		public string DestinationBranch { get; set; }		
        public List<InwayItemResult> InwayItemList { get; set; }
        public string ReceivingDate { get; set; }
		public string SendingDate { get; set; }
		public string SourceBranch { get; set; }
		public string TrackingCode { get; set; }
		public string TransporterFName { get; set; }
		public string TransporterLName { get; set; }
		public string TransporterNationalCode { get; set; }
		public long? BankNoteTahdast { get; set; }
		public long? CoinTahdast { get; set; }

        public static ResultData Set(InwayGetResult response)
        {
            if (response is null) return null;

            return new ResultData
            {
                DestinationBranch = response.DestinationBranch,
                InwayItemList = response.InwayItemList?.InwayItem != null && response.InwayItemList.InwayItem.Any() ? response.InwayItemList.InwayItem.Select(InwayItemResult.Set).ToList() : null,
                ReceivingDate = response.ReceivingDate ,
                SendingDate = response.SendingDate,
                SourceBranch = response.SourceBranch,
                TrackingCode = response.TrackingCode,
                TransporterFName = response.TransporterFName,
                TransporterLName = response.TransporterLName,
                TransporterNationalCode = response.TransporterNationalCode,        
                BankNoteTahdast=response.BankNoteTahdast,
                CoinTahdast=response.CoinTahdast
            };
        }
    }
}
