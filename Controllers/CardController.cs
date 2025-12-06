using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderApplication.Models;
using OrderApplication.ViewModel;

namespace OrderApplication.Controllers
{
    public class CardController:Controller
    {
        private readonly IdentityContext _context;
        public CardController(IdentityContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var sepetItems = _context.SepetItems
                .Where(s => s.UserId == userId)
                .Include(s => s.Product)
                .ToList();
            var totalAmount = sepetItems.Sum(s => s.Product.Price * s.Adet);
            var model = new CardViewModel
            {
                SepetItems = sepetItems,
                TotalAmount = totalAmount
            };
            return View(model);
        }
      
        public IActionResult CompleteOrder()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var sepetItems = _context.SepetItems
                .Where(s => s.UserId == userId)
                .Include(s => s.Product)
                .ToList();
            if (sepetItems.Count == 0)
            {
                ModelState.AddModelError("", "Sepetinizde ürün bulunmamaktadır.");
                return RedirectToAction("Index");
            }
            var order = new Order
            {
                UserId = userId,
                OrderStatus = "Alındı",
                TotalAmount = sepetItems.Sum(s => s.Product.Price * s.Adet),
                OrderBooks = sepetItems.Select(s => new OrderBook
                {
                    ProductId = s.ProductId,
                    Adet = s.Adet,

                
                }).ToList()



            };
            _context.Orders.Add(order);
            _context.SepetItems.RemoveRange(sepetItems); // Sepet boşaltılır
            _context.SaveChanges();
            ViewBag.Message = "Siparişiniz başarıyla alınmıştır.";
            // Sipariş başarıyla alındıktan sonra kullanıcıya mesaj gösterilir
            // İsterseniz burada sipariş detaylarını da gösterebilirsiniz
            // Örneğin, sipariş numarası veya sipariş tarihini gösterebilirsiniz
            // Sipariş detaylarını göstermek için order nesnesini View'a gönderebilirsiniz
            //return View(order); // Sipariş detaylarını göstermek için bu satırı kullanabilirsiniz
            // Ancak şu anda sadece mesaj gösteriyoruz



            return RedirectToAction("Index", "Card");
        }


    }





}
