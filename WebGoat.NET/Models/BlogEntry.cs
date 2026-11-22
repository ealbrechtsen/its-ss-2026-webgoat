using System;
using System.Collections.Generic;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.Models
{
    public class BlogEntry
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime PostedDate { get; set; }
        public string Contents { get; set; }
        public string Author { get; set; }

        // Der findes inden type eller konstruktor regler at objektet skal være gyldigt
        // Det kan være tomt, langt eller falrigt. Du kan ligge lige hvad du vil ind i feltet.
        public virtual IList<BlogResponse> Responses { get; set; }
    }
}