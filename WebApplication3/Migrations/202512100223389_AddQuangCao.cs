namespace WebApplication3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddQuangCao : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.QuangCao",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TieuDe = c.String(nullable: false),
                        HinhAnh = c.String(),
                        NoiDung = c.String(),
                        LienKet = c.String(),
                        ThuTu = c.Int(nullable: false),
                        HienThi = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.QuangCao");
        }
    }
}
