using System;

namespace PixelApp.Models
{
    public class ProductFilter
    {
        public string SearchText { get; set; }
        public string DiscountRange { get; set; }
        public string SortMode { get; set; }

        public ProductFilter()
        {
            SearchText = string.Empty;
            DiscountRange = "Все диапазоны";
            SortMode = "Без сортировки";
        }
    }
}
