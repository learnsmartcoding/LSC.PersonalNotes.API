using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.DTOs
{
    public class UpdateUserProfileDto
    {
        public string DisplayName { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string? ProfileImageUrl { get; set; }
    }
}
