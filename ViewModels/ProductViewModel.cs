namespace CMS.Models.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string? SKU { get; set; } = string.Empty;
        public string? Name { get; set; } = string.Empty;

        public string? CategoryName { get; set; } = string.Empty;
        public string? UnitName { get; set; } = string.Empty;

        public decimal? UnitPrice { get; set; }

        public bool? HasBarcode { get; set; } = false;
        public bool? TrackStock { get; set; } = false;
        public bool? IsActive { get; set; } = false;
    }
}