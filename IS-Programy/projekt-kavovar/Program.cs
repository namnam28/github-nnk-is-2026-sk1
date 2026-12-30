string again = "a";

// Řídící cyklus celého programu
while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.WriteLine("***********************************");
    Console.WriteLine("****Simulátor kávového automatu****");
    Console.WriteLine("***********************************");
    Console.WriteLine("***********Ngo Nam Khánh***********");
    Console.WriteLine("***********************************");
    Console.WriteLine();

    // Počáteční zásoby v automatu
    int waterMl = 1000;   // 1000 ml vody
    int coffeeGrams = 100; // 100 g kávy
    int milkMl = 500;     // 500 ml mléka
    int cups = 5;         // 5 kelímků

    // Statistiky tržeb
    int totalSold = 0;
    int totalRevenue = 0;

    Console.WriteLine("Automat je zapnutý a nahřátý. Pro vypnutí a zobrazení uzávěrky zadejte volbu 0.\n");

    // Hlavní smyčka obsluhy zákazníků
    while (true)
    {
        // Zobrazení aktuálního stavu surovin a nabídky
        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"Zásoby: Voda {waterMl} ml | Káva {coffeeGrams} g | Mléko {milkMl} ml | Kelímky: {cups} ks");
        Console.WriteLine("-----------------------------------");
        Console.WriteLine("NABÍDKA NÁPOJŮ:");
        Console.WriteLine("1 - Espresso    (35 Kč)  [50 ml vody, 10 g kávy]");
        Console.WriteLine("2 - Lungo       (40 Kč)  [150 ml vody, 10 g kávy]");
        Console.WriteLine("3 - Cappuccino  (50 Kč)  [50 ml vody, 10 g kávy, 100 ml mléka]");
        Console.WriteLine("0 - Vypnout automat a zobrazit uzávěrku");
        Console.WriteLine();

        // Výběr nápoje
        Console.Write("Vyberte číslo nápoje: ");
        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 3)
        {
            Console.Write("Neplatná volba. Zadejte číslo 0 až 3: ");
        }

        // Ukončení provozu automatu
        if (choice == 0)
        {
            Console.WriteLine("\nVypínám automat...");
            break;
        }

        // Kontrola kelímků
        if (cups <= 0)
        {
            Console.WriteLine("\nCHYBA: Došly kelímky! Nápoj nelze vydat.\n");
            continue;
        }

        // Nastavení receptury a ceny podle volby
        string drinkName = "";
        int price = 0;
        int reqWater = 0;
        int reqCoffee = 0;
        int reqMilk = 0;

        if (choice == 1)
        {
            drinkName = "Espresso";
            price = 35;
            reqWater = 50;
            reqCoffee = 10;
        }
        else if (choice == 2)
        {
            drinkName = "Lungo";
            price = 40;
            reqWater = 150;
            reqCoffee = 10;
        }
        else if (choice == 3)
        {
            drinkName = "Cappuccino";
            price = 50;
            reqWater = 50;
            reqCoffee = 10;
            reqMilk = 100;
        }

        // Kontrola dostatku surovin pro zvolený nápoj
        if (waterMl < reqWater || coffeeGrams < reqCoffee || milkMl < reqMilk)
        {
            Console.WriteLine($"\nCHYBA: Nedostatek surovin pro přípravu {drinkName}. Vyberte prosím jiný nápoj.\n");
            continue;
        }

        // Placení a vhození mincí
        int insertedMoney = 0;
        Console.WriteLine($"\nVybrali jste: {drinkName} (Cena: {price} Kč)");

        while (insertedMoney < price)
        {
            Console.Write($"Vhoďte mince (zbývá doplatit {price - insertedMoney} Kč): ");
            int coin;
            while (!int.TryParse(Console.ReadLine(), out coin) || coin <= 0)
            {
                Console.Write("Neplatná mince. Zadejte kladnou částku v Kč: ");
            }
            insertedMoney += coin;
        }

        // Výpočet vrácených peněz
        int change = insertedMoney - price;
        if (change > 0)
        {
            Console.WriteLine($"Vracím přeplatek: {change} Kč");
        }

        // Simulace samotné přípravy nápoje krok za krokem
        Console.WriteLine($"\nZahajuji přípravu nápoje {drinkName}...");
        
        Thread.Sleep(600);
        Console.WriteLine("  ... podávám kelímek");
        
        Thread.Sleep(700);
        Console.WriteLine("  ... melu čerstvou kávu");
        
        Thread.Sleep(800);
        Console.WriteLine("  ... extrahuji kávu horkou vodou");

        if (reqMilk > 0)
        {
            Thread.Sleep(800);
            Console.WriteLine("  ... pěním a dolévám mléko");
        }

        Thread.Sleep(500);
        Console.WriteLine($"HOTOVO! Odeberte si své {drinkName}. Dobrou chuť!\n");

        // Odečtení spotřebovaných surovin a přičtení tržby
        waterMl -= reqWater;
        coffeeGrams -= reqCoffee;
        milkMl -= reqMilk;
        cups--;

        totalSold++;
        totalRevenue += price;
    }

    // Výpis denní uzávěrky po ukončení
    Console.WriteLine("===========================");
    Console.WriteLine("DENNÍ UZÁVĚRKA AUTOMATU:");
    Console.WriteLine($"Počet prodaných nápojů: {totalSold} ks");
    Console.WriteLine($"Celková tržba: {totalRevenue} Kč");
    Console.WriteLine($"Zbývající voda: {waterMl} ml | Káva: {coffeeGrams} g | Mléko: {milkMl} ml");
    Console.WriteLine("===========================");
    Console.WriteLine();

    // Dotaz na opakování celé simulace
    Console.Write("Pro spuštění nového dne (doplnění surovin) stiskněte klávesu a a potvrďte Enter: ");
    again = Console.ReadLine() ?? "";
}