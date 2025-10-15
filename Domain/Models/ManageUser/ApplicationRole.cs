using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class ApplicationRole : IdentityRole<string>
{
    public ApplicationRole() { }

    public ApplicationRole(string roleName)
        : base(roleName)
    {
    }

    public virtual ICollection<ApplicationUserRole> UserRoles { get; } = new List<ApplicationUserRole>();
}

public class RoleVM
{
    public string? Id { get; set; }

    [Required]
    [Display(Name = "Name")]
    public string Name { get; set; }
}


public class IdentityRoleVM
{
    public bool Succeeded { get; set; }

    [Required]
    [Display(Name = "Name")]
    public string Name { get; set; }
}
