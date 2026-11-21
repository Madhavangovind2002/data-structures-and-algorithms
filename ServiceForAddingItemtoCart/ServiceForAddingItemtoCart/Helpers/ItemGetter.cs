using ServiceForAddingItemtoCart.Message_Producer;
using ServiceForAddingItemtoCart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceForAddingItemtoCart.Helpers
{
    public class ItemGetter
    {
        ItemToAddInCart itemToAddInCart;
        private readonly ItemMessageProducer _itemMessageProducer;

        public ItemGetter(ItemMessageProducer itemMessageProducer)
        {
            _itemMessageProducer = itemMessageProducer;
        }

        public async Task  CallItemProducerToAddToCart()
        {
            Console.WriteLine("Enter the product details to add them to the Cart");
            Console.WriteLine("Enter the name of the product to add in the databas");
            string name = Console.ReadLine();
            Console.WriteLine("Enter the price of the product");
            int price = int.Parse(Console.ReadLine());
            Console.WriteLine("Any any Additional details related to the product");
            string description = Console.ReadLine();
            itemToAddInCart = new ItemToAddInCart
            {
                Id= Guid.NewGuid().ToString(),
                Price = price,
                Name = name,
                Description = description
            };
            await _itemMessageProducer.SendItemAsEventToAddInCart(itemToAddInCart);
        }
    }
}
