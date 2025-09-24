using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HW_02.Models
{
    public class Pet
    {
        
            public int PetID { get; set; }
            public string PetName { get; set; }
            public string Type { get; set; }
            public string Breed { get; set; }
            public string Location { get; set; }
            public string Availability { get; set; }
            public int Age { get; set; }
            public decimal Weight { get; set; }
            public string Gender { get; set; }

        public string PetStory { get; set; }

        public string PostedBy { get; set; }

        public byte[] ImageData { get; set; }
        public string FileType { get; set; }


    }
}