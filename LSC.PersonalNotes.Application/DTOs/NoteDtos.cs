using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.DTOs
{
    public class NoteDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Content { get; set; }
        public int CategoryId { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    public class CreateNoteDto
    {
        public string Title { get; set; } = default!;
        public string? Content { get; set; }
        public int CategoryId { get; set; }
    }

    public class UpdateNoteDto
    {
        public string Title { get; set; } = default!;
        public string? Content { get; set; }
        public int CategoryId { get; set; }
    }
}
