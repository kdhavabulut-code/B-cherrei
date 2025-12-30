using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bücherrei
{
    internal class Buch
    {
        public string Titel { get; set; }
        public string Autor { get; set; }
        public string Isbn { get; set; }
        public bool Status { get; set; } = true;
        public Buch(string titel, string autor, string isbnNummer)
        {
            Titel = titel;
            Autor = autor;
            Isbn = isbnNummer;
        }

    }
}
