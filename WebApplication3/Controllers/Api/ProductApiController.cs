using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApplication3.Models;

namespace WebApplication3.Controllers.Api
{
    [RoutePrefix("api/products")]
    public class ProductApiController : ApiController
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: api/products
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetProducts(int page = 1, int pageSize = 10, int? categoryId = null, string search = null)
        {
            var query = db.SanPhams.Where(p => p.TrangThai);

            if (categoryId.HasValue)
            {
                 // Recursive category logic
                query = query.Where(p => p.DanhMucId == categoryId.Value || p.DanhMuc.DanhMucChaId == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.TenSanPham.Contains(search));
            }

            var totalItems = query.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var products = query
                .OrderByDescending(p => p.NgayTao)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList()
                .Select(p => new
                {
                    Id = p.Id,
                    Name = p.TenSanPham,
                    Price = p.Gia,
                    SalePrice = p.GiaFlashSale ?? p.GiaKhuyenMai,
                    Image = p.AnhDaiDien,
                    CategoryName = p.DanhMuc?.TenDanhMuc,
                    IsFlashSale = p.IsFlashSale
                });

            return Ok(new
            {
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = page,
                Products = products
            });
        }

        // GET: api/products/5
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetProduct(int id)
        {
            var product = db.SanPhams.Find(id);
            if (product == null || !product.TrangThai)
            {
                return NotFound();
            }

            // Increment View (Optional, maybe keep it for Web view only to avoid bot inflation, but user requested API for mobile so should probably count)
            // product.LuotXem++; 
            // db.SaveChanges(); 

            var result = new
            {
                Id = product.Id,
                Name = product.TenSanPham,
                Price = product.Gia,
                SalePrice = product.GiaFlashSale ?? product.GiaKhuyenMai,
                Description = product.MoTa,
                Detail = product.ChiTiet,
                Images = product.AnhSanPhams.Select(a => a.DuongDan).ToList(),
                CategoryName = product.DanhMuc?.TenDanhMuc,
                Attributes = product.MoTaChiTiet // Assuming this stores attrs
            };

            return Ok(result);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
