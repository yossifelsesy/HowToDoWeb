using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HowToDoWeb.Data;
using HowToDoWeb.Models;
using System.Linq;
using System;

namespace HowToDoWeb.Controllers
{
    public class TutorialController : Controller
    {
        private readonly AppDbContext _context;

        public TutorialController(AppDbContext context)
        {
            _context = context;
        }

        // --- 1. READ ALL ---
        [HttpGet]
        public IActionResult Index()
        {
            var tutorials = _context.Tutorials.ToList();
            return View(tutorials);
        }

        // --- 2. READ ONE ---
        [HttpGet]
        public IActionResult Details(int id)
        {
            var tutorial = _context.Tutorials.Find(id);
            if (tutorial == null) return NotFound();

            return View(tutorial);
        }

        // --- 3. CREATE ---
        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(Tutorial tutorial)
        {
            if (ModelState.IsValid)
            {
                tutorial.Author = User.Identity.Name;
                tutorial.CreatedDate = DateTime.Now;

                _context.Tutorials.Add(tutorial);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tutorial);
        }

        // --- 4. EDIT ---
        [Authorize]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var tutorial = _context.Tutorials.Find(id);
            if (tutorial == null) return NotFound();

            return View(tutorial);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Edit(Tutorial tutorial)
        {
            if (ModelState.IsValid)
            {
                var existingTutorial = _context.Tutorials.Find(tutorial.Id);
                if (existingTutorial != null)
                {
                    existingTutorial.Title = tutorial.Title;
                    existingTutorial.Content = tutorial.Content;

                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(tutorial);
        }

        // --- 5. DELETE (THE ONLY THING LOCKED TO ADMIN) ---
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            // 1. Find the tutorial in the database
            var tutorial = _context.Tutorials.Find(id);

            // 2. If it exists, permanently remove it
            if (tutorial != null)
            {
                _context.Tutorials.Remove(tutorial);
                _context.SaveChanges();

                // Let the Admin know it worked
                TempData["SuccessMessage"] = "Tutorial successfully deleted by Admin.";
            }

            // 3. Refresh the page
            return RedirectToAction("Index");
        }

        // --- 6. MY GUIDES DASHBOARD ---
        [Authorize]
        [HttpGet]
        public IActionResult MyGuides()
        {
            var myTutorials = _context.Tutorials
                .Where(t => t.Author == User.Identity.Name)
                .ToList();

            return View(myTutorials);
        }

        // --- 7. SEARCH ---
        [HttpGet]
        public IActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return RedirectToAction("Index");
            }

            var searchResults = _context.Tutorials
                .Where(t => t.Title.Contains(query) || t.Content.Contains(query))
                .ToList();

            ViewBag.SearchTerm = query;
            ViewBag.ResultCount = searchResults.Count;

            return View("SearchResults", searchResults);
        }
    }
}