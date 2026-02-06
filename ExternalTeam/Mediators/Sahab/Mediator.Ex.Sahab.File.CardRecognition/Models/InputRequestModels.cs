using Mediator.Ex.Sahab.File.CardRecognition.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Sahab.File.CardRecognition.Models
{
    public class InputRequest
    {
        public byte[] Card { get; set; }

        public string FileName { get; set; }

        public bool CardNumber { get; set; }

        public bool CardCVV2 { get; set; }

        public bool Base64 { get; set; }

        public bool CardID { get; set; }

        public bool CardOwner { get; set; }

        public bool Checksum { get; set; }

        public bool ExpirationDate { get; set; }

        public bool ImagePath { get; set; }

        public bool Location { get; set; }

        public static InputRequest Set(Dictionary<string, MultipartContent> MultipartContents)
        {
            var inputRequest = new InputRequest();

            if (MultipartContents.TryGetValue("card", out var card))
            {
                inputRequest.Card = card.Content;
                inputRequest.FileName = card.FileName;
            }
            else
                throw new MediatorException("CardIsNull", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.RequiredParameterIsNotEntered, ParamName = nameof(Card), ParamPath = nameof(Card) } });

            if (MultipartContents.TryGetValue("cardnumber", out var cardNumber))
            inputRequest.CardNumber = cardNumber.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("cardcvv2", out var cardCVV2))
            inputRequest.CardCVV2 = cardCVV2.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("base64", out var base64))
            inputRequest.Base64 = base64.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("cardid", out var cardID))
            inputRequest.CardID = cardID.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("cardowner", out var cardOwner))
            inputRequest.CardOwner = cardOwner.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("checksum", out var checksum))
            inputRequest.Checksum = checksum.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("expirationdate", out var expirationDate))
            inputRequest.ExpirationDate = expirationDate.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("imagepath", out var imagePath))
            inputRequest.ImagePath = imagePath.ContentString.ToSafeBool();

            if(MultipartContents.TryGetValue("location", out var location))
            inputRequest.Location = location.ContentString.ToSafeBool();

            return inputRequest;
        }
    }
}
