using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public partial class SpecialtyModel
    {
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "The length must be between 2 and 100.", MinimumLength = 2)]

        public string? Title { get; set; }
    }
}
