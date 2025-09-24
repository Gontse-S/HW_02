using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HW_02.Models
{
    public class PetPost
    {

        // User details
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        // Pet details
        public string PetName { get; set; }
        public string Type { get; set; }
        public string Breed { get; set; }
        public string Location { get; set; }
        public int Age { get; set; }
        public decimal Weight { get; set; }
        public string Gender { get; set; }
        public string PetStory { get; set; }

        public HttpPostedFileBase ImageFile { get; set; }

        // Dropdown collections
        public List<string> FullNames { get; set; }
        public List<string> PhoneNumbers { get; set; }
        public List<string> Types { get; set; }
        public List<string> Breeds { get; set; }
        public List<string> Locations { get; set; }
        public List<string> Genders { get; set; }
    }
}
