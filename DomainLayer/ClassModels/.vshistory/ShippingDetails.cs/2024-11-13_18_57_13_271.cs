using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DomainLayer.ClassModels
{
    public class ShippingDetails
    {
        public int shippingID {  get; set; }
        [Required]
        [MinLength(6, ErrorMessage = "Address must be at least 6 characters long.")]
        public string address { get; set; }
        [Required]
        [MinLength(4, ErrorMessage = "City must be at least 4 characters long.")]
        public string city { get; set; }
        [Required]
        public string zipcode { get; set; }
        [Required]
        public CountryList country {  get; set; }
        [Required]
        public int phoneNumber { get; set; }
    }
}
