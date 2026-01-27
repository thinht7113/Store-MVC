using System.Linq;
using WebApplication3.Models;

namespace WebApplication3.Helpers
{
    public static class ConfigHelper
    {
        private static CauHinh _config;

        public static CauHinh GetConfig()
        {
            // Simple caching or just direct fetch needed? logic: direct fetch for now to avoid restart issues
            using (var db = new ApplicationDbContext())
            {
                var config = db.CauHinhs.FirstOrDefault();
                if (config == null)
                {
                    // Return Default
                    return new CauHinh
                    {
                        TenWebsite = "TechStore",
                        SoDienThoai = "0123456789",
                        Email = "contact@techstore.com",
                        DiaChi = "123 Đường ABC, Quận XYZ, TP.HCM"
                    };
                }
                return config;
            }
        }
    }
}
