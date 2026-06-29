using System;
using menu_restaurante.Services;
using Restaurant.Models;
using Restaurant.Services;

namespace Restaurant
{
    class Program
    {
        static List<Dish> dishList = new List<Dish>();
        static List<Order> orderList = new List<Order>();
    
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("## --- Menu Restaurante --- ###");
                Console.WriteLine("1. Cadastrar  um prato");
                Console.WriteLine("2. Listar os pratos");
                Console.WriteLine("3. Fazer pedido");
                Console.WriteLine("4. Listar pedidos");
                Console.WriteLine("5. Sair");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        DishService.RegisterDish(dishList);
                        break;
                    case "2":
                        DishService.ListDish(dishList);
                        break;
                    case "3":
                        OrderService.RegisterOrder(orderList, dishList);
                        break;
                    case "4":
                        OrderService.ListOrder(orderList);
                        break;
                    case "5":
                        Console.WriteLine("Saindo do sistema... Até logo!");
                        return;
                }
            }
            
        }
    }
}
