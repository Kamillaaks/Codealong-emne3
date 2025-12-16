//int tall = 1;
using System.ComponentModel;
using Codealong_emne3;
var tall = new Class1();

Run();
void Run()
{
    Console.WriteLine("D. Doble tallet +. Øk med en r. reset til 1");
    Console.WriteLine($"{tall.Tall}");
    var input = Console.ReadLine();

    if (input == "d")
    {
        tall.Tall = tall.Tall * 2;
    }
    else if (input == "+")
    {
        tall.Tall = tall.Tall + 1;
    }
    else if (input == "r")
    {
        tall.Tall = 1;
    }
    else
    {
        Console.WriteLine("prøv igjen");
    }
    Run();
}
