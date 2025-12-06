using OrderApplication.Models;

namespace OrderApplication.ViewModel
{
    public class CardViewModel
    {
        public List<SepetItem> SepetItems { get; set; }
        public decimal? TotalAmount { get; set; }

    }

}