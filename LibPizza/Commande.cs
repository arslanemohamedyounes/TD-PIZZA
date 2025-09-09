using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibPizza
{
    public class Commande
    {
        private Client monClient;
        private Pizza mesPizzas;
        private static int numCommande;
        private bool aEmporter;
        private List<Pizza> listePizzas = new List<Pizza>();
        private DateTime dateCommande;


        public Commande(Client monClient, bool aEmporter, Pizza mesPizzas, int numCommande)
        {
            this.monClient = monClient;
            this.mesPizzas = mesPizzas;
            this.aEmporter = aEmporter;
        }

        public Client MonClient
        {
            get { return monClient; }
            set { monClient = value; }
        }
        public Pizza MesPizzas
        {
            get { return mesPizzas; }
            set { mesPizzas = value; }
        }
        public bool AEmporter
        {
            get { return aEmporter; }
            set { aEmporter = value; }

        }

        public int NumCommande
        {
            get { return numCommande; }
            set { numCommande = value; }
        }

        public string AjouterPizza(Pizza p)
        {
            return "Pizza " + p.GetNomPizza() + " ajoutée à la commande.";
        }

        public int GetNumCommande()
        {
            return numCommande;
        }


        public string GetQuantiteTotalePizzas()
        {
            return "Quantité totale de pizzas commandées :";
        }

        public override string ToString()
        {
            return "Commande n°" + numCommande + " pour le client " + monClient.ToString() + "le" + dateCommande.Date + ", pour : " + mesPizzas.GetNomPizza();
        }







    }
}
