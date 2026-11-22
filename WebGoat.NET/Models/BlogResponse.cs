using System;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.Models
{
    public class BlogResponse
    {
        public int Id { get; set; }
        public int BlogEntryId { get; set; }
        public DateTime ResponseDate { get; set; }

        // Der findes inden type eller konstruktor regler at objektet skal være gyldigt
        // Det kan være tomt, langt eller falrigt. Du kan ligge lige hvad du vil ind i feltet. 
        public string Author { get; set; }
        public string Contents { get; set; }

        public virtual BlogEntry BlogEntry { get; set; }
    }
}
