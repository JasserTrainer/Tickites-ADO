using MarketStore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MarketStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

       
        private readonly StoresContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        public HomeController(ILogger<HomeController> logger, StoresContext contea, IWebHostEnvironment webHostEnvironment
            , IConfiguration configuration)
        {
            _logger = logger;
            _context = contea;
            _env = webHostEnvironment;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            ViewBag.Customers = _context.User.Count();
            ViewBag.Coupon = _context.Products.Count();
            ViewBag.Categorty = _context.Category.Count();
            ViewBag.Employee = _context.Testimonials.Count();
            return View();
        }

        public IActionResult AboutUs()
        {
            var usersFeed = _context.Testimonials.Where(X=>X.IsAccepted==true).ToList();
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
        public IActionResult ContactUs()
        {
            return View();
        }

       


        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UserLogin(string usermail, string password)
        {
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            string getLastUserId = "SELECT * FROM [User2] WHERE Email = '" + usermail + " ' AND Password = " + password + "";
            SqlCommand cmd2 = new SqlCommand(getLastUserId, connection);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd2);
            DataTable datatable = new DataTable();
            dataAdapter.Fill(datatable);
            if(datatable.Rows.Count > 0)
            {
                int uid=0;
                foreach (DataRow row in datatable.Rows)
                {
                    uid = Convert.ToInt32(row["UserId"].ToString());
                    break;
                }
                if (uid == 1)
                {
                    HttpContext.Session.SetInt32("Id", uid);
                    var getAvailbaleCart = _context.Cart.Where(x => x.OwnerId == (int)uid
                    && x.IsActive == true).SingleOrDefault();
                    if (getAvailbaleCart != null)
                    {
                        HttpContext.Session.SetInt32("CartId", getAvailbaleCart.CartId);
                    }
                    else
                    {
                        Cart cart = new Cart();
                        cart.IsActive = true;
                        cart.OwnerId = uid;

                        _context.Add(cart);
                        _context.SaveChanges();

                        int cartId = _context.Cart.OrderByDescending(x => x.CartId).First().CartId;
                        HttpContext.Session.SetInt32("CartId", cartId);

                    }
                    return RedirectToAction("Index", "User");
                }
                else
                {
                    HttpContext.Session.SetInt32("Id", uid);
                    return RedirectToAction("Index", "Admin");
                }
            }
            return RedirectToAction("Login");
        }


        public IActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(string email, string newPassword, string confirmPassword)
        {
            if(confirmPassword == newPassword)
            {
                SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                string getLastUserId = "UPDATE [User2] SET Password = '" + newPassword + " ' where Email = " + email + "";
                SqlCommand cmd2 = new SqlCommand(getLastUserId, connection);
                return RedirectToAction("Login", "Home");
            }
           return View();
        }


        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Registration(string Name,IFormFile Image,string code, string PhoneNumber, int Age,string Email, string Password)
        {
            if (ModelState.IsValid)
            {
                if (Image != null)
                {
                    string wRootPath = _env.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                    var path = Path.Combine(wRootPath + "/Uploads", fileName);
                    using (var filestream = new FileStream(path, FileMode.Create))
                    {
                        await Image.CopyToAsync(filestream);
                    }
                    string insertToUserCommand3 = "INSERT INTO [User2]([Name],[Phone],[Email],[Image],[RoleId],[Password],[Age]) VALUES(@name,@phone,@email,@image,@usertype,@password,@age)";
                    SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                    SqlCommand cmd = new SqlCommand(insertToUserCommand3, connection);
                    cmd.Parameters.AddWithValue("@name", Name);
                    cmd.Parameters.AddWithValue("@phone", code+""+ PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", Email);
                    cmd.Parameters.AddWithValue("@password", Password);
                    cmd.Parameters.AddWithValue("@image", fileName);
                    cmd.Parameters.AddWithValue("@age", Age);
                    cmd.Parameters.AddWithValue("@usertype", 1);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                    return RedirectToAction("Login", "Home");
                }

            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult SearchByName(String searchText = null)
        {
            List<Products> getCoupons;
            if (searchText != null && searchText != null)
            {
                getCoupons = _context.Products.Where(item => item.Title.Contains(searchText)).ToList();
                var couponCategory = _context.Category.ToList();
                ViewBag.Funds = couponCategory;
                var innerJoin = from type in couponCategory
                                join tick in getCoupons
                                on type.CategoryId equals tick.CategoryId

                                select new ProCategory
                                {
                                    category = type,
                                    product = tick,
                                };
                return View("Coupons", innerJoin);
            }
            else
            {
                return RedirectToAction("Coupons", "User");
            }

        }

        public IActionResult Products()
        {
            
                var couponDats = _context.Products.ToList();
                var couponCategory = _context.Category.ToList();
              
                ViewBag.Funds = couponCategory;
                if (couponDats != null)
                {
                    var innerJoin = from type in couponCategory
                                    join coupon in couponDats
                                    on type.CategoryId equals coupon.CategoryId

                                    select new ProCategory
                                    {
                                        category = type,
                                        product = coupon,
                                    };
                    return View(innerJoin);
                }
            return RedirectToAction("Index");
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
        public IActionResult Fillter(string name,int? categoryId = null, double? price = null)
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
                getProducts = _context.Products.Where(x=>x.Title.Contains(name)).ToList();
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
                getProducts = _context.Products.Where(x => x.Price<= price).ToList();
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
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId &&  item.Title.Contains(name)).ToList();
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
                getProducts = _context.Products.Where(item => item.CategoryId == categoryId && item.Price<= price).ToList();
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
    }
}
