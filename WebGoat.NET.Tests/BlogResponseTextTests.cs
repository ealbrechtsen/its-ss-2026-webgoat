using WebGoatCore.Models;
using Xunit;

namespace WebGoat.NET.Tests
{
    // Tester at BlogResponseText håndhæver sine regler
    public class BlogResponseTextTests
    {
        // Tom tekst skal afvises
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("     ")]
        public void Rejects_empty(string? input)
        {
            Assert.False(BlogResponseText.TryCreate(input, out _));
            Assert.Throws<ArgumentException>(() => BlogResponseText.Create(input));
        }

        // Tekst over maksimal længde (1000 tegn) skal afvises
        // [Fact]
        // public void Rejects_text_longer_than_max_length()
        // {
        //     var tooLong = new string('a', BlogResponseText.MaxLength + 1);

        //     Assert.False(BlogResponseText.TryCreate(tooLong, out _));
        //     Assert.Throws<ArgumentException>(() => BlogResponseText.Create(tooLong));
        // }
        
        // Tekst på præcis maksimal længde skal accepteres (grænseværdi)
        // [Fact]
        // public void Accepts_text_of_exactly_max_length()
        // {
        //     var maxLength = new string('a', BlogResponseText.MaxLength);

        //     Assert.True(BlogResponseText.TryCreate(maxLength, out _));
        // }

        // Kontroltegn skal afvises
        [Theory]
        [InlineData("Hello\0World")]   // null-tegn
        [InlineData("Hello\u001BWorld")] // escape
        [InlineData("Hello\u0007World")] // bell
        public void Rejects_control_characters(string input)
        {
            Assert.False(BlogResponseText.TryCreate(input, out _));
            Assert.Throws<ArgumentException>(() => BlogResponseText.Create(input));
        }

        // Almindelig tekst, linjeskift og TAB skal accepteres
        [Theory]
        [InlineData("Godt indlæg, tak!")]
        [InlineData("Linje 1\r\nLinje 2")]
        [InlineData("Kolonne\tkolonne")]
        public void Accepts_valid_text(string input)
        {
            Assert.True(BlogResponseText.TryCreate(input, out var result));
            Assert.Equal(input, result!.Value);
            Assert.Equal(input, BlogResponseText.Create(input).Value);
        }

        // Tekst der ligner kode, fx HTML-tags, skal accepteres
        // [Fact]
        // public void Accepts_text_that_looks_like_code()
        // {
        //     // Gyldig tekst - beskyttelsen mod at den fortolkes som HTML ligger i output-encodingen, ikke her.
        //     const string input = "<b>fed</b>";

        //     Assert.True(BlogResponseText.TryCreate(input, out var result));
        //     Assert.Equal(input, result!.Value);
        // }
    }
}
