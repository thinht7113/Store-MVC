namespace WebApplication3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FinalUpdate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BinhLuan",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SanPhamId = c.Int(nullable: false),
                        NguoiDungId = c.String(maxLength: 128),
                        NoiDung = c.String(nullable: false),
                        SoSao = c.Int(nullable: false),
                        NgayTao = c.DateTime(nullable: false),
                        DaDuyet = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.NguoiDungId)
                .ForeignKey("dbo.SanPham", t => t.SanPhamId, cascadeDelete: true)
                .Index(t => t.SanPhamId)
                .Index(t => t.NguoiDungId);
            
            CreateTable(
                "dbo.MaGiamGia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MaCode = c.String(nullable: false, maxLength: 50),
                        SoTienGiam = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SoLuong = c.Int(nullable: false),
                        HanSuDung = c.DateTime(nullable: false),
                        KichHoat = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TinTuc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TieuDe = c.String(nullable: false, maxLength: 255),
                        HinhAnh = c.String(),
                        TomTat = c.String(maxLength: 500),
                        NoiDung = c.String(),
                        NgayTao = c.DateTime(nullable: false),
                        HienThi = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.SanPham", "IsFlashSale", c => c.Boolean(nullable: false));
            AddColumn("dbo.SanPham", "GiaFlashSale", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.SanPham", "NgayKetThucFlashSale", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.BinhLuan", "SanPhamId", "dbo.SanPham");
            DropForeignKey("dbo.BinhLuan", "NguoiDungId", "dbo.AspNetUsers");
            DropIndex("dbo.BinhLuan", new[] { "NguoiDungId" });
            DropIndex("dbo.BinhLuan", new[] { "SanPhamId" });
            DropColumn("dbo.SanPham", "NgayKetThucFlashSale");
            DropColumn("dbo.SanPham", "GiaFlashSale");
            DropColumn("dbo.SanPham", "IsFlashSale");
            DropTable("dbo.TinTuc");
            DropTable("dbo.MaGiamGia");
            DropTable("dbo.BinhLuan");
        }
    }
}
