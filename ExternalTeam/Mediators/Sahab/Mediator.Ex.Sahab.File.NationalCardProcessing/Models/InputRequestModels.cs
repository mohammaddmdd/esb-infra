using Mediator.Ex.Sahab.File.NationalCardProcessing.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models
{
    public class InputRequest
    {
        public byte[] File { get; set; }

        public string FileName { get; set; }

        public bool NationalCode { get; set; }

        public bool Name { get; set; }

        public bool FamilyName { get; set; }

        public bool FatherName { get; set; }

        public bool Birthday { get; set; }

        public bool ExpirationDate { get; set; }

        public bool ImagePath { get; set; }

        public bool Base64 { get; set; }

        public bool Checksum { get; set; }

        public bool Id { get; set; }

        public bool Location { get; set; }

        public bool Face { get; set; }

        public bool PostalCode { get; set; }

        public bool Serial { get; set; }

        public static InputRequest Set(Dictionary<string, MultipartContent> MultipartContents)
        {
            var inputRequest = new InputRequest();

            if (MultipartContents.TryGetValue("file", out var file))
            {
                inputRequest.File = file.Content;
                inputRequest.FileName = file.FileName;
            }
            else
                throw new MediatorException("FileIsNull", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.RequiredParameterIsNotEntered, ParamName = nameof(File), ParamPath = nameof(File) } });

            if (MultipartContents.TryGetValue("nationalcode", out var nationalCode))
                inputRequest.NationalCode = nationalCode.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("name", out var name))
                inputRequest.Name = name.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("familyname", out var familyName))
                inputRequest.FamilyName = familyName.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("fathername", out var fatherName))
                inputRequest.FatherName = fatherName.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("birthday", out var birthday))
                inputRequest.Birthday = birthday.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("expirationdate", out var expirationDate))
                inputRequest.ExpirationDate = expirationDate.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("imagepath", out var imagePath))
                inputRequest.ImagePath = imagePath.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("base64", out var base64))
                inputRequest.Base64 = base64.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("checksum", out var checksum))
                inputRequest.Checksum = checksum.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("id", out var id))
                inputRequest.Id = id.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("location", out var location))
                inputRequest.Location = location.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("face", out var face))
                inputRequest.Face = face.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("postalcode", out var postalCode))
                inputRequest.PostalCode = postalCode.ContentString.ToSafeBool();

            if (MultipartContents.TryGetValue("serial", out var serial))
                inputRequest.Serial = serial.ContentString.ToSafeBool();

            return inputRequest;
        }
    }
}
