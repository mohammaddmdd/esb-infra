using System.Text;
using Newtonsoft.Json.Linq;
using Mediator.Ex.Sinap.InwayInsert.Models;
using System.Linq;

namespace Mediator.Ex.Sinap.InwayInsert.Helpers
{
    public static class Generator
    {
        public static string GenerateXml(JObject jsonObject, InputRequest inputRequest)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sin=""http://schemas.datacontract.org/2004/07/SinapProject.Model"">       
                            <soapenv:Header/>
                            <soapenv:Body>
                                <tem:InwayInsert>
                                <tem:inway>
                                    {(jsonObject.ContainsKey("banknotetahdast") ? $@"<sin:BankNoteTahdast>{inputRequest.BankNoteTahdast}</sin:BankNoteTahdast>" : string.Empty)}            
                                    {(jsonObject.ContainsKey("cointahdast") ? $@"<sin:CoinTahdast>{inputRequest.CoinTahdast}</sin:CoinTahdast>" : string.Empty)}       
                                    <sin:DestinationBranch>{inputRequest.DestinationBranch}</sin:DestinationBranch>
                                        {CreateInwayItemDetails(inputRequest)}
                                    <sin:SendingDate>{inputRequest.SendingDate}</sin:SendingDate>
                                    <sin:SourceBranch>{inputRequest.SourceBranch}</sin:SourceBranch>
                                    {(jsonObject.ContainsKey("transporterfname") ? $@"<sin:TransporterFName>{inputRequest.TransporterFName}</sin:TransporterFName>" : string.Empty)}
                                    {(jsonObject.ContainsKey("transporterlname") ? $@"<sin:TransporterLName>{inputRequest.TransporterLName}</sin:TransporterLName>" : string.Empty)}
                                    {(jsonObject.ContainsKey("transporternationalcode") ? $@"<sin:TransporterNationalCode>{inputRequest.TransporterNationalCode}</sin:TransporterNationalCode>" : string.Empty)}                                    
                                </tem:inway>
                            </tem:InwayInsert>
                            </soapenv:Body>
                         </soapenv:Envelope>";
        }

        private static string CreateInwayItemDetails(InputRequest inputRequest)
        {
            if (inputRequest?.InwayItemList is null || !inputRequest.InwayItemList.Any())
                return string.Empty;

            var inwayItemList = new StringBuilder();
            inputRequest.InwayItemList.ForEach(inwayItem => inwayItemList.Append(
                    $@"<sin:InwayItem>
                            {(inwayItem.Amount.HasValue ? $@"<sin:Amount>{inwayItem.Amount.Value}</sin:Amount>" : string.Empty)}
                            <sin:MoneyStatus>{inwayItem.MoneyStatus}</sin:MoneyStatus>
                            <sin:MoneyUnit>{inwayItem.MoneyUnit}</sin:MoneyUnit>
                            {(inwayItem.Packet.HasValue ? $@"<sin:Packet>{inwayItem.Packet.Value}</sin:Packet>" : string.Empty)}
                            {(inwayItem.Piece.HasValue ? $@"<sin:Piece>{inwayItem.Piece}</sin:Piece>" : string.Empty)}
                      </sin:InwayItem>"
                ));
            return $@"<sin:InwayItemList>{inwayItemList}</sin:InwayItemList>";
        }
    }
}
