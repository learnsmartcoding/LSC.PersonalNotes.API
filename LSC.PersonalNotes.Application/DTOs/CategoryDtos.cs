using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public int UserId { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class CreateCategoryDto
    {
        public string Name { get; set; } = default!;
    }

    public class UpdateCategoryDto
    {
        public string Name { get; set; } = default!;
    }
}
