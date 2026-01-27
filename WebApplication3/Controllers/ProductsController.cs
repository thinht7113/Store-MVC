using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;
using PagedList;

namespace WebApplication3.Controllers
{
    public class ProductsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Products
        public ActionResult Index(int? page, int? category, string alias, string sort, string search, decimal? minPrice, decimal? maxPrice, bool? inStock, bool? isNew, bool? isBestSeller, bool? isFlashSale)
        {
            var products = db.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(alias))
            {
                var cat = db.DanhMucs.FirstOrDefault(c => c.BiDanh == alias);
                if (cat != null)
                {
                    category = cat.Id;
                }
            }

            if (category.HasValue)
            {
                // Recursive: Include products in this Category OR its Children
                products = products.Where(p => p.DanhMucId == category.Value || p.DanhMuc.DanhMucChaId == category.Value);
            }
            
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.TenSanPham.Contains(search) || p.MoTa.Contains(search));
            }

            // Price Filtering
            if (minPrice.HasValue)
            {
                products = products.Where(p => (p.GiaFlashSale ?? p.GiaKhuyenMai ?? p.Gia) >= minPrice.Value);
                ViewBag.MinPrice = minPrice;
            }
            if (maxPrice.HasValue)
            {
                products = products.Where(p => (p.GiaFlashSale ?? p.GiaKhuyenMai ?? p.Gia) <= maxPrice.Value);
                ViewBag.MaxPrice = maxPrice;
            }

            // Status Filtering
            if (inStock == true)
            {
                products = products.Where(p => p.SoLuong > 0);
            }
            if (isNew == true)
            {
                products = products.Where(p => p.Moi);
            }
            if (isBestSeller == true)
            {
                products = products.Where(p => p.BanChay);
            }
            if (isFlashSale == true)
            {
                products = products.Where(p => p.IsFlashSale);
            }

            // Pass filters back to View
            ViewBag.InStock = inStock;
            ViewBag.IsNew = isNew;
            ViewBag.IsBestSeller = isBestSeller;
            ViewBag.IsFlashSale = isFlashSale;

            // Sorting Logic
            ViewBag.CurrentSort = sort;
            ViewBag.CurrentSearch = search;
            
            switch (sort)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.GiaFlashSale ?? p.GiaKhuyenMai ?? p.Gia);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.GiaFlashSale ?? p.GiaKhuyenMai ?? p.Gia);
                    break;
                case "name_asc":
                    products = products.OrderBy(p => p.TenSanPham);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(p => p.TenSanPham);
                    break;
                case "newest":
                default:
                    products = products.OrderByDescending(p => p.NgayTao);
                    break;
            }

            int pageSize = 12;
            int pageNumber = (page ?? 1);

            ViewBag.CategoryId = category;
            ViewBag.Categories = db.DanhMucs.Where(c => c.TrangThai).OrderBy(c => c.ThuTu).ToList();

            // Pagination Logic
            int totalItems = products.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalItems = totalItems;

            var pagedProducts = products.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            
            if (Request.IsAjaxRequest())
            {
                return PartialView("_ProductList", pagedProducts);
            }

            return View(pagedProducts);
        }

        // GET: Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            // Increment View Count
            sanPham.LuotXem++;
            db.SaveChanges();

            // Recently Viewed Logic (Cookie)
            var recentlyViewedCookie = Request.Cookies["RecentlyViewed"];
            var viewedIds = new List<int>();

            if (recentlyViewedCookie != null && !string.IsNullOrEmpty(recentlyViewedCookie.Value))
            {
                viewedIds = recentlyViewedCookie.Value.Split(',').Select(int.Parse).ToList();
            }

            // Remove current id if exists to move it to top
            if (viewedIds.Contains(sanPham.Id))
            {
                viewedIds.Remove(sanPham.Id);
            }
            viewedIds.Insert(0, sanPham.Id);

            // Keep max 6 items
            if (viewedIds.Count > 6)
            {
                viewedIds = viewedIds.Take(6).ToList();
            }

            // Save back to cookie
            var newCookie = new HttpCookie("RecentlyViewed", string.Join(",", viewedIds));
            newCookie.Expires = DateTime.Now.AddDays(30);
            Response.Cookies.Add(newCookie);

            // Fetch actual products for "Recently Viewed" display (excluding current one)
            var recentProductIds = viewedIds.Where(v => v != sanPham.Id).Take(4).ToList();
            var recentProducts = db.SanPhams.Where(p => recentProductIds.Contains(p.Id) && p.TrangThai).ToList();
            
            // Order them by the order in the cookie (Logic: database returns unsorted list)
            ViewBag.RecentlyViewed = recentProducts.OrderBy(p => recentProductIds.IndexOf(p.Id)).ToList();

            // Get related products: same category, different id
            var relatedProducts = db.SanPhams
                .Where(p => p.TrangThai && p.DanhMucId == sanPham.DanhMucId && p.Id != sanPham.Id)
                .OrderByDescending(p => p.NgayTao)
                .Take(4)
                .ToList();

            // Fallback: If not enough related products, fill with Most Viewed
            if (relatedProducts.Count < 4)
            {
                var needed = 4 - relatedProducts.Count;
                var trending = db.SanPhams
                    .Where(p => p.TrangThai && p.Id != sanPham.Id && p.DanhMucId != sanPham.DanhMucId) // Avoid duplicates
                    .OrderByDescending(p => p.LuotXem)
                    .Take(needed)
                    .ToList();
                relatedProducts.AddRange(trending);
            }

            ViewBag.RelatedProducts = relatedProducts;

            return View(sanPham);
        }

        // POST: Products/LiveSearch
        [HttpPost]
        public ActionResult LiveSearch(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }

            var results = db.SanPhams
                .Where(p => p.TrangThai && p.TenSanPham.Contains(term))
                .OrderByDescending(p => p.NgayTao)
                .Take(5)
                .Select(p => new
                {
                    id = p.Id,
                    name = p.TenSanPham,
                    price = p.GiaFlashSale ?? p.GiaKhuyenMai ?? p.Gia,
                    image = p.AnhDaiDien
                })
                .ToList();

            return Json(results, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        // Quick View (AJAX)
        public ActionResult QuickView(int id)
        {
            var product = db.SanPhams.Find(id);
            if (product == null) return HttpNotFound();
            return PartialView("_QuickView", product);
        }
    }
}
