using LibPizza;
using System;
using static LibPizza.Pizza;

public class Program
{
    private static void Main(string[] args)
    {
        Client monClient = new Client("Rue Dupuis", 93600, "Fernando", "Torres", 060606060, "Paris");
        Client monClient2 = new Client("Rue des Lilas", 75000, "Zidane", "Zizou", 070707070, "Paris");

        Console.WriteLine(monClient2.ToString());

        Pizza pizza1 = new Pizza("Reine");
        Pizza pizza2 = new Pizza("Calzone");

        List<Pizza> mesPizzas = new List<Pizza>();
        mesPizzas.Add(pizza1);
        mesPizzas.Add(pizza2);

        foreach (Pizza pizza in mesPizzas) 
        {
            Console.WriteLine(mesPizzas);
        }

        Commande commande1 = new Commande(monClient, true, pizza1, 1);
        Commande commande2 = new Commande(monClient2, false, pizza2, 2);


        Console.ReadLine();

    }
}