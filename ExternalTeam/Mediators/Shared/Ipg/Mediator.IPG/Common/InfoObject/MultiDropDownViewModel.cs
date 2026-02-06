using System;

namespace Fanap.IPG.Common.InfoObject
{
    public class MultiDropDownViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }

    [Serializable]
    public class Shop
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

}
