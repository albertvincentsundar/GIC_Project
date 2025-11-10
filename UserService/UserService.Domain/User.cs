using System.ComponentModel.DataAnnotations;

namespace UserService.Domain;

public class User
{
    public Guid Id { get; set; }
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    public string Email { get; set; } = string.Empty;

}


