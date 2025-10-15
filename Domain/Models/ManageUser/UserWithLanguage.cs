using Domain.Models.Base;

namespace Domain.Models;

public class UserWithLanguage : EntityBase<int> {

    public string UserId { get; set; }
    public int LanguageId { get; set; }
    public Language.Language? Language { get; set; }
    public ApplicationUser? User { get; set; }
}
