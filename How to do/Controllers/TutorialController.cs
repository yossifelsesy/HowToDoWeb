using Microsoft.AspNetCore.Mvc;
using HowToDoWeb.Data;
using HowToDoWeb.Models;
using HowToDoWeb.ViewModels;
using System.Linq;

namespace HowToDoWeb.Controllers
{
    public class TutorialController : Controller
    {
        private readonly AppDbContext _context;

        public TutorialController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LISTING DATA
        public IActionResult Index()
        {
            // Using ViewData to pass a simple page title
            ViewData["PageTitle"] = "All Tutorials";

            var tutorials = _context.Tutorials.ToList();
            return View(tutorials);
        }

        // 2. SHOW DETAILS
        public IActionResult Details(int id)
        {
            var tutorial = _context.Tutorials.FirstOrDefault(t => t.Id == id);
            if (tutorial == null) return NotFound();

            // Using ViewBag to pass dynamic data
            ViewBag.AuthorNote = $"Written by {tutorial.Author}";

            return View(tutorial);
        }

        // 3. ADD DATA (GET) WITH PREVENTION
        
        public IActionResult Create()
        {
            // 1. Check if user is logged in
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Find the user in the database
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == User.Identity.Name);

            // 3. Verify they have confirmed their email
            if (currentUser == null || currentUser.IsEmailConfirmed == false)
            {
                TempData["SuccessMessage"] = "You must confirm your email address before creating a guide!";
                return RedirectToAction("Index"); // Kick them back to the list
            }

            return View(new TutorialViewModel()); // Passing ViewModel to View if they pass the check
        }

        // 3. ADD DATA (POST)
        [HttpPost]
        public IActionResult Create(TutorialViewModel model)
        {
            
            if (ModelState.IsValid) // Checking Validations
            {
                var newTutorial = new Tutorial
                {
                    Title = model.Title,
                    Content = model.Content,
                    Author = model.Author,
                    CreatedDate = DateTime.Now
                };

                _context.Tutorials.Add(newTutorial);
                _context.SaveChanges();

                // Using TempData for a one-time success message after redirect
                TempData["SuccessMessage"] = "Tutorial created successfully!";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // 4. UPDATE DATA (GET)
        public IActionResult Edit(int id)
        {
            var tutorial = _context.Tutorials.Find(id);
            if (tutorial == null) return NotFound();

            var model = new TutorialViewModel
            {
                Id = tutorial.Id,
                Title = tutorial.Title,
                Content = tutorial.Content,
                Author = tutorial.Author
            };
            return View(model);
        }

        // 4. UPDATE DATA (POST)
        [HttpPost]
        public IActionResult Edit(TutorialViewModel model)
        {
            if (ModelState.IsValid)
            {
                var tutorial = _context.Tutorials.Find(model.Id);
                if (tutorial != null)
                {
                    tutorial.Title = model.Title;
                    tutorial.Content = model.Content;
                    tutorial.Author = model.Author;
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Tutorial updated!";
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }

        // 5. DELETE DATA
        public IActionResult Delete(int id)
        {
            var tutorial = _context.Tutorials.Find(id);
            if (tutorial != null)
            {
                _context.Tutorials.Remove(tutorial);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Tutorial deleted!";
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult MyGuides()
        {
            // 1. Kick them out if they aren't logged in
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Query the database for ONLY the tutorials written by this specific user
            var myTutorials = _context.Tutorials
                .Where(t => t.Author == User.Identity.Name)
                .ToList();

            // 3. Send that filtered list to the view
            return View(myTutorials);
        }
    }
}