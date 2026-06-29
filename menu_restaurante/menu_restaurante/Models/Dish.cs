namespace Restaurant.Models
{
    public class Dish
    {   
        //Props
        public int Id { get; set; }
        public string Name { get; set; }
        public DishCategory Category { get; set; }
        public decimal Price { get; set; }
        
        //Constructor
        public Dish(int id, string name, DishCategory category, decimal price)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
        }
    }
}
