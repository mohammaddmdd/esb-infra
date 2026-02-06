using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultBusinessInfo
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public List<ResultGuild> Guilds { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; }

        public string Postalcode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string UserId { get; set; }

        public long? SsoId { get; set; }

        public string FullAddress { get; set; }

        public bool? Active { get; set; }

        public ResultLegalInfo LegalInfo { get; set; }

        public string Username { get; set; }

        public ResultOwner Owner { get; set; }

        public bool? HasBranch { get; set; }

        public string BusinessType { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        public long? AddressId { get; set; }

        public string CreationDate { get; set; }

        public string ActivationDate { get; set; }

        public string Image { get; set; }

        public string CoverImage { get; set; }

        public string Phone { get; set; }

        public string Cellphone { get; set; }

        //public long? SubscriptionCount { get; set; }

        //public bool? Subscribed { get; set; }

        public long? NumberOfComments { get; set; }

        //public ResultRate Rate { get; set; }

        public long? NumberOfProducts { get; set; }

        public string Iban { get; set; }

        public string Email { get; set; }

        //public List<string> Tags { get; set; }

        //public List<string> TagTrees { get; set; }

        public string Link { get; set; }

        public long? NumberOfLike { get; set; }

        public long? NumberOfDislike { get; set; }

        public ResultBaseUser Creator { get; set; }

        public ResultAgent Agent { get; set; }

        public string FaxNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NationalCode { get; set; }

        public string EconomicCode { get; set; }

        public List<ResultRequestConfirmation> BusinessRequestConfirmations { get; set; }



        public static ResultBusinessInfo Create(ResponseBusinessInfo response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultBusinessInfo()
            {
                Id = response.Id,
                Name = response.Name,
                Guilds = response.Guilds?.Select(x => ResultGuild.Create(x)).ToList(),
                Username = response.Username,
                UserId = response.UserId,
                State = response.State,
                SsoId = response.SsoId,
                RegisteredInSayyah = response.RegisteredInSayyah,
                Postalcode = response.Postalcode,
                Owner = ResultOwner.Create(response.Owner),
                Longitude = response.Longitude,
                LegalInfo = ResultLegalInfo.Create(response.LegalInfo, logger),
                Latitude = response.Latitude,
                HasBranch = response.HasBranch,
                FullAddress = response.FullAddress,
                Description = response.Description,
                Country = response.Country,
                City = response.City,
                BusinessType = response.BusinessType,
                AddressId = response.AddressId,
                Address = response.Address,
                Active = response.Active,
                ActivationDate = response.ActivationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                CreationDate = response.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Cellphone = response.Cellphone,
                CoverImage = response.CoverImage,
                Email = response.Email,
                Image = response.Image,
                Link = response.Link,
                NumberOfComments = response.NumberOfComments,
                NumberOfDislike = response.NumberOfDislike,
                NumberOfLike = response.NumberOfLike,
                NumberOfProducts = response.NumberOfProducts,
                Phone = response.Phone,
                Iban = response.Sheba,
                //Subscribed = response.Subscribed,
                //SubscriptionCount = response.SubscriptionCount,
                //Tags = response.Tags,
                //TagTrees = response.TagTrees,
                Creator = ResultBaseUser.Create(response.Creator),
                //Rate = ResultRate.Create(response.Rate),
                Agent = ResultAgent.Create(response.Agent),
                FirstName = response.FirstName,
                EconomicCode = response.EconomicCode,
                FaxNumber = response.FaxNumber,
                LastName = response.LastName,
                NationalCode = response.NationalCode,
                BusinessRequestConfirmations = response.BusinessRequestConfirmationServer?.Select(x => ResultRequestConfirmation.Create(x, logger)).ToList(),


            };
        }

    }
}
