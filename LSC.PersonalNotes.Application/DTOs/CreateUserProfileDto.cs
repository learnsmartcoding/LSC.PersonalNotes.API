using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.DTOs
{
    public class CreateUserProfileDto
    {
        public string DisplayName { get; set; } = "Guest";
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string AdObjId { get; set; } = default!;
        public string? ProfileImageUrl { get; set; }
    }
}
