namespace Application.ViewModels.Users;

public class UserDetailsVM
{
    public string Id { get; set; }
    public string? FullName { get; set; }
    public string? FirstName { get; set; }
    public string? SecondName { get; set; }
    public string? ThirdName { get; set; }

    public string? LastName { get; set; }
    public string? NationalID { get; set; }
    public string? Picture { get; set; }

    public string Email { get; set; }
    public string Mobile { get; set; }
    public string Roles { get; set; }
    public bool IsSales { get; set; }
}
