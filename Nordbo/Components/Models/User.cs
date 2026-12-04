using System.ComponentModel.DataAnnotations;

namespace Nordbo.Components.Models;

public class User
{
    
    [Required(ErrorMessage = "Indtast dit brugernavn")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Indtast dit password")]
    public string Password { get; set; } = "";
    
    
    List<Reservation> reservations { get; set; }
}