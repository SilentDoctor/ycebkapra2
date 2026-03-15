namespace ArendaApp.Models
{
    public class Property
    {
        public int    Id           { get; set; }
        public string Address      { get; set; } = string.Empty;
        public string OwnerName    { get; set; } = string.Empty;
        public string OwnerPhone   { get; set; } = string.Empty;
        public int    CategoryId   { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int    StatusId     { get; set; }
        public string StatusName   { get; set; } = string.Empty;
    }
}
