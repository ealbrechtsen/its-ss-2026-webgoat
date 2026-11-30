using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebGoatCore.Controllers
{
    [Route("[controller]/[action]")]
    public class BlogController : Controller
    {
        private readonly BlogEntryRepository _blogEntryRepository;
        private readonly BlogResponseRepository _blogResponseRepository;

        public BlogController(BlogEntryRepository blogEntryRepository, BlogResponseRepository blogResponseRepository, NorthwindContext context)
        {
            _blogEntryRepository = blogEntryRepository;
            _blogResponseRepository = blogResponseRepository;
        }

        public IActionResult Index()
        {
            return View(_blogEntryRepository.GetTopBlogEntries());
        }

        // Hvis entryId ikke findes, kaster repository en exception, som ikke håndteres. Det kan controlleren ikke håndtere
        // Ingen konsekvens men værd at holde øje med da det kunne skabe problemer senere.
        [HttpGet("{entryId}")]
        public IActionResult Reply(int entryId)
        {
            return View(_blogEntryRepository.GetBlogEntry(entryId));
        }

        // Alle der besøger hjemmesiden kan indsende et svar på et blogindlæg, men kun en bruger med rollen "Admin" kan oprette et nyt blogindlæg. 
        // I stedet for at afvise alle som ikke er en bruger så kan man spamme/oversvømme siden uden at vide hvem der er skyld i det
        [HttpPost("{entryId}")]
        // Valideringsport (stored XSS-fix): contents skal kunne blive til en BlogResponseText,
        // ellers afvises svaret, før det når domænet og databasen. Kun den validerede værdi gemmes.
        public IActionResult Reply(int entryId, string contents)
        {
            // Ugyldigt input: vis fejlen og gem intet
            if (!BlogResponseText.TryCreate(contents, out var text))
            {
                ModelState.AddModelError("contents",
                    $"Svaret skal være 1-{BlogResponseText.MaxLength} tegn og må ikke indeholde kontroltegn.");
                return View(_blogEntryRepository.GetBlogEntry(entryId));
            }

            var userName = User?.Identity?.Name ?? "Anonymous";
            var response = new BlogResponse()
            {
                Author = userName,
                Contents = text.Value, // gem kun den validerede tekst
                BlogEntryId = entryId,
                ResponseDate = DateTime.Now
            };
            _blogResponseRepository.CreateBlogResponse(response);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(string title, string contents)
        {
            var blogEntry = _blogEntryRepository.CreateBlogEntry(title, contents, User!.Identity!.Name!);
            return View(blogEntry);
        }

    }
}