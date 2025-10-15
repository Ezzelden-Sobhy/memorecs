using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Warehouse
{
    public class WareHouseFilter
    {
        [Display(Name = "Cities")]
        public List<int>? Cities { get; set; }
        [Display(Name = "Countries")]
        public List<int>? Countries { get; set; }
    }
}
