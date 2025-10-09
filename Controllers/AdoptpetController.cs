using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HW_02.Models;
using static HW_02.Models.Pet;

namespace HW_02.Controllers
{
    public class AdoptpetController : Controller
    {
        private DefaultDataService dataService = new DefaultDataService(); // calls on all lists in data service
        // GET: Adoptpet
        public ActionResult HomePage()
        {
            var adoptedPets = dataService.GetAdoptedPets();
            ViewBag.TotalPets = adoptedPets.Count;
            return View(adoptedPets);
        }

        public ActionResult Pets(string type, string breed, string location)
        {
            var pets = dataService.GetAllPets();

            if (!string.IsNullOrEmpty(type))
                pets = pets.Where(p => p.Type == type).ToList();

            if (!string.IsNullOrEmpty(breed))
                pets = pets.Where(p => p.Breed == breed).ToList();

            if (!string.IsNullOrEmpty(location))
                pets = pets.Where(p => p.Location == location).ToList();

            // Populate dropdowns from DB
            ViewBag.Types = dataService.GetAllPets().Select(p => p.Type).Distinct().ToList();
            ViewBag.Breeds = string.IsNullOrEmpty(type)
                ? dataService.GetAllPets().Select(p => p.Breed).Distinct().ToList()
                : dataService.GetAllPets().Where(p => p.Type == type).Select(p => p.Breed).Distinct().ToList();
            ViewBag.Locations = dataService.GetAllPets().Select(p => p.Location).Distinct().ToList();


            return View(pets);
        }

        [HttpGet]
        public JsonResult GetBreedsByType(string type)
        {
            var breeds = string.IsNullOrEmpty(type)
                ? dataService.GetAllPets().Select(p => p.Breed).Distinct().ToList()
                : dataService.GetAllPets().Where(p => p.Type == type).Select(p => p.Breed).Distinct().ToList();

            return Json(breeds, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetLocations(string type, string breed)
        {
            var pets = dataService.GetAllPets();

            List<string> locations;

            if (!string.IsNullOrEmpty(breed))
            {
                // Filter locations by Breed
                locations = pets
                    .Where(p => p.Breed == breed)
                    .Select(p => p.Location)
                    .Distinct()
                    .ToList();
            }
            else if (!string.IsNullOrEmpty(type))
            {
                // Filter locations by Type
                locations = pets
                    .Where(p => p.Type == type)
                    .Select(p => p.Location)
                    .Distinct()
                    .ToList();
            }
            else
            {
                // Default: all locations
                locations = pets
                    .Select(p => p.Location)
                    .Distinct()
                    .ToList();
            }

            return Json(locations, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult PostPet()
        {
            var model = new PetPost
            {
                FullNames = dataService.GetFullNames(),
                PhoneNumbers = new List<string>(),   // start empty
                Types = dataService.GetTypes(),
                Breeds = new List<string>(),
                Locations = dataService.GetLocations(),
                Genders = dataService.GetGenders()
                
            };
            return View(model);

        }

        [HttpPost]
       
        public ActionResult PostPet(PetPost model)
        {
            if (ModelState.IsValid)
            {
                // 1) Insert into Pet
                var pet = new Pet
                {
                    PetName = model.PetName,
                    Type = model.Type,
                    Breed = model.Breed,
                    Location = model.Location,
                    Age = model.Age,
                    Weight = model.Weight,
                    Gender = model.Gender,
                    PetStory = model.PetStory,
                    PostedBy = model.FullName
                };

                int petId = dataService.InsertPet(pet);

                // 2) Insert into Posts
                dataService.InsertPost(petId, model.FullName, model.PhoneNumber, model.Location, model.PetName);

                // 3) Handle Image Upload
                if (model.ImageFile != null && model.ImageFile.ContentLength > 0)
                {
                    using (var br = new BinaryReader(model.ImageFile.InputStream))
                    {
                        byte[] imageData = br.ReadBytes(model.ImageFile.ContentLength);
                        string fileName = Path.GetFileName(model.ImageFile.FileName);
                        string fileType = model.ImageFile.ContentType;

                        dataService.InsertPetImage(petId, imageData, fileName, fileType);
                    }
                }

                TempData["Success"] = "Pet posted successfully!";
                return RedirectToAction("Pets");
            }

            return View(model);
        }


        [HttpGet]
        public JsonResult GetPhoneNumbers(string fullName)
        {
            var phones = dataService.GetPhoneNumbers(fullName); // calls the service above
            return Json(phones, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Donations()
        {
            var users = dataService.GetUsers();
            ViewBag.Users = new SelectList(users, "FullName", "FullName");

            ViewBag.Goal = 10000; // Set your goal here

            // Calculate total donations
            var total = dataService.GetDonations().Sum(d => (decimal?)d.Amount) ?? 0;
            ViewBag.TotalRaised = total;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Donations(string FullName, string PhoneNumber, decimal Amount)
        {
            var donation = new Donation
            {
                FullName = FullName,
                PhoneNumber = PhoneNumber,
                Amount = Amount,
                DateDonated = DateTime.Now
            };

            dataService.SaveDonation(donation);

            // ✅ After saving, redirect to refresh total
            return RedirectToAction("Donations");
        }


        public ActionResult Adoption(int id)
        {
            var pet = dataService.GetAllPets().FirstOrDefault(p => p.PetID == id);
            if (pet == null) return HttpNotFound();

            // Load all users from Posts table
            var users = dataService.GetAllPosts();

            ViewBag.Users = users;

            return View(pet);
        }

        [HttpPost]
        public ActionResult Adopt(int PetID, string FullName, string PhoneNumber)
        {
            dataService.AddAdoption(PetID, FullName, PhoneNumber);
            TempData["Message"] = "Adoption successful!";
            return RedirectToAction("Pets");
        }
        public ActionResult ClearPets()
        {
            return RedirectToAction("Pets");
        }

        public ActionResult GetPetImage(int id)
        {
            var pet = dataService.GetAllPets().FirstOrDefault(p => p.PetID == id);
            if (pet != null && pet.ImageData != null)
            {
                return File(pet.ImageData, pet.FileType);
            }
            else
            {
                // return a placeholder if no image exists
                string placeholderPath = Server.MapPath("~/Content/placeholder.jpg");
                return File(System.IO.File.ReadAllBytes(placeholderPath), "image/jpeg");
            }
        }

        [HttpGet]
        public ActionResult NewUser()
        {
            return View();
        }

        // POST: Save new user
        [HttpPost]
        public ActionResult NewUser(string fullName, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                ViewBag.Message = "Please enter both Full Name and Phone Number.";
                return View();
            }

            dataService.InsertUser(fullName, phoneNumber);
            ViewBag.Message = "User successfully added!";
            return View();
        }
    }
} 