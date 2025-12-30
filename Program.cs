//Programiere eine Bibliotheksverwaltungs-Software 
//Die Software hat ein Menü in dem wir Bücher hinzufügen, entfernen, als ausgeliehen makieren können
//sowie die möglichkeit alle Bücher anzuzeigen.
//Jedes Buch hat einen Titel, einen Autor, eine ISBN-Nummer und einen Status (verfügbar, ausgeliehen)
//Nutze für diese Aufgabe Klassen und Listen und vermeide die nutzung von ChatGPT.



//Klasse Buch mit den Eigenschaften Titel, Autor, ISBN-Nummer und Status (verfügbar als bool)
//Methode Menü mit den Optionen : Buch hinzufügen, Buch entfernen, Buch als ausgeliehen markieren, Alle Bücher anzeigen
//Liste Bücher um die Bücher zu speichern
//Methode um Bücher in die Liste hinzuzufügen
//Methode um Bücher aus der Liste zu entfernen
//Methode um den Status eines Buches zu ändern
//Methode um alle Bücher anzuzeigen


using Bücherrei;

List<Buch> buecher = new List<Buch>();

Menu();
void Menu()
{
    
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Willkommen in der Bücherrei!\n\n");
        Console.WriteLine("Bitte wählen Sie eine Option:\n");
        Console.WriteLine("1. Buch hinzufügen");
        Console.WriteLine("2. Buch entfernen");
        Console.WriteLine("3. Buch als ausgeliehen markieren");
        Console.WriteLine("4. Alle Bücher anzeigen");

        var input = Console.ReadKey();
        Console.Clear();

        switch (input.KeyChar)
        {
            case '1':
                AddBook();
                break;
            case '2':
                RemoveBook();
                break;
            case '3':
                MarkAsLent();
                break;
            case '4':
                ShowAllBooks();
                break;
            default:
                Console.WriteLine("\nUngültige Eingabe, bitte versuchen Sie es erneut.\n");
                break;
        }
        Console.ReadKey();
        
    }
    
}

void AddBook()
{
    Console.Clear();
    Console.WriteLine("Buch hinzufügen:\n\n");
    Console.Write("Titel: ");
    var titel = Console.ReadLine();
    Console.Write("Autor: ");
    var autor = Console.ReadLine();
    Console.Write("ISBN-Nummer: ");
    var isbn = Console.ReadLine();
    if (titel != null && titel != "" && autor != null && autor != "" && isbn != null && isbn != "" )
    {
        var buch = new Buch(titel ?? "", autor ?? "", isbn ?? "");
        buecher.Add(buch);
        Console.Clear();
        Console.WriteLine($"Das Buch {titel} wurde erfolgreich hinzugefügt.\n\n");
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Ungültige Eingabe, bitte versuchen Sie es erneut.\n\n");
    }
   
}

void RemoveBook()
{
    Console.Clear();
    Console.WriteLine("Buch entfernen:\n\n");
    
    for (int i = 0; i < buecher.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {buecher[i].Titel} von {buecher[i].Autor} (ISBN: {buecher[i].Isbn})");
    }
    Console.Write("\nBitte geben Sie die Nummer des Buches ein, das Sie entfernen möchten: ");

    int input;

    var a = int.TryParse(Console.ReadLine(), out input);

    if (a && input > 0 && input <= buecher.Count)
    {
        var buch = buecher[input - 1];
        buecher.Remove(buch);
        Console.Clear();
        Console.WriteLine($"Das Buch {buch.Titel} wurde erfolgreich entfernt.\n\n");
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Ungültige Eingabe.");
    }

}

void MarkAsLent()
{
    Console.Clear();
    Console.WriteLine("Buch ausleihen:\n\n");

    for (int i = 0; i < buecher.Count; i++)
    {
        var status = buecher[i].Status ? "Verfügbar" : "Ausgeliehen";
        Console.WriteLine($"{i + 1}. {buecher[i].Titel} von {buecher[i].Autor} (ISBN: {buecher[i].Isbn}) => {status}");
    }
    Console.Write("\nBitte geben Sie die Nummer des Buches ein, das Sie ausleihen möchten: ");

    int input;

    var a = int.TryParse(Console.ReadLine(), out input);

    if (a && input > 0 && input <= buecher.Count)
    {
        var buch = buecher[input - 1];
        if (!buch.Status)
        {
            Console.Clear();
            Console.WriteLine($"Das Buch {buch.Titel} ist bereits ausgeliehen.\n\n");
            return;
        }
        else         {
            buch.Status = false;
        }
        Console.Clear();
        Console.WriteLine($"Das Buch {buch.Titel} wurde ausgeliehen.\n\n");
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Ungültige Eingabe.");
    }

}


void ShowAllBooks(){
    Console.Clear();
    Console.WriteLine("Alle Bücher:\n\n");
    foreach (var buch in buecher)
    {
        var status = buch.Status ? "Verfügbar" : "Ausgeliehen";
        Console.WriteLine($"{buch.Titel} von {buch.Autor} (ISBN: {buch.Isbn}) => {status}");
    }
}