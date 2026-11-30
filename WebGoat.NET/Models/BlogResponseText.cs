using System;
using System.Diagnostics.CodeAnalysis;

namespace WebGoatCore.Models
{
    // Domæneprimitiv for teksten i et blogsvar. Et objekt af typen kan kun findes,
    // hvis teksten overholder invarianterne, fordi de håndhæves i konstruktøren.
    // Bruges som valideringsport i BlogController.Reply; BlogResponse.Contents
    // forbliver bevidst en string, så model og database er uændrede.
    public sealed class BlogResponseText
    {
        public const int MaxLength = 1000;

        // Den validerede tekst
        public string Value { get; }

        // Privat konstruktør: objektet kan kun laves via Create eller TryCreate.
        // Her håndhæves invarianterne. Brydes en regel, kastes en exception.
        private BlogResponseText(string? value)
        {
            // Regel 1: ikke tom
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Svaret må ikke være tomt.", nameof(value));

            // Regel 2: ikke for lang
            // Længden tjekkes før indholdet gennemgås, så meget store input afvises billigt.
            if (value.Length > MaxLength)
                throw new ArgumentException($"Svaret må højst være {MaxLength} tegn.", nameof(value));

            // Regel 3: ingen kontroltegn, undtagen linjeskift og tab
            foreach (var c in value)
            {
                if (char.IsControl(c) && c != '\n' && c != '\r' && c != '\t')
                    throw new ArgumentException("Svaret indeholder ugyldige kontroltegn.", nameof(value));
            }

            Value = value;
        }

        // Kaster en exception ved ugyldig tekst
        public static BlogResponseText Create(string? value) => new BlogResponseText(value);

        // Returnerer false ved ugyldig tekst i stedet for at kaste (bruges til brugerinput)
        public static bool TryCreate(string? value, [NotNullWhen(true)] out BlogResponseText? result)
        {
            try
            {
                result = new BlogResponseText(value);
                return true;
            }
            catch (ArgumentException)
            {
                result = null;
                return false;
            }
        }
    }
}
