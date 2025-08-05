using MarketStore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MarketStore.Controllers
{
    public class UserController : Controller
    {
        private readonly StoresContext _context;
        private readonly IWebHostEnvironment _env;


        public UserController(StoresContext contea, IWebHostEnvironment env)
        {
            _context = contea;
            _env = env;
        }


        public IActionResult Index()
        {
            
                ViewBag.Customers = _context.User.Count();
                ViewBag.Coupon = _context.Products.Count();
                ViewBag.Categorty = _context.Category.Count();
                ViewBag.Employee = _context.Testimonials.Count();
                return View();
           

        }

        public IActionResult SearchByName(String searchText = "")
        {
            List<Products> getProducts;
            if (searchText != null && searchText != "")
            {
                getProducts = _context.Products.Where(item => item.Title.Contains(searchText)).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join tick in getProducts
                                on type.CategoryId equals tick.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = tick,
                                };
                return View("Products", innerJoin);
            }
            else
            {
                return RedirectToAction("Products", "User");
            }

        }



        public IActionResult Products()
        {
          
                var productDats = _context.Products.ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
              
                    var innerJoin = from type in Category
                                    join product in productDats
                                    on type.CategoryId equals product.CategoryId

                                    select new ProCategory
                                    {
                                        category = type,
                                        product = product,
                                    };
                    return View(innerJoin);
           
        }

        public IActionResult FillterCategory(int id)
        {
           
                List<Products> getProducts;
                getProducts = _context.Products.Where(item => item.CategoryId == id).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);


            
           

        }


        [HttpPost]
        public IActionResult Fillter(string name, int? categoryId = null, double? price = null)
        {
            if (categoryId == null && price == null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId == null && price == null && name != null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x => x.Title.Contains(name)).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId == null && price != null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x => x.Price <= price).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId == null && price != null && name != null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x => x.Price <= price && x.Title.Contains(name)).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId != null && price == null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId != null && price == null && name != null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId && item.Title.Contains(name)).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else if (categoryId != null && price != null && name == null)
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId && item.Price <= price).ToList();
                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            else
            {
                List<Products> getProducts;
                getProducts = _context.Products.Where(x => x.Price <= price && x.Title.Contains(name) &&
                x.CategoryId == categoryId).ToList();

                var Category = _context.Category.ToList();
                ViewBag.Funds = Category;
                var innerJoin = from type in Category
                                join product in getProducts
                                on type.CategoryId equals product.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = product,
                                };
                return View("Products", innerJoin);
            }
            //return View();
        }

        public IActionResult Profile()
        {
            var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();
            var login =_context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).ToList();

            var profile = from u in user
                          join l in login
                        on u.UserId equals l.UserId
                          select new PersonProfile
                          {
                              User = u,
                          Login=l
                          };
            return View(profile.ElementAt(0));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string email,string name , string phone , string password,IFormFile image)
        {
            var user = _context.User.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();
            var login = _context.Login.Where(x => x.UserId == HttpContext.Session.GetInt32("Id")).Single();

            if(image != null)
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
            user.Name=name;
            user.Phone=phone;
            login.Email = email;
            login.Password = password;
            _context.Update(login);
            _context.Update(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("Profile");
        }


        public IActionResult AddToMyCart(int productId)
        {
           
                var checkIfAlreadyPickThisItem = _context.CartItem.Where(item =>
                  item.CartId == HttpContext.Session.GetInt32("CartId") && item.TickietiesId == productId).FirstOrDefault();
                if (checkIfAlreadyPickThisItem == null)
                {
                    CartItem cartItemNew = new CartItem();
                    cartItemNew.CartId = HttpContext.Session.GetInt32("CartId");
                    cartItemNew.TickietiesId = productId;
                    cartItemNew.Quantity = 1;
                    _context.Add(cartItemNew);
                    _context.SaveChanges();
            }
            else
            {
                checkIfAlreadyPickThisItem.Quantity = ++checkIfAlreadyPickThisItem.Quantity;
                _context.Update(checkIfAlreadyPickThisItem);
                _context.SaveChanges();

            }
                return RedirectToAction("Cart", "User");
            }
    
        public IActionResult RemoveFromMyCart(int productId)
        {

            var bouns = _context.CartItem.Where(x => x.TickietiesId == productId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
            if (bouns != null)
            {
                if(bouns.Quantity == 1)
                {
                    _context.Remove(bouns);
                    _context.SaveChanges();
                }
                else
                {
                    bouns.Quantity = --bouns.Quantity;
                    _context.Update(bouns);
                    _context.SaveChanges();
                }
              
            }

            _context.SaveChanges();
            return RedirectToAction("Cart", "User");
        }
        public IActionResult DeleteCartItem(int cartItemId)
        {

            var bouns = _context.CartItem.Where(x => x.TickietiesId == cartItemId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
            if (bouns != null)
            {
                //bouns.Quantity = --bouns.Quantity;
                _context.Remove(bouns);
                _context.SaveChanges();
            }

            _context.SaveChanges();
            return RedirectToAction("Cart", "User");
        }


        public IActionResult MyOrderDetails(int cartId)
        {
            var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
            var ProCus = _context.Cart.Where(cart => cart.CartId == cartId && cart.IsActive == false).ToList();
            var product = _context.CartItem.Where(item => item.CartId == cartId).ToList();
            var category = _context.Products.ToList();

            var innerJoin = from c in customer
                            join pc in ProCus
                            on c.UserId equals pc.OwnerId
                            join p in product
                            on pc.CartId equals p.CartId
                            join ct in category
                            on p.TickietiesId equals ct.ProductsId

                            select new MultiClassCartCoupn
                            {
                                users = c,
                                cart = pc,
                                items = p,
                                Products = ct
                            };
            return View(innerJoin);
        }

        public IActionResult Cart()
        {
            
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                var ProCus = _context.Cart.Where(cart => cart.OwnerId == HttpContext.Session.GetInt32("Id") && cart.IsActive == true).ToList();
                var product = _context.CartItem.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                var category = _context.Products.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.OwnerId
                                join p in product
                                on pc.CartId equals p.CartId
                                join ct in category
                                on p.TickietiesId equals ct.ProductsId

                                select new MultiClassCartCoupn
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
            
              
               

        }
        public IActionResult CheckOut()
        {
            int? myCartId = HttpContext.Session.GetInt32("CartId");

                if (myCartId != null)
                {
                    var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
                    var ProCus = _context.Cart.Where(cart => cart.OwnerId == HttpContext.Session.GetInt32("Id") && cart.IsActive == true).ToList();
                    var product = _context.CartItem.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                    var category = _context.Products.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.OwnerId
                                join p in product
                                on pc.CartId equals p.CartId
                                join ct in category
                                on p.TickietiesId equals ct.ProductsId

                                select new MultiClassCartCoupn
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
                }
                else
                {
                    return NotFound();
                }

        }
        public IActionResult Dashbord()
        {
            return RedirectToAction("Profile", "User");
        }

        public IActionResult AddProducts()
        {
           
            return View(_context.Category.ToList());
        }
        [HttpPost]
        public async Task<IActionResult> AddTickites(string title, int quan, string num, double price
            , string dsc,DateTime expire,string provider,int maxCount,int categoryId)
        {
            Products products = new Products();
            products.Title = title;
            products.Price = price;
            products.Quantity = quan;
            products.Number = num;
            products.AddingDate = DateTime.Now;
            products.Description = dsc;
            products.ExpireDate = expire;
            products.ProvidedCompany = provider;
            products.OwnerId = HttpContext.Session.GetInt32("Id");
            products.MaxCount = maxCount;
            products.CategoryId = categoryId;
            if (categoryId == 1)
            {
                products.Image = "course-details-tab-2.png";
            }
            else if (categoryId == 2)
            {
                products.Image = "course-details-tab-2.png";
            }
            else if (categoryId == 3)
            {
                products.Image = "course-details-tab-2.png";
            }
            else
            {
                products.Image = "course-details-tab-2.png";
            }
           
            _context.Add(products);
            await _context.SaveChangesAsync();
            return View();

        }

        public IActionResult Statisctcs()
        {
            var product = _context.Products.Where(x=>x.OwnerId==HttpContext.Session.GetInt32("Id")).ToList();
            var sailing = _context.Sailing.ToList();
            var cart = _context.Cart.Where(c => c.OwnerId != HttpContext.Session.GetInt32("Id") && c.IsActive==false).ToList();
            var cartItem=_context.CartItem.ToList();

            var saleReports = from s in sailing
                              join c in cart on s.CartId equals c.CartId
                              join ci in cartItem on c.CartId equals ci.CartId
                              join p in product on ci.TickietiesId equals p.ProductsId
                              select new UserSailingReports
                              {
                                  products=p,
                                  sale=s,
                                  Cart=c,
                                  CartItem=ci
                              };
            return View(saleReports);        
        
        }

        public IActionResult MyProducts()
        {
            int? areThereId = HttpContext.Session.GetInt32("Id");
            if (areThereId != null)
            {
                var products = _context.Products.Where(p => p.OwnerId == areThereId).ToList();
                return View(products);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult Reports()
        {
            var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("Id")).ToList();
            var carts = _context.Cart.Where(cart => cart.OwnerId == HttpContext.Session.GetInt32("Id") && cart.IsActive ==false).ToList();
            var sailing = _context.Sailing.ToList();

            var myRecentOrder = from c in customer
                                join
                              cat in carts on c.UserId equals cat.OwnerId
                                join s in sailing on cat.CartId equals s.CartId
                                select new OrderDetails
                                {
                                    User = c,
                                    Cart=cat,
                                    Order=s
                                };
            

          
            return View(myRecentOrder);

        }


        [HttpPost]
        public IActionResult PayForOrder(double totalPrice)
        {
            
            HttpContext.Session.SetString("total", totalPrice.ToString());
            return RedirectToAction("EnterPayment", "User");

        }

        public IActionResult EnterPayment()
        {
            double finalPrice = Double.Parse(HttpContext.Session.GetString("total"));
            ViewBag.Final = finalPrice;
            return View();
        }
        [HttpPost]
        public IActionResult PayByVisa(String visaNumber, int cvvCode)
        {
            double finalPrice = Double.Parse(HttpContext.Session.GetString("total"));
            var findMyCard = _context.PaymentMethod.Where(card => card.Visanumber == visaNumber
              && card.Code == cvvCode && card.Balance >= finalPrice
            ).SingleOrDefault();
            if (findMyCard != null)
            {

                var getMyItems = _context.Cart.Where(item =>
                item.CartId == HttpContext.Session.GetInt32("CartId"))
                .SingleOrDefault();

                Sailing sailing = new Sailing();
                sailing.CartId = HttpContext.Session.GetInt32("CartId");
                sailing.PaymentId = findMyCard.PaymentMethodId;
                sailing.TotalPrice = finalPrice;
                sailing.SaleDate = DateTime.Now;
                sailing.Revenue = finalPrice;
                Random r = new Random();
                int randNum = r.Next(1000000);
                sailing.OrderCode = "#2022" + DateTime.Now.DayOfYear.ToString() + randNum + "";
                _context.Add(sailing);


                getMyItems.IsActive = false;

                _context.Update(getMyItems);

                findMyCard.Balance -= finalPrice;
                _context.Update(findMyCard);

                _context.SaveChanges();


                var paymentGetWay = _context.PaymentMethod.Where(visa => visa.Visanumber == "996212359809"
                && visa.Code==114).SingleOrDefault();
                if (paymentGetWay != null)
                {
                    paymentGetWay.Balance += finalPrice;
                    _context.Update(paymentGetWay);
                    _context.SaveChanges();
                }
               

                return RedirectToAction("Reports");

            }
            else
            {
                return BadRequest();
            }
             
        }


        [HttpPost]
        public IActionResult PayByPayPal(String email, string passwod)
        {
            double finalPrice = Double.Parse(HttpContext.Session.GetString("total"));
            var findMyCard = _context.PaymentMethod.Where(card => card.Email == email
              && card.Password == passwod && card.Balance >= finalPrice
            ).SingleOrDefault();
            if (findMyCard != null)
            {

                var getMyItems = _context.Cart.Where(item =>
                item.CartId == HttpContext.Session.GetInt32("CartId"))
                .SingleOrDefault();

                Sailing sailing = new Sailing();
                sailing.CartId = HttpContext.Session.GetInt32("CartId");
                sailing.PaymentId = findMyCard.PaymentMethodId;
                sailing.TotalPrice = finalPrice;
                sailing.SaleDate = DateTime.Now;
                sailing.Revenue = finalPrice;
                Random r = new Random();
                int randNum = r.Next(1000000);
                sailing.OrderCode = "#2022"+DateTime.Now.DayOfYear.ToString()+ randNum+"";

                _context.Add(sailing);


                getMyItems.IsActive = false;

                _context.Update(getMyItems);

                findMyCard.Balance -= finalPrice;
                _context.Update(findMyCard);

                _context.SaveChanges();

                var paymentGetWay = _context.PaymentMethod.Where(visa => visa.Visanumber == "996212359809"
                      && visa.Code == 114).SingleOrDefault();
                if (paymentGetWay != null)
                {
                    paymentGetWay.Balance += finalPrice;
                    _context.Update(paymentGetWay);
                    _context.SaveChanges();
                }


                return RedirectToAction("Reports");

            }
            else
            {
                return BadRequest();
            }


        }
        public IActionResult AddTestimonals()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddTestimonals(String userText)
        {
            Testimonials testimonials = new Testimonials();
            testimonials.Comment = userText;
            testimonials.Title = "My Opinion";
            testimonials.UserId = (int)HttpContext.Session.GetInt32("Id");
            _context.Add(testimonials);
            _context.SaveChanges();
            return RedirectToAction("Index", "User");
        }


        public IActionResult WishList()
        {
            var wishList = _context.WishList.Where(x => x.OwnerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (wishList != null)
            {
                var wishItems = _context.WishListItem.Where(y => y.WishListId == wishList.WishListId).ToList();
                var products=_context.Products.ToList();

                var innerjoinWish = from p in products
                                    join w in wishItems
                                  on p.ProductsId equals w.TickitesId
                                    select new WishItems
                                    {
                                        Products=p,
                                        WishListItem=w
                                    };
                return View(innerjoinWish);
            }
            else
            {
                WishList wow = new WishList();
                wow.OwnerId=HttpContext.Session.GetInt32("Id");

                _context.Add(wow);
                _context.SaveChanges();
                return RedirectToAction("WishList");
            }
           // return View();
        }
        public IActionResult InsertToWishList(int id)
        {
            var wishList = _context.WishList.Where(x => x.OwnerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (wishList != null)
            {
                var checkItem = _context.WishListItem.Where(z => z.WishListId == wishList.WishListId
                && z.TickitesId == id).SingleOrDefault();
                if (checkItem == null)
                {
                    WishListItem listItem = new WishListItem();
                    listItem.WishListId = wishList.WishListId;
                    listItem.TickitesId = id;
                    _context.Add(listItem);
                    _context.SaveChanges();
                }

            }
            return RedirectToAction("WishList");
        }

      

        public IActionResult RemoveFromWishList(int id)
        {
            var wishList = _context.WishList.Where(x => x.OwnerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (wishList != null)
            {
                var checkItem = _context.WishListItem.Where(z => z.WishListId == wishList.WishListId
                && z.TickitesId == id).SingleOrDefault();
                if (checkItem !=null)
                {
                   
                    _context.Remove(checkItem);
                    _context.SaveChanges();
                }

            }

            return RedirectToAction("WishList");
        }


        public IActionResult DeleteTickiet(int id)
        {
            var pro = _context.Products.Where(x => x.ProductsId == id).SingleOrDefault();
            if (pro != null)
            {
                _context.Remove(pro);
                _context.SaveChanges();
            }

            return RedirectToAction("MyProducts");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
      
    }
}

