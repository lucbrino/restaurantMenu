using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace menu_restaurante.Services
{
    public class OrderService
    {
        public static void RegisterOrder(List<Order> orderList, List<Dish> dishList)
        {
            if (dishList.Count == 0)
            {
                Console.WriteLine("Não é possível fazer pedidos, pois ainda não há pratos cadastrados!");
                return;
            }
            int id = orderList.Count + 1;

            string customerName = "";
            while (true)
            {
                Console.WriteLine("Nome do cliente:");
                customerName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(customerName))
                {
                    Console.WriteLine("Nome do cliente não pode ficar vazio");
                    continue;
                }
                break;
            }

            // Exibir pratos disponíveis
            Console.WriteLine("\n--- Pratos Disponíveis ---");
            foreach (var dish in dishList)
            {
                Console.WriteLine($"ID: {dish.Id} | Nome: {dish.Name} | Categoria: {dish.Category} | Preço: {dish.Price:C2}");
            }
            Console.WriteLine("--------------------------\n");

            List<Dish> orderedItems = new List<Dish>();

            while (true)
            {
                Console.WriteLine("Digite o ID do prato desejado (ou digite '0' para finalizar o pedido):");
                string input = Console.ReadLine();
                
                if (input == "0")
                {
                    break;
                }

                if (int.TryParse(input, out int dishId))
                {
                    var dish = dishList.FirstOrDefault(d => d.Id == dishId);
                    if (dish != null)
                    {
                        int quantity = 0;
                        while (true)
                        {
                            Console.WriteLine($"Digite a quantidade para o prato '{dish.Name}' (padrão é 1):");
                            string qtyInput = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(qtyInput))
                            {
                                quantity = 1;
                                break;
                            }
                            if (int.TryParse(qtyInput, out quantity) && quantity > 0)
                            {
                                break;
                            }
                            Console.WriteLine("Quantidade inválida! Digite um número inteiro maior que 0.");
                        }

                        for (int i = 0; i < quantity; i++)
                        {
                            orderedItems.Add(dish);
                        }

                        Console.WriteLine($"Adicionado: {quantity}x '{dish.Name}' ao pedido.\n");
                        continue;
                    }
                }
                Console.WriteLine("ID de prato inválido! Por favor, escolha um ID válido da lista.\n");
            }

            if (orderedItems.Count == 0)
            {
                Console.WriteLine("Nenhum prato foi adicionado. Pedido não realizado.\n");
                return;
            }

            Order newOrder = new Order(id, customerName, orderedItems);
            orderList.Add(newOrder);

            // Exibir resumo detalhado ao finalizar o pedido
            Console.WriteLine("\n### --- Resumo do Pedido Realizado --- ###");
            Console.WriteLine($"ID do Pedido: {newOrder.Id}");
            Console.WriteLine($"Cliente: {newOrder.CustomerName}");
            Console.WriteLine("Pratos Pedidos:");
            
            var grouped = newOrder.Items.GroupBy(d => d.Id);
            foreach (var group in grouped)
            {
                var dish = group.First();
                int qty = group.Count();
                Console.WriteLine($" - {dish.Name} (Qtd: {qty}) - Preço Unitário: {dish.Price:C2} | Subtotal: {qty * dish.Price:C2}");
            }
            Console.WriteLine($"Valor Total do Pedido: {newOrder.TotalPrice:C2}");
            Console.WriteLine("##########################################\n");
            Console.WriteLine("Pedido realizado com sucesso!\n");
        }

        public static void ListOrder(List<Order> orderList)
        {
            if (orderList.Count == 0)
            {
                Console.WriteLine("Nenhum pedido foi realizado ainda.\n");
                return;
            }

            Console.WriteLine("\n=== LISTA DE PEDIDOS ===");
            foreach (var order in orderList)
            {
                Console.WriteLine($"ID do Pedido: {order.Id}");
                Console.WriteLine($"Cliente: {order.CustomerName}");
                Console.WriteLine("Itens:");
                
                var grouped = order.Items.GroupBy(d => d.Id);
                foreach (var group in grouped)
                {
                    var dish = group.First();
                    int qty = group.Count();
                    Console.WriteLine($"  -> {dish.Name} - Qtd: {qty} x {dish.Price:C2} = {qty * dish.Price:C2}");
                }
                
                Console.WriteLine($"Valor Total: {order.TotalPrice:C2}");
                Console.WriteLine("---------------------------------------------");
            }
            Console.WriteLine("========================\n");
        }
    }
}
