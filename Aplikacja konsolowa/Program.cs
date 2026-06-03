using System;
using System.Text;

public class BusinessCard
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Position { get; set; }
    public string Company { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }

    public BusinessCard(string firstName, string lastName, string position = null, 
                        string company = null, string email = null, string phone = null)
    {
        FirstName = firstName;
        LastName = lastName;
        Position = position;
        Company = company;
        Email = email;
        Phone = phone;
    }

    public void ShortBusinessCard()
    {
        string info = (!string.IsNullOrEmpty(Position) && !string.IsNullOrEmpty(Company)) 
            ? $" ({Position} at {Company})" 
            : "";
        Console.WriteLine("[Wyświetlanie skróconej wersji wizytówki]");
        Console.WriteLine($"{FirstName} {LastName}{info}\n");
    }

    public void FullBusinessCard()
    {
        Console.WriteLine("[Wyświetlanie pełnej wersji wizytówki]");
        Console.WriteLine("==============================");
        Console.WriteLine($"{FirstName} {LastName}");
        
        if (!string.IsNullOrEmpty(Company) || !string.IsNullOrEmpty(Email) || !string.IsNullOrEmpty(Phone) || !string.IsNullOrEmpty(Position))
        {
            Console.WriteLine("------------------------------");
            if (!string.IsNullOrEmpty(Position)) Console.WriteLine($"Stanowisko: {Position}");
            if (!string.IsNullOrEmpty(Company)) Console.WriteLine($"Firma: {Company}");
            if (!string.IsNullOrEmpty(Email)) Console.WriteLine($"E-mail: {Email}");
            if (!string.IsNullOrEmpty(Phone)) Console.WriteLine($"Tel: {Phone}");
        }
        Console.WriteLine("==============================\n");
    }
}