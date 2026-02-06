using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultBpiProfile
    {
        public string Name { get; set; }

        public string BirthCertificationNumber { get; set; }

        public string FatherName { get; set; }

        public string NationalCode { get; set; }

        public string Gender { get; set; }

        public string BirthPlace { get; set; }

        public string BirthDate { get; set; }

        public string CustomerType { get; set; }

        public string CustomerNumber { get; set; }

        public string CustomerMobile { get; set; }

        public static ResultBpiProfile Set(ResponseBpiProfile response)
        {
            if (response == null)
                return null;

            return new ResultBpiProfile()
            {
                BirthCertificationNumber = response.BirthCertificationNumber,
                BirthDate = response.BirthDate,
                BirthPlace = response.BirthPlace,
                CustomerMobile = response.CustomerMobile,
                CustomerNumber = response.CustomerNumber,
                CustomerType = response.CustomerType,
                FatherName = response.FatherName,
                Gender = response.Gender,
                Name = response.Name,
                NationalCode = response.NationalCode
            };
        }
    }
}
