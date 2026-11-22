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

        // Hvis entryId ikke findes, kaster repositoryen en exception, som ikke håndteres. Det kan controlleren ikke håndtere
        // Ingen konsekvens men værd at holde øje med da det kunne skabe problemer senere.
        [HttpGet("{entryId}")]
        public IActionResult Reply(int entryId)
        {
            return View(_blogEntryRepository.GetBlogEntry(entryId));
        }

        // Alle der besøger hjemmesiden kan indsende et svar på et blogindlæg, men kun en bruger med rollen "Admin" kan oprette et nyt blogindlæg. 
        // I stedet for at afvise alle som ikke er en bruger så kan man spamme/oversvømme siden uden at vide hvem der er skyld i det
        [HttpPost("{entryId}")]
        // Contents parameteret valideres ikke. Controlleren burde stoppe indhold som er for langt, eller som indeholder skadelige scripts.
        // Men i stedet for at stoppe det, går det ind i både domænet og i databasen, hvilket er en kæmpe sikkerhedsrisiko.
        // Stored XSS
        public IActionResult Reply(int entryId, string contents)
        {
            var userName = User?.Identity?.Name ?? "Anonymous";
            var response = new BlogResponse()
            {
                Author = userName,
                Contents = contents,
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