using WebGoatCore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WebGoatCore.Data
{
    public class BlogEntryRepository
    {
        private readonly NorthwindContext _context;

        public BlogEntryRepository(NorthwindContext context)
        {
            _context = context;
        }

        // Begræmnset til adgang for alle, men kun en bruger med rollen "Admin" kan oprette et nyt blogindlæg.
        // Hvis en admin konto bliver kompromitteret, kan en angriber oprette et blogindlæg med XSS indhold.
        // Det kan du i forvejen, men hvis du lukker det for annonyme og alm brugere skal du også lukke det her.
        public BlogEntry CreateBlogEntry(string title, string contents, string username)
        {
            var entry = new BlogEntry
            {
                Title = title,
                Contents = contents,
                Author = username,
                PostedDate = DateTime.Now,
            };

            entry = _context.BlogEntries.Add(entry).Entity;
            _context.SaveChanges();
            return entry;
        }

        // .Single() kaster en exception hvis null eller flere end et match.
        // Exception rammer den altid aktive fejl page og leaker stacktrace og der er ingen 404 page.
        public BlogEntry GetBlogEntry(int blogEntryId)
        {
            return _context.BlogEntries.Single(b => b.Id == blogEntryId);
        }

        // Ikke en fejl i sig selv, men hvis de top 4 indholder XSS indhold, så vil det blive vist på forsiden.
        public List<BlogEntry> GetTopBlogEntries()
        {
            return GetTopBlogEntries(4, 0);
        }

        public List<BlogEntry> GetTopBlogEntries(int numberOfEntries, int startPosition)
        {
            var blogEntries = _context.BlogEntries
                .OrderByDescending(b => b.PostedDate)
                .Skip(startPosition)
                .Take(numberOfEntries);
            return blogEntries.ToList();
        }
    }
}
