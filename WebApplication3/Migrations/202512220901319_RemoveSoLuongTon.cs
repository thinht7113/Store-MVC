namespace WebApplication3.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveSoLuongTon : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.SanPham", "SoLuongTon");
        }
        
        public override void Down()
        {
            AddColumn("dbo.SanPham", "SoLuongTon", c => c.Int(nullable: false));
        }
    }
}
