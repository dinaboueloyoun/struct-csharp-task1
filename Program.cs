using System;

struct Book
{
    public string Title;
    public string Author;
    public int PublicationYear;
    public string Genre;

    public void Display()
    {
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("Author: " + Author);
        Console.WriteLine("Publication Year: " + PublicationYear);
        Console.WriteLine("Genre: " + Genre);
        Console.WriteLine("-----------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Book[] books = new Book[3];

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Enter details for Book {i + 1}:");
            Console.Write("Title: ");
            books[i].Title = Console.ReadLine();
            Console.Write("Author: ");
            books[i].Author = Console.ReadLine();
            Console.Write("Publication Year: ");
            books[i].PublicationYear = int.Parse(Console.ReadLine());
            Console.Write("Genre (Fiction, NonFiction, Mystery, ScienceFiction, Biography): ");
            books[i].Genre = Console.ReadLine();
            Console.WriteLine();
        }

        Console.WriteLine("You entered the following books:");
        Console.WriteLine("===============================");
        for (int i = 0; i < 3; i++)
        {
            books[i].Display();
        }
    }
}
