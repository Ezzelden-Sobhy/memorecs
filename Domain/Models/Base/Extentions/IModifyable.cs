
namespace Domain.Models.Base.Extentions
{
    public interface IModifyable
    {
        public int? DisplayOrder { get; set; }
        public bool Hidden { get; set; }
        public bool Deleted { get; set; }

    }
}
