using Domain.Models.Base;

namespace Domain.Models.Logins;

public class LoginTrack : EntityBase<int>
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string SessionId { get; set; }
    public bool IsLogged { get; set; }

    public ApplicationUser? User { get; set; }

}
