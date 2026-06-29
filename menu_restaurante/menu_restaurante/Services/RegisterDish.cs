using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restaurant.Models;

namespace Restaurant.Services
{
    public class DishService
    {
        public static void RegisterDish(List<Dish> dishList)
        {
            Console.WriteLine("###--- Cadastro de Prato ---###");

            int id = dishList.Count + 1;

            string dishName = "";
            while (true)
            {
                Console.WriteLine("\nInsira o nome do prato a ser registrado:");
                dishName = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(dishName))
                {
                    Console.WriteLine("Erro: O nome do prato não pode ser vazio.");
                    continue;

                }
                break;
                
            }

            DishCategory category;
            while (true)
            {
                Console.WriteLine("\nEscolha a categoria pelo número:");
                Console.WriteLine("1 - Entrada | 2 - Prato Principal | 3 - Sobremesa | 4 - Bebidas");
                string input = Console.ReadLine();
                
                if(int.TryParse(input, out int categoryNumber) && categoryNumber >= 1 && categoryNumber <= 4) { 
                    category = (DishCategory)categoryNumber;
                    break;
                }
                Console.WriteLine("Opção inválida! Por favor digite um número de 1 a 4.");

            }

            decimal price = 0;
            while (true)
            {
                Console.WriteLine("\nInsira o valor do prato");
                string input = Console.ReadLine();
                input = input.Replace('.', ',');

                if (decimal.TryParse(input, out price) && price > 0) {
                   
                   break;
                }
                Console.WriteLine("Valor inválido, por favor digite um número maior que 0");
            
            }  

            Dish newDish = new Dish(id, dishName, category, price);

            dishList.Add(newDish);

            Console.WriteLine("Prato cadastrado com sucesso!\n");
        }

        public static void ListDish(List<Dish> dishList)
        {
            foreach (var dish in dishList)
            {
                Console.WriteLine($"\nId: {dish.Id}\nNome: {dish.Name}\nCategoria: {dish.Category}\nPreço: {dish.Price:C2}");
            }
        }


    }
}
