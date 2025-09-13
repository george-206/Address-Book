// See https://aka.ms/new-console-template for more information
using AddressBook;

Console.WriteLine("\t \t \t \t \t Welcome to Address Book");
Console.WriteLine("\t \t \t \t \t .......................");

var persons = new List<Person>();
while (true)
{
    Console.WriteLine("Choose:\n[1] to create new contact \n[2] to Read a contact" +
        "\n[3] to Edit a contact\n[4] to Delete a contact\n[5] to exit");
    string input = Console.ReadLine();


    if (input == "1") // CREATE
    {
        string name, email, number;
        name = ValidateName();
        email = ValidateEmail();
        number = ValidateNumber();

        CreateContact(persons, name, number, email);
    }
    else if (input == "2") // READ
    {
        Read(persons);
    }
    else if (input == "3") // EDIt
    {
        Edit(persons);
    }
    else if (input == "4") // DELETE
    {
        Delete(persons);
    }
    else if (input is "5")
    {
        Console.WriteLine("Enter the file path:");
        string path = Console.ReadLine();
        StreamWriter sw = new StreamWriter(path);
        foreach (Person p in persons)
        {
            sw.WriteLine($"Name: {p.Name} , Number: {p.Number} , Email: {p.Email} \n");
        }
        sw.Close();
        break;
    }
    else
    {
        Console.WriteLine("Invalid number! Try Again or Exit.");
    }
        
}
 static List<Person> Sort(List<Person> persons) 
{
    for (int i = 0; i < persons.Count; i++)
    {
        string firstName = persons[i].Name.ToLower(); 
        for (int j = i+1; j < persons.Count; j++)
        {   
            string secondName = persons[j].Name.ToLower();
            int min = (firstName.Length < secondName.Length) ? firstName.Length : secondName.Length;
            for (int k = 0; k < min; k++)
            {
                if (firstName[k] > secondName[k])
                {
                    Person tmp = persons[i];
                    persons[i] = persons[j];
                    persons[j] = tmp;
                    break;
                }
                else if (firstName[k] < secondName[k])
                    break;
            }
        }
    }
    return persons;
}
static string ValidateName()
{
    while (true)
    {
        Console.Write("Write the person's name: ");//Name
        string name = Console.ReadLine();
        bool invalid = false;
        foreach (char c in name)
        {
            if(!char.IsLetter(c))
            {
                Console.WriteLine("Invalid! Try Again");
                invalid = true;
                break;
            }
        }
        if (invalid) continue;
        else return name;
        
    }
}
static string ValidateNumber()
{
    while (true)
    {
        Console.Write("Write his or her number: "); // Number
        string number = Console.ReadLine();
        try
        {
            if (number.Length != 11)
                throw new FormatException("Invalid Number");
            foreach (char c in number)
            {
                if (char.IsLetter(c))
                    throw new FormatException("Invalid Number");
            }

        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            continue;
        }
        return number;
    }
}
static string ValidateEmail()
{
    while (true)
    {
        Console.Write("Write his or her email: ");//EMAIL
        string email = Console.ReadLine();
        try
        {
            if (email.Length < 5 || email.EndsWith('.') || email.IndexOf('.') == (email.IndexOf('@')+1))
                throw new FormatException("Invalid email!"); 
            bool hasLogo = false;
            bool hasAddress = false;
            foreach (char c in email)
            {
                if (c == '@' && !hasLogo && !hasAddress) 
                {
                    hasLogo = true;
                }
                else if (c == '.' && hasLogo)
                {
                    hasAddress = true;
                    break;
                }
            }
            if (!(hasLogo && hasAddress))
                throw new FormatException("Invalid email!");
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            continue;
        }
        return email;
    }
}
 static List<Person> CreateContact(List<Person> persons,string name, string number , string email)
{
    Person p = new Person(name, number, email);
    persons.Add(p);
    Console.WriteLine("Created new contact Successfully!");
    return persons;
}
static void Read(List<Person> persons)
{
    if (persons.Count == 0)
    {
        Console.WriteLine("There are no people to show!");
    }
    Sort(persons);
    foreach (Person p in persons)
    {
        Console.Write($"Name: {p.Name} , Number: {p.Number} , Email: {p.Email} \n");
    }
}
static void Edit(List<Person> persons)
{
    Console.Write("Write the pesron's name to edit his or her data: ");
    string name = Console.ReadLine();

    Console.Write("Choose:\n[1] to edit Number\n[2] to edit Email\n");
    int choice = int.Parse(Console.ReadLine());

    bool isFound = false;
    foreach (Person p in persons)
    {
        if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        {
            if (choice == 1)
            {
                string newNumber = "";
                newNumber = ValidateNumber();
                p.Number = newNumber;
                isFound = true;
                Console.WriteLine("Edited successfully");
                break;
            }
            else if (choice == 2)
            {
                string newEmail = "";
                newEmail = ValidateEmail();
                p.Email = newEmail;
                isFound = true;
                Console.WriteLine("Edited successfully");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice!");
                break;
            }
        }
    }
    if (!isFound) Console.WriteLine("Not found!");
}
 static List<Person> Delete(List<Person> persons)
{
    Console.Write("Write the person's name to delete his data: ");
    string name = Console.ReadLine();
    bool isFound = false;
    foreach (Person p in persons)
    {
        if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        {
            persons.Remove(p);
            Console.WriteLine("Deleted Successfully");
            isFound = true;
            break;
        }
    }
    if (!isFound) Console.WriteLine("Not found!");
    return persons;
}

   

