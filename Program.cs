using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeLocation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // déclaration des variables
            string typeVelo, jour;
            int nbHeures, age, tarifHoraire = 0;
            double prixFinal = 0, remise = 0, reductionJeunes = 5, supplementWeekend = 3;

            // saisie de l'utilisateur
            Console.Write("Quel est le type de vélo que vous voulez choisir ? (classique, electrique, vtt) : ");
            typeVelo = Console.ReadLine();
            Console.Write("Pour combien d'heures louez-vous ce vélo ? : ");
            nbHeures = int.Parse(Console.ReadLine());
            Console.Write("Quel est votre âge ? : ");
            age = int.Parse(Console.ReadLine());
            Console.Write("Pour quel jour louez-vous ce vélo ? : ");
            jour = Console.ReadLine();

            // tarif horaire selon le type de vélo
            switch(typeVelo)
            {
                case "classique":
                    tarifHoraire = 4;
                    break;
                case "electrique":
                    tarifHoraire = 8;
                    break;
                case "vtt":
                    tarifHoraire = 6;
                    break;
                default:
                    Console.WriteLine("Vélo inconnu");
                    return;
            }

            // calcul du prix final
            prixFinal = tarifHoraire * nbHeures;

            // calcul de la remise
            if (nbHeures >= 3 && nbHeures <= 6)
            {
                remise = prixFinal * 0.10;
                prixFinal = prixFinal - remise;
            }
            else
            {
                if (nbHeures > 6)
                {
                    remise = prixFinal * 0.20;
                    prixFinal = prixFinal - remise;
                }
            }

            // calcul de la réduction jeunes
            if (age < 26 && nbHeures >= 2)
            {
                prixFinal = prixFinal - reductionJeunes;
            }

            // calcul du weekend
            if (jour == "samedi" || jour == "dimanche")
            {
                prixFinal = prixFinal + supplementWeekend;
            }

            // affichage
            Console.WriteLine($"Le prix de votre location s'élève à {prixFinal} euros.");
            Console.ReadLine();
        }
    }
}
