using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderApplication.Models;

namespace OrderApplication.Controllers
{
    public class ProductController:Controller
    {
        private readonly IdentityContext _context;

        public ProductController(IdentityContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product model, IFormFile imageFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (imageFile != null && imageFile.Length > 0)
            {
                // Klasöre kaydetme! Sadece adını al
                var fileName = Path.GetFileName(imageFile.FileName);
                model.Image = fileName; // varsayalım img klasöründe zaten bu dosya var
            }

            if (ModelState.IsValid)
            {
                model.UserId = userId; // Kullanıcının ID'sini atıyoruz
                _context.Products.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product model, IFormFile? imageFile)
        {
            if (id != model.Id)
            {
                return NotFound();
            }



            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                product.Name = model.Name;
                product.Price = model.Price;

                // Yeni resim seçildiyse sadece adını veritabanına yaz
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Sadece dosya adını alıyoruz
                    product.Image = imageFile.FileName;
                }

                // Seçilmemişse eski resim yolu zaten korunmuş olur
                _context.Update(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }







        //[HttpPost]
        //public IActionResult Edit(Product model, IFormFile imageFile)
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (imageFile != null && imageFile.Length > 0)
        //    {
        //        // Klasöre kaydetme! Sadece adını al
        //        var fileName = Path.GetFileName(imageFile.FileName);
        //        model.Image = fileName; // varsayalım img klasöründe zaten bu dosya var
        //    }
        //    if (ModelState.IsValid)
        //    {
        //        model.UserId = userId; // Kullanıcının ID'sini atıyoruz
        //        _context.Products.Update(model);
        //        _context.SaveChanges();
        //        return RedirectToAction("Index");
        //    }
        //    return View(model);
        //}



        public IActionResult Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
  
      
        [Authorize]
        public IActionResult AddToCard(int? id)
        {
            if (id == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var sepetItem = _context.SepetItems
                .FirstOrDefault(x => x.ProductId == id && x.UserId == userId);

            if (sepetItem == null)
            {
                sepetItem = new SepetItem { ProductId = id, Adet = 1, UserId = userId };
                _context.SepetItems.Add(sepetItem);
            }
            else
            {
                sepetItem.Adet++;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }


}

