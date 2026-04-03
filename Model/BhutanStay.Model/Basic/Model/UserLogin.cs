using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace BhutanStay.Model.Basic.Model;

public class UserLogin
{
    [Required, FromForm]
    public string Username { get; set; }

    [FromForm, Required]
    public string Password { get; set; }
}