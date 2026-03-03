using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.PersonalNotes.Application.Dtos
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
        public int UserId { get; set; }
    }

    public class UpdateCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
    }

}
