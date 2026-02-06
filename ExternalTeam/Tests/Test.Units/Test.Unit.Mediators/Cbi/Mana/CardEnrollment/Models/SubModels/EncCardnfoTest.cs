
namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels
{
    public class EncCardnfoTest
    {
        public string Pan { get; set; }

        public static EncCardnfoTest Set(string pan)
        {
            if (string.IsNullOrEmpty(pan)) return null;

            return new EncCardnfoTest
            {
                Pan = pan,
            };
        }
    }
}
