using System;

bool vazhdo = true;
int pike = 0;

Console.Clear();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("    GJEJ NUMRIN E FSHEHTË!  🎮      ");
Console.ResetColor();

Console.Write("\nSi të quajnë? ");
Console.ForegroundColor = ConsoleColor.Yellow;
string emri = Console.ReadLine();
Console.ResetColor();    

while (vazhdo == true)
{
    int numriFsheht = Random.Shared.Next(1, 101);
    int mundesi = 7;
    bool gjeti = false;

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("  Pikët tuaja: " + pike + " ⭐");
    Console.WriteLine("Kam menduar një numër nga 1 deri 100...\n");

    while (mundesi > 0 && gjeti == false)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("  [" + mundesi + " mundësi]  Numri yt: ");
        Console.ResetColor();

        string hyrja = Console.ReadLine();
        int hamendesia = int.Parse(hyrja);

        if (hamendesia == numriFsheht)
        {
            gjeti = true;
            pike = pike + mundesi * 10;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n  🎉 BRAVO, " + emri + "! E gjete!");
            Console.WriteLine("  +" + (mundesi * 10) + " pikë  |  Gjithsej: " + pike + " ⭐");
            Console.ResetColor();
        }
        else if (hamendesia < numriFsheht)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("   Shko MË LART!");
            Console.ResetColor();
            mundesi = mundesi - 1;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("   Shko MË POSHTË!");
            Console.ResetColor();
            mundesi = mundesi - 1;
        }

        Console.WriteLine();
    }
    
    if (gjeti == false)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  😔 Mbaruan mundësitë! Numri ishte: " + numriFsheht);
        Console.ResetColor();
    }


    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("\nDo të luash sërish? (po / jo): ");
    Console.ResetColor();

    string pergjigje = Console.ReadLine();

    if (pergjigje == "jo")
    {
        vazhdo = false;
    }
}

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("    LOJA MBAROI!  🏆  ");
Console.ResetColor();

Console.WriteLine("\nFaleminderit që luajte, " + emri + "!");

Console.ForegroundColor = ConsoleColor.Yellow;
if (pike >= 150)
    Console.WriteLine("Pikët: " + pike + " ⭐  —  LEGJENDË! 🥇");
else if (pike >= 80)
    Console.WriteLine("Pikët: " + pike + " ⭐  —  Shumë mirë! 😎");
else if (pike >= 30)
    Console.WriteLine("Pikët: " + pike + " ⭐  —  Mirë, vazhdo! ");
else
    Console.WriteLine("Pikët: " + pike + " ⭐  —  Ushtrohu pak! ");

Console.ResetColor();
Console.WriteLine("\nShtyp ENTER për të dalë...");
Console.ReadLine();