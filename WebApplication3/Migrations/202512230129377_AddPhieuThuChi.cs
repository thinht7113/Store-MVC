namespace WebApplication3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPhieuThuChi : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PhieuThuChis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LaPhieuThu = c.Boolean(nullable: false),
                        SoTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                        LyDo = c.String(nullable: false, maxLength: 255),
                        GhiChu = c.String(),
                        NgayTao = c.DateTime(nullable: false),
                        NguoiTao = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.PhieuThuChis");
        }
    }
}
