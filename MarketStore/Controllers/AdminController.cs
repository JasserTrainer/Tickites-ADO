using MarketStore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MarketStore.Controllers
{
    public class AdminController : Controller
    {
        private readonly StoresContext _context;
        private readonly IWebHostEnvironment _env;
        public AdminController(StoresContext contea, IWebHostEnvironment webHostEnvironment)
        {
            _context = contea;
            _env = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();
            var login = _context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();

            var profile = from u in user
                          join l in login
                        on u.UserId equals l.UserId
                          select new PersonProfile
                          {
                              User = u,
                              Login = l
                          };
            return View(profile.ElementAt(0));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string email, string name, string phone, string password, IFormFile image)
        {
            var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();
            var login = _context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();

            if (image != null)
            {
                String wRootPath = _env.WebRootPath;

                String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                var path1 = Path.Combine(wRootPath + "/Uploads", fileName);

                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await image.CopyToAsync(filestream);
                }
                user.Image = fileName;

            }
            //Market Store
            user.Name = name;
            user.Phone = phone;
            login.Email = email;
            login.Password = password;
            _context.Update(login);
            _context.Update(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public IActionResult MainData()
        {
            ViewBag.ProductTotal = _context.Products.Count();
            ViewBag.messageTotal = _context.Testimonials.Count();
            ViewBag.cutomerTotal = _context.User.Count();
            ViewBag.renvue = _context.Sailing.Sum(record => record.Revenue);
            return View();
        }

        public IActionResult UserMessages()
        {
            var usersFeed = _context.Testimonials.Where(x=>x.IsAccepted!=true).ToList();
            var usersInfo = _context.User.ToList();
            var innerJoin = from customer in usersInfo
                            join testimanal in usersFeed
                            on customer.UserId equals testimanal.UserId

                            select new UserTestimonials
                            {
                                customers = customer,
                                review = testimanal,

                            };
            return View(innerJoin);
        }
        public IActionResult RejectTesitominals(int id)
        {

                var test = _context.Testimonials.Where(x => x.TestimonialsId == id).SingleOrDefault();
                if (test == null)
                {
                    return NotFound();
                }
                //test.IsAccepted = false;
                _context.Remove(test);
                _context.SaveChanges();
                return RedirectToAction("UserMessages");

           
        }

        public IActionResult AcceptTesitominals(int id)
        {
           
                var test = _context.Testimonials.Where(x => x.TestimonialsId == id).SingleOrDefault();
                if (test == null)
                {
                    return NotFound();
                }
                test.IsAccepted = true;
                _context.Update(test);
                _context.SaveChanges();

                return RedirectToAction("UserMessages");
        
        }
        public IActionResult InsertCategory()
        {
            return View();
        }
        
            [HttpPost]
        public IActionResult InsertCategory(string name)
        {
            Category category = new Category();
            category.Name = name;

            _context.Add(category);
            _context.SaveChanges();

            return RedirectToAction("Depatments");

        }
        public IActionResult DeleteCategory(int id)
        {
           var category=_context.Category.Where(x=>x.CategoryId== id).SingleOrDefault();
            if(category != null)
            {
                _context.Remove(category);
            }

           
            _context.SaveChanges();

            return RedirectToAction("Depatments");

        }

        //public IActionResult InsertStore()
        //{
        //    var cate = _context.Category.ToList();


        //    ViewBag.List = cate;
        //    return View(cate);
        //}

        //[HttpPost]
        //public async Task<IActionResult> InsertStore(string name,IFormFile image,int categoryId)
        //{
        //    if (image != null)
        //    {
        //        String wRootPath = _env.WebRootPath;

        //        String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
        //        var path1 = Path.Combine(wRootPath + "/Uploads", fileName);

        //        using (var filestream = new FileStream(path1, FileMode.Create))
        //        {
        //            await image.CopyToAsync(filestream);
        //        }
        //        Store store = new Store();
        //        store.Image = fileName;
        //        store.Name = name;
        //        store.CategoryId = categoryId;

        //        _context.Add(store);
        //        _context.SaveChanges();

        //    }

        //    return RedirectToAction("Stores");

        //}

        //public IActionResult DeleteStore(int id)
        //{
        //    var store = _context.Store.Where(x => x.StoreId == id).SingleOrDefault();
        //    if (store != null)
        //    {
        //        _context.Remove(store);
        //    }
        //    _context.SaveChanges();



        //    return RedirectToAction("Stores");

        //}

        public IActionResult Depatments()
        {
            return View(_context.Category.ToList());
        }



        //public IActionResult StoreProducts(int id)
        //{
        //    return View(_context.Products.Where(x=>x.StoreId==id).ToList());
        //}


        //public IActionResult InsertStoreProduct(int storeId,int categoryId)
        //{
        //    ViewBag.sid = storeId;
        //    ViewBag.catid = categoryId;
        //    return View();
        //}


        //[HttpPost]
        //public async Task<IActionResult> InsertStoreProduct(string name, IFormFile image, int? categoryId,string desc
        //    ,double price , double cost,int quantity,int storeId)
        //{
        //    if (image != null)
        //    {
        //        String wRootPath = _env.WebRootPath;

        //        String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
        //        var path1 = Path.Combine(wRootPath + "/Uploads", fileName);

        //        using (var filestream = new FileStream(path1, FileMode.Create))
        //        {
        //            await image.CopyToAsync(filestream);
        //        }
        //        Products store = new Products();
        //        store.Image = fileName;
        //        store.Title = name;
        //        store.Description = desc;
        //        store.CategoryId =categoryId;
        //        store.Quantity = quantity;
        //        store.Price = price;    
        //        store.Cost = cost;
        //        store.StoreId = storeId;    


        //        _context.Add(store);
        //        _context.SaveChanges();

        //    }

        //    return RedirectToAction("Stores");

        //}
        //public IActionResult DeleteStoreProducts(int id)
        //{
        //    var store = _context.Products.Where(x => x.ProductsId == id).SingleOrDefault();
        //    int storeId =(int) store.StoreId;
        //    if (store != null)
        //    {
        //        _context.Remove(store);
        //    }


        //    _context.SaveChanges();

        //    return RedirectToAction("StoreProducts", storeId);
        //}

        //public IActionResult Stores()
        //{
        //    var cate = _context.Category.ToList();
        //    var store = _context.Store.ToList();

        //    ViewBag.List=cate;

        //    var availableStores = from c in cate
        //                          join s in store on c.CategoryId equals s.CategoryId
        //                          select new StoreInfo
        //                          {
        //                              Category=c,
        //                              Store=s
        //                          };

        //    return View(availableStores);
        //}




        public IActionResult Logout()
        {

            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }




        //********************************************************
        public IActionResult Sailing()
        {
            var customer = _context.User.ToList();
            var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
            var sailing = _context.Sailing.ToList();

            var myRecentOrder = from c in customer
                                join
                              cat in carts on c.UserId equals cat.OwnerId
                                join s in sailing on cat.CartId equals s.CartId
                                select new OrderDetails
                                {
                                    User = c,
                                    Cart = cat,
                                    Order = s
                                };



            return View(myRecentOrder);
        }
        [HttpPost]
        public IActionResult FillterSailing(DateTime? start, DateTime? end)
        {
            if (start != null && end != null)
            {
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                var sailing = _context.Sailing.Where(x=> x.SaleDate>= start && x.SaleDate<=end).ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.OwnerId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };




                return View("Sailing", myRecentOrder);
            }
            else if (start != null && end == null)
            {
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                var sailing = _context.Sailing.Where(x => x.SaleDate >= start).ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.OwnerId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };




                return View("Sailing", myRecentOrder);
            }
            else if (start == null && end != null)
            {
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart =>cart.IsActive == false).ToList();
                var sailing = _context.Sailing.Where(x => x.SaleDate <= end).ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.OwnerId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };



                return View("Sailing", myRecentOrder);
            }
            else
            {
                return RedirectToAction("Sailing", "Admin");
            }

        }
        public IActionResult Renuve()
        {
            var customer = _context.User.ToList();
            var carts = _context.Cart.Where(cart=> cart.IsActive == false).ToList();
            var sailing = _context.Sailing.ToList();

            var myRecentOrder = from c in customer
                                join
                              cat in carts on c.UserId equals cat.OwnerId
                                join s in sailing on cat.CartId equals s.CartId
                                select new OrderDetails
                                {
                                    User = c,
                                    Cart = cat,
                                    Order = s
                                };



            return View(myRecentOrder);

        }
        [HttpPost]
        public IActionResult FillterRenuve(DateTime? start, DateTime? end)
        {
            if (start != null && end != null)
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var carts = _context.Cart.Where(cart => cart.OwnerId == HttpContext.Session.GetInt32("Id") && cart.IsActive == false).ToList();
                var sailing = _context.Sailing.Where(x => x.SaleDate >= start && x.SaleDate <= end).ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.OwnerId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };




                return View("Renuve", myRecentOrder);
            }
            else if (start != null && end == null)
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var carts = _context.Cart.Where(cart => cart.OwnerId == HttpContext.Session.GetInt32("Id") && cart.IsActive == false).ToList();
                var sailing = _context.Sailing.Where(x => x.SaleDate >= start).ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.OwnerId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };



                return View("Renuve", myRecentOrder);
            }
            else if (start == null && end != null)
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var carts = _context.Cart.Where(cart => cart.OwnerId == HttpContext.Session.GetInt32("Id") && cart.IsActive == false).ToList();
                var sailing = _context.Sailing.Where(x => x.SaleDate <= end).ToList();

                var myRecentOrder = from c in customer
                                    join
                                  cat in carts on c.UserId equals cat.OwnerId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };



                return View("Renuve", myRecentOrder);
            }
            else
            {
                return RedirectToAction("Renuve", "Admin");
            }



        }

    }
}
