namespace WebApplication3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BusinessFeatures : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ChiTietPhieuNhaps",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PhieuNhapId = c.Int(nullable: false),
                        SanPhamId = c.Int(nullable: false),
                        SoLuong = c.Int(nullable: false),
                        GiaNhap = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ThanhTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PhieuNhaps", t => t.PhieuNhapId, cascadeDelete: true)
                .ForeignKey("dbo.SanPham", t => t.SanPhamId, cascadeDelete: true)
                .Index(t => t.PhieuNhapId)
                .Index(t => t.SanPhamId);
            
            CreateTable(
                "dbo.PhieuNhaps",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NhaCungCapId = c.Int(nullable: false),
                        NgayNhap = c.DateTime(nullable: false),
                        TongTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NguoiLap = c.String(),
                        GhiChu = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NhaCungCaps", t => t.NhaCungCapId, cascadeDelete: true)
                .Index(t => t.NhaCungCapId);
            
            CreateTable(
                "dbo.NhaCungCaps",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TenNhaCungCap = c.String(nullable: false),
                        Email = c.String(),
                        SoDienThoai = c.String(),
                        DiaChi = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ChiTietPhieuNhaps", "SanPhamId", "dbo.SanPham");
            DropForeignKey("dbo.PhieuNhaps", "NhaCungCapId", "dbo.NhaCungCaps");
            DropForeignKey("dbo.ChiTietPhieuNhaps", "PhieuNhapId", "dbo.PhieuNhaps");
            DropIndex("dbo.PhieuNhaps", new[] { "NhaCungCapId" });
            DropIndex("dbo.ChiTietPhieuNhaps", new[] { "SanPhamId" });
            DropIndex("dbo.ChiTietPhieuNhaps", new[] { "PhieuNhapId" });
            DropTable("dbo.NhaCungCaps");
            DropTable("dbo.PhieuNhaps");
            DropTable("dbo.ChiTietPhieuNhaps");
        }
    }
}
