using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBanThuoc.Data;
using QuanLyBanThuoc.Models;

namespace QuanLyBanThuoc.Controllers
{

    public class ProductController : Controller
    {
        private QuanLyBanThuocContext db;
        private int pageSize = 4;
        public ProductController(QuanLyBanThuocContext context)
        {
            db = context;
        }
        public ActionResult Index(int? categoryId)
        {
            var productsQuery = db.Products.Include(p => p.Category).Include(c => c.Supplier).AsQueryable();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = productsQuery.ToList(); 
            ViewBag.Categories = db.Categories.ToList(); 
            ViewBag.Suppliers = db.Suppliers.ToList();

            return View(products); 
        }

        public IActionResult ProductByCategoryId(int categoryId)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CategoryId == categoryId)
                .ToList();

            return PartialView("ProducTable", products); 
        }
        public IActionResult ProductByCategoryIdEmployee(int categoryId)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CategoryId == categoryId)
                .ToList();

            return PartialView("ProducTableEmployee", products);
        }
        /*public IActionResult ProductByCategoryIdCustomer(int? categoryId)
        {
            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.CategoryId == categoryId)
                .ToList();

            return PartialView("ProducTableCustomer", products);
        }*/


        public ActionResult IndexEmployee(int? categoryId)
        {
            var productsQuery = db.Products.Include(p => p.Category).Include(c => c.Supplier).AsQueryable();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = productsQuery.ToList();
            ViewBag.Categories = db.Categories.ToList();
            ViewBag.Suppliers = db.Suppliers.ToList();

            return View(products);
        }

        public ActionResult IndexCustomer(int? categoryId)
        {
            /*var productsQuery = db.Products.Include(p => p.Category).Include(c => c.Supplier).AsQueryable();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = productsQuery.ToList();
            ViewBag.Categories = db.Categories.ToList();
            ViewBag.Suppliers = db.Suppliers.ToList();*/
            var products = (IQueryable<Product>)db.Products.Include(p => p.Category).Include(c => c.Supplier);
            if(categoryId != null)
            {
                products = products.Where(p => p.CategoryId == categoryId);
            }
            int pageNum = (int)Math.Ceiling(products.Count() / (float)pageSize);
            ViewBag.pageNum = pageNum;
            var result = products.Take(pageSize).ToList();
            return View(result);
        }
        public IActionResult ProductFilter(int? categoryId, string? keyword, int? pageIndex)
        {
            // Lấy toàn bộ learners trong dbset chuyển về IQueryable< Product > để query
            var products = (IQueryable<Product>)db.Products;

            // Lấy chỉ số trang, nếu chỉ số trang null thì gán ngầm định bằng 1
            int page = (int)(pageIndex == null || pageIndex <= 0 ? 1 : pageIndex);

            if (categoryId != null)
            {
                // Lọc
                products = products.Include(p => p.Category).Include(p => p.Supplier).Where(p => p.CategoryId == categoryId);

                // Gửi mid về view để ghi lại trên nav-phân trang
                ViewBag.categoryId = categoryId;
            }

            // Nếu có keyword thì tìm kiếm theo tên
            if (keyword != null)
            {
                // Tìm kiếm
                products = products.Where( l => l.ProductName.ToLower().Contains(keyword.ToLower()) );

                // Gửi keyword về view để ghi lại trên nav-phân trang
                ViewBag.keyword = keyword;
            }

            // Tính số trang
            int pageNum = (int)Math.Ceiling(products.Count() / (float)pageSize);

            // Gửi số trang về view để hiển thị nav-trang
            ViewBag.pageNum = pageNum;

            // Chọn dữ liệu trong trang hiện tại
            var result = products.Skip(pageSize * (page - 1))
                                 .Take(pageSize)
                                 .Include(p => p.Category).Include(c => c.Supplier);

            return PartialView("ProductTableCustomer", result);
        }
        public IActionResult Create()
        {
            var categories = db.Categories.Select(c => new SelectListItem
            {
                Text = c.CategoryName,
                Value = c.CategoryId.ToString()
            }).ToList();


            var suppliers = db.Suppliers.Select(s => new SelectListItem
            {
                Text = s.SupplierName,
                Value = s.SupplierId.ToString()
            }).ToList();


            ViewBag.CategoryId = categories;
            ViewBag.SupplierId = suppliers;

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        // Validate file
                        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                        string fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                        
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("", "Chỉ cho phép tải ảnh (jpg, jpeg, png, gif, webp)");
                            ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                            {
                                Text = c.CategoryName,
                                Value = c.CategoryId.ToString()
                            }).ToList();
                            ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                            {
                                Text = s.SupplierName,
                                Value = s.SupplierId.ToString()
                            }).ToList();
                            return View(product);
                        }

                        if (imageFile.Length > 5242880) // 5MB
                        {
                            ModelState.AddModelError("", "Kích thước ảnh không được vượt quá 5MB");
                            ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                            {
                                Text = c.CategoryName,
                                Value = c.CategoryId.ToString()
                            }).ToList();
                            ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                            {
                                Text = s.SupplierName,
                                Value = s.SupplierId.ToString()
                            }).ToList();
                            return View(product);
                        }

                        // Create unique filename
                        string uniqueFileName = $"product_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString().Substring(0, 8)}{fileExtension}";
                        string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
                        
                        // Ensure directory exists
                        if (!Directory.Exists(imagesFolder))
                        {
                            Directory.CreateDirectory(imagesFolder);
                        }

                        string filePath = Path.Combine(imagesFolder, uniqueFileName);
                        using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            // Copy with 30 second timeout
                            using (var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(30)))
                            {
                                await imageFile.CopyToAsync(stream, cts.Token);
                            }
                        }
                        product.ImagePath = uniqueFileName; 
                    }
                    else
                    {
                        product.ImagePath = "default.png"; 
                    }

                    db.Products.Add(product);
                    db.Entry(product).Property(p => p.ProductId).IsModified = false;
                    await db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (System.OperationCanceledException)
                {
                    ModelState.AddModelError("", "Tải file mất quá lâu. Vui lòng chọn file nhỏ hơn.");
                    ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                    {
                        Text = c.CategoryName,
                        Value = c.CategoryId.ToString()
                    }).ToList();
                    ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                    {
                        Text = s.SupplierName,
                        Value = s.SupplierId.ToString()
                    }).ToList();
                    return View(product);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi tải file: {ex.Message}");
                    ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                    {
                        Text = c.CategoryName,
                        Value = c.CategoryId.ToString()
                    }).ToList();
                    ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                    {
                        Text = s.SupplierName,
                        Value = s.SupplierId.ToString()
                    }).ToList();
                    return View(product);
                }
            }

           
            ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
            {
                Text = c.CategoryName,
                Value = c.CategoryId.ToString()
            }).ToList();

            ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
            {
                Text = s.SupplierName,
                Value = s.SupplierId.ToString()
            }).ToList();

            return View(product);
        }

        public IActionResult CreateEmployee()
        {
            var categories = db.Categories.Select(c => new SelectListItem
            {
                Text = c.CategoryName,
                Value = c.CategoryId.ToString()
            }).ToList();


            var suppliers = db.Suppliers.Select(s => new SelectListItem
            {
                Text = s.SupplierName,
                Value = s.SupplierId.ToString()
            }).ToList();


            ViewBag.CategoryId = categories;
            ViewBag.SupplierId = suppliers;

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        // Validate file
                        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                        string fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                        
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("", "Chỉ cho phép tải ảnh (jpg, jpeg, png, gif, webp)");
                            ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                            {
                                Text = c.CategoryName,
                                Value = c.CategoryId.ToString()
                            }).ToList();
                            ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                            {
                                Text = s.SupplierName,
                                Value = s.SupplierId.ToString()
                            }).ToList();
                            return View(product);
                        }

                        if (imageFile.Length > 5242880) // 5MB
                        {
                            ModelState.AddModelError("", "Kích thước ảnh không được vượt quá 5MB");
                            ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                            {
                                Text = c.CategoryName,
                                Value = c.CategoryId.ToString()
                            }).ToList();
                            ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                            {
                                Text = s.SupplierName,
                                Value = s.SupplierId.ToString()
                            }).ToList();
                            return View(product);
                        }

                        // Create unique filename
                        string uniqueFileName = $"product_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString().Substring(0, 8)}{fileExtension}";
                        string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
                        
                        // Ensure directory exists
                        if (!Directory.Exists(imagesFolder))
                        {
                            Directory.CreateDirectory(imagesFolder);
                        }

                        string filePath = Path.Combine(imagesFolder, uniqueFileName);
                        using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            // Copy with 30 second timeout
                            using (var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(30)))
                            {
                                await imageFile.CopyToAsync(stream, cts.Token);
                            }
                        }
                        product.ImagePath = uniqueFileName; 
                    }
                    else
                    {
                        product.ImagePath = "default.png"; 
                    }

                    db.Products.Add(product);
                    db.Entry(product).Property(p => p.ProductId).IsModified = false;
                    await db.SaveChangesAsync();
                    return RedirectToAction(nameof(IndexEmployee));
                }
                catch (System.OperationCanceledException)
                {
                    ModelState.AddModelError("", "Tải file mất quá lâu. Vui lòng chọn file nhỏ hơn.");
                    ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                    {
                        Text = c.CategoryName,
                        Value = c.CategoryId.ToString()
                    }).ToList();
                    ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                    {
                        Text = s.SupplierName,
                        Value = s.SupplierId.ToString()
                    }).ToList();
                    return View(product);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi tải file: {ex.Message}");
                    ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
                    {
                        Text = c.CategoryName,
                        Value = c.CategoryId.ToString()
                    }).ToList();
                    ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
                    {
                        Text = s.SupplierName,
                        Value = s.SupplierId.ToString()
                    }).ToList();
                    return View(product);
                }
            }

            
            ViewBag.CategoryId = db.Categories.Select(c => new SelectListItem
            {
                Text = c.CategoryName,
                Value = c.CategoryId.ToString()
            }).ToList();

            ViewBag.SupplierId = db.Suppliers.Select(s => new SelectListItem
            {
                Text = s.SupplierName,
                Value = s.SupplierId.ToString()
            }).ToList();

            return View(product);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = db.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,ProductName,Price,Quantity,CategoryId,SupplierId,ImagePath")] Product product, IFormFile? imageFile)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        // Validate file
                        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                        string fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                        
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("", "Chỉ cho phép tải ảnh (jpg, jpeg, png, gif, webp)");
                            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
                            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);
                            return View(product);
                        }

                        if (imageFile.Length > 5242880) // 5MB
                        {
                            ModelState.AddModelError("", "Kích thước ảnh không được vượt quá 5MB");
                            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
                            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);
                            return View(product);
                        }

                        // Delete old image if exists and not default
                        var oldProduct = db.Products.AsNoTracking().FirstOrDefault(p => p.ProductId == id);
                        if (oldProduct?.ImagePath != null && oldProduct.ImagePath != "default.png")
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", oldProduct.ImagePath);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Create unique filename
                        string uniqueFileName = $"product_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString().Substring(0, 8)}{fileExtension}";
                        string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
                        
                        if (!Directory.Exists(imagesFolder))
                        {
                            Directory.CreateDirectory(imagesFolder);
                        }

                        string filePath = Path.Combine(imagesFolder, uniqueFileName);
                        using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            // Copy with 30 second timeout
                            using (var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(30)))
                            {
                                await imageFile.CopyToAsync(stream, cts.Token);
                            }
                        }
                        product.ImagePath = uniqueFileName;
                    }
                    else
                    {
                        product.ImagePath = db.Products.AsNoTracking().FirstOrDefault(p => p.ProductId == id)?.ImagePath;
                    }


                    db.Update(product);
                    await db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (System.OperationCanceledException)
                {
                    ModelState.AddModelError("", "Tải file mất quá lâu. Vui lòng chọn file nhỏ hơn.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    ModelState.AddModelError("", "Không thể lưu thay đổi. Vui lòng thử lại.");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi tải file: {ex.Message}");
                }
            }

            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);

            return View(product);
        }

        public IActionResult EditEmployee(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = db.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee(int id, [Bind("ProductId,ProductName,Price,Quantity,CategoryId,SupplierId,ImagePath")] Product product, IFormFile? imageFile)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        // Validate file
                        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                        string fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                        
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("", "Chỉ cho phép tải ảnh (jpg, jpeg, png, gif, webp)");
                            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
                            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);
                            return View(product);
                        }

                        if (imageFile.Length > 5242880) // 5MB
                        {
                            ModelState.AddModelError("", "Kích thước ảnh không được vượt quá 5MB");
                            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
                            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);
                            return View(product);
                        }

                        // Delete old image if exists and not default
                        var oldProduct = db.Products.AsNoTracking().FirstOrDefault(p => p.ProductId == id);
                        if (oldProduct?.ImagePath != null && oldProduct.ImagePath != "default.png")
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", oldProduct.ImagePath);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Create unique filename
                        string uniqueFileName = $"product_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString().Substring(0, 8)}{fileExtension}";
                        string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
                        
                        if (!Directory.Exists(imagesFolder))
                        {
                            Directory.CreateDirectory(imagesFolder);
                        }

                        string filePath = Path.Combine(imagesFolder, uniqueFileName);
                        using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            // Copy with 30 second timeout
                            using (var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(30)))
                            {
                                await imageFile.CopyToAsync(stream, cts.Token);
                            }
                        }
                        product.ImagePath = uniqueFileName;
                    }
                    else
                    {
                        product.ImagePath = db.Products.AsNoTracking().FirstOrDefault(p => p.ProductId == id)?.ImagePath;
                    }


                    db.Update(product);
                    await db.SaveChangesAsync();
                    return RedirectToAction(nameof(IndexEmployee));
                }
                catch (System.OperationCanceledException)
                {
                    ModelState.AddModelError("", "Tải file mất quá lâu. Vui lòng chọn file nhỏ hơn.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    ModelState.AddModelError("", "Không thể lưu thay đổi. Vui lòng thử lại.");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi tải file: {ex.Message}");
                }
            }

            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.SupplierId = new SelectList(db.Suppliers, "SupplierId", "SupplierName", product.SupplierId);

            return View(product);
        }

        public IActionResult Delete(int? id)
        {
          
            if (id == null)
            {
                return NotFound(); 
            }

          
            var product = db.Products
                .Include(p => p.Category) 
                .Include(p => p.Supplier) 
                .FirstOrDefault(p => p.ProductId == id); 

     
            if (product == null)
            {
                return NotFound(); 
            }

        
            return View(product);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                // Delete image file if exists and not default
                if (product.ImagePath != null && product.ImagePath != "default.png")
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", product.ImagePath);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                var orderDetails = db.OrderDetails.Where(od => od.ProductId == id).ToList();
                foreach (var orderDetail in orderDetails)
                {
                    orderDetail.ProductId = null; 
                    db.OrderDetails.Update(orderDetail);
                }

               
                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult DeleteEmployee(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("DeleteEmployee")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEmployeeConfirmed(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                // Delete image file if exists and not default
                if (product.ImagePath != null && product.ImagePath != "default.png")
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", product.ImagePath);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction(nameof(IndexEmployee));
        }
        [HttpPost]
        public IActionResult CreateOrder(int productId, int quantity)
        {
            Console.WriteLine($"ProductId: {productId}, Quantity: {quantity}");

            if (productId <= 0 || quantity <= 0)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
            }
            var currentUsername = HttpContext.Session.GetString("CurrentUsername");

            try
            {
                var user = db.Users.FirstOrDefault(u => u.Username == currentUsername);
          
                var order = new Order
                {
                    UserId = user.UserId,
                    OrderDate = DateOnly.FromDateTime(DateTime.Now),
                    Status = "Chờ xử lý",
                    TotalAmount = 0,
                    OrderDetails = new List<OrderDetail>() 
                };

                var product = db.Products.Find(productId);
                if (product == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại." });
                }

                var orderDetail = new OrderDetail
                {
                    ProductId = productId,
                    Quantity = quantity,
                    Price = product.Price
                };


         
                order.OrderDetails.Add(orderDetail); 

               
                db.Orders.Add(order);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Đặt hàng thành công!",
                    orderId = order.OrderId
                });
            }
            catch (Exception ex)
            {
                var innerExceptionMessage = ex.InnerException?.Message ?? ex.Message;
                return Json(new { success = false, message = "Có lỗi xảy ra: " + innerExceptionMessage });
            }


        }





    }
}
