using WebGoatCore.Models;

namespace WebGoatCore.Data
{
    // Reåpsotpry er det sidste inden vi går i databasen og den stoler blindt på alt vi sender afsted.
    public class BlogResponseRepository
    {
        private readonly NorthwindContext _context;

        public BlogResponseRepository(NorthwindContext context)
        {
            _context = context;
        }

        // Den har TODO. Så programmren har selv fundet fejlen, men ikke gjort noget ved det.
        // Alle fejl uventet fejl vil ramme den aktive fejl page og leake stacktrace og der er ingen 404 page. Og det helle er ubeskyytet
        public void CreateBlogResponse(BlogResponse response)
        {
            //TODO: should put this in a try/catch
            _context.BlogResponses.Add(response);
            _context.SaveChanges();
        }
    }
}
