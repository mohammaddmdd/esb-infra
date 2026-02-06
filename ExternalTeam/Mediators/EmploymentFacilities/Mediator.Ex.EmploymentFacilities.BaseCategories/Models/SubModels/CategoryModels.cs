using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseCategories.Models.SubModels
{
    public class CategoryResponse
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("nameCategory")]
        public string NameCategory { get; set; }
    }

    public class CategoryResult
    {
        public long? Id { get; set; }

        public string CategoryName { get; set; }

        public static CategoryResult Set(CategoryResponse data)
        {
            if (data is null)
                return null;

            return new CategoryResult
            {
                Id = data.Id,
                CategoryName = data.NameCategory
            };
        }
    }
}
