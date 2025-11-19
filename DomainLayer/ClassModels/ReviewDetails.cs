using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ClassModels
{
    public class ReviewDetails
    {
        public int reviewID { get; set; } = default!;
        [Required]
        [MinLength(6, ErrorMessage = "Review must be at least 10 characters long.")]
        public string review { get; set; } = default;
        [Required]
        public int rating { get; set; } = default!;
        public int productID { get; set; } = default!;
        public int userID { get; set; } = default!;
        public string userName { get; set; } = default!;
        public DateTime reviewDate { get; set; } = default!;
    }
}
