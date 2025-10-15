
using System.ComponentModel.DataAnnotations;


namespace Application.ViewModels
{
    public  class RoleViewModel
    {
        public string Id { get; set; }

        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; }
    }
}
