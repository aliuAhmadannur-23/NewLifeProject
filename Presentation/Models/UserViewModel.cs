using System;
using Data.Enums;

namespace Presentation.Models;

public class UserViewModel
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Role { get; set; } = default!;
}
