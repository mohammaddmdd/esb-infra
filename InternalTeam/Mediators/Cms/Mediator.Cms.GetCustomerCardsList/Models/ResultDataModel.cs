using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCustomerCardsList.Models
{
    internal class ResultDataModel
    {
        public string CardNumber { get; set; }
        public string MainDepositNumber { get; set; }
        public List<string> SubAccountNumbers { get; set; }
        public bool ReadyToDeliver { get; set; }
        public string HasPhysicalCard { get; set; }
        public string CardType { get; set; }
        public int State { get; set; }
        public string ChangeStateCause { get; set; }
        public string CardHolderFullName { get; set; }
        public string CardOwnerFullName { get; set; }
        public string CardHolderNameOnCard { get; set; }
        public string PhysicalCardState { get; set; }
        public string HotCardRequestSrc { get; set; }
        public string CardState { get; set; }
        public string ProviderType { get; set; }

        internal static List<ResultDataModel> Create(CardsOfCustomerListVO responseModel)
        {
            if (responseModel?.CardsOfCustomerVOs?.CardsOfCustomerVO?.CardVOs?.CardVO is null)
            {
                return new List<ResultDataModel>();
            }

            return responseModel.CardsOfCustomerVOs.CardsOfCustomerVO.CardVOs.CardVO.Select(card => new ResultDataModel
            {
                CardNumber = card.CardPAN,
                MainDepositNumber = card.MainDepositNumber,
                SubAccountNumbers = card.SubsidiaryAccountNumbers?.String,
                ReadyToDeliver = card.ReadyToDeliver,
                HasPhysicalCard = card.HasPhysicalCard,
                CardType = card.CardType,
                State = card.State,
                ChangeStateCause = card.ChangeStateCause,
                CardHolderFullName = card.CardHolderFullName,
                CardOwnerFullName = card.CardOwnerFullName,
                CardHolderNameOnCard = card.CardHolderNameOnCard,
                PhysicalCardState = card.PhysicalCardState,
                HotCardRequestSrc = card.HotCardRequestSrc,
                CardState = card.CardState,
                ProviderType = card.ProviderType,
            }).ToList();
        }
    }
}