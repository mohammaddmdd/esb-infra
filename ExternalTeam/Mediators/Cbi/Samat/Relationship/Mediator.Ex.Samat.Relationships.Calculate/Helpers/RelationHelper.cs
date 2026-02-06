using Mediator.Ex.Samat.Relationships.Calculate.Shared;

namespace Mediator.Ex.Samat.Relationships.Calculate.Helpers
{
    public static class RelationshipLookup
    {
        private static readonly Dictionary<string, RelationshipType> CodeMap = new()
    {
        { "FA", RelationshipType.Father },
        { "MO", RelationshipType.Mother },
        { "WI", RelationshipType.Wife },
        { "HU", RelationshipType.Husband },
        { "CH", RelationshipType.Child },
        { "OWI", RelationshipType.ExWife },
        { "OHU", RelationshipType.ExHusband },
        { "BS", RelationshipType.BoardChairman },
        { "CM", RelationshipType.CoManagerTwoThirds }
    };

        private static readonly Dictionary<string, RelationshipType> NameMap = new(StringComparer.OrdinalIgnoreCase)
    {
        { "پدر", RelationshipType.Father },
        { "مادر", RelationshipType.Mother },
        { "همسر", RelationshipType.Wife },
        { "شوهر", RelationshipType.Husband },
        { "فرزند", RelationshipType.Child },
        { "همسر سابق", RelationshipType.ExWife },
        { "شوهر سابق", RelationshipType.ExHusband },
        { "رئیس هیئت مدیره مشترک", RelationshipType.BoardChairman },
        { "دوسوم هیئت مدیره مشترک", RelationshipType.CoManagerTwoThirds }
    };

        public static bool TryGetRelationship(string input, out RelationshipType relationship)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                relationship = default;
                return false;
            }

            return CodeMap.TryGetValue(input.ToUpperInvariant(), out relationship)
                   || NameMap.TryGetValue(input.Trim(), out relationship);
        }

        public static string GetCode(RelationshipType relationship)
            => CodeMap.FirstOrDefault(kvp => kvp.Value == relationship).Key;

        public static string GetPersianName(RelationshipType relationship)
            => NameMap.FirstOrDefault(kvp => kvp.Value == relationship).Key;
    }
}
