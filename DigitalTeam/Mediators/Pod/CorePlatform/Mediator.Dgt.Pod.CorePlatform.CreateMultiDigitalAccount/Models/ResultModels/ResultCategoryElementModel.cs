using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResponseModels;
using System;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResultModels
{
    public class ResultCategoryElement
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public static ResultCategoryElement Create(ResponseCategoryElement data)
        {
            if (data == null)
                return null;

            return new ResultCategoryElement()
            {
                Id = data.Id,
                Name = data.Name,
                Code = data.Code
            };
        }
    }
}