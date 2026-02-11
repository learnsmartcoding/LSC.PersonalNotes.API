using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.DTOs
{
    public class UserProfileDto
    {
        public int UserId { get; set; }
        public string DisplayName { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string AdObjId { get; set; } = default!;
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
