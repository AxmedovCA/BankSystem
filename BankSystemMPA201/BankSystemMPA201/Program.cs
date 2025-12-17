using System.Data.SqlTypes;
using BankSystemMPA201.Services;

namespace BankSystemMPA201
{
    internal class Program
    {
        static void Main(string[] args)
        {
        CardTypeService cardTypeService = new CardTypeService();
            
            //cardTypeService.Create("Visa");
            //cardTypeService.Create("Visa");
            //cardTypeService.Create("Visa");
            //cardTypeService.Create("Visa");
            //cardTypeService.Delete(1);
            cardTypeService.Update(2, "visa");
           var query =  cardTypeService.GetAll(2,2);
            foreach (var item in query) 
            {
            Console.WriteLine($"Id:{item.Id} Name:{item.Name}");    
            }
            var query_2 = cardTypeService.GetById(2);
            Console.WriteLine($"Id:{query_2.Id} Name:{query_2.Name}");
        }
    }
}
