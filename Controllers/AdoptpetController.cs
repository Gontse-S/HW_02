using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HW_02.Models;

namespace HW_02.Controllers
{
    public class AdoptpetController : Controller
    {
        private DefaultDataService dataService = new DefaultDataService();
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
            // If you want all breeds when type is empty, pass null/empty
            var breeds = dataService.GetBreeds(type);
            return Json(breeds, JsonRequestBehavior.AllowGet);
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
            return View();
        }

        public ActionResult Adoption()
        {
            return View();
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
    }
} 