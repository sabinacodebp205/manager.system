namespace ConsoleApp39
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager<Product> manager = new Manager<Product>();

          
            manager.Add(new Product { Id = 1, Name = "Telefon", Price = 3000 });
            manager.Add(new Product { Id = 1, Name = "Telefon", Price = 3000 }); 
            manager.Add(new Product { Id = 2, Name = "Laptop", Price = 5000 });

            manager.GetAll();
           
            Console.WriteLine("Update");
            manager.Update(new Product { Id = 1, Name = "Telefon PRO", Price = 4000 });


            manager.GetAll();
          
            Console.WriteLine(" Remove");
            manager.Remove(2);

           
            manager.GetAll();

           
         
          

         
          

           

        }
    }
}
