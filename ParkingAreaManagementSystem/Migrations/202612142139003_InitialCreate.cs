namespace ParkingAreaManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EntryExits",
                c => new
                    {
                        EntryExitId = c.Int(nullable: false, identity: true),
                        VehicleId = c.Int(nullable: false),
                        SpotId = c.Int(nullable: false),
                        EntryTime = c.DateTime(nullable: false),
                        ExitTime = c.DateTime(),
                        HourlyRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalFee = c.Decimal(precision: 18, scale: 2),
                        IsCompleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.EntryExitId)
                .ForeignKey("dbo.ParkingSpots", t => t.SpotId, cascadeDelete: true)
                .ForeignKey("dbo.Vehicles", t => t.VehicleId, cascadeDelete: true)
                .Index(t => t.VehicleId)
                .Index(t => t.SpotId);
            
            CreateTable(
                "dbo.ParkingSpots",
                c => new
                    {
                        SpotId = c.Int(nullable: false, identity: true),
                        SpotCode = c.String(nullable: false, maxLength: 20),
                        SpotType = c.String(nullable: false, maxLength: 30),
                        IsOccupied = c.Boolean(nullable: false),
                        FloorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.SpotId)
                .ForeignKey("dbo.Floors", t => t.FloorId, cascadeDelete: true)
                .Index(t => t.FloorId);
            
            CreateTable(
                "dbo.Floors",
                c => new
                    {
                        FloorId = c.Int(nullable: false, identity: true),
                        FloorName = c.String(nullable: false, maxLength: 50),
                        Capacity = c.Int(nullable: false),
                        Description = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.FloorId);
            
            CreateTable(
                "dbo.Vehicles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LicensePlate = c.String(nullable: false, maxLength: 15),
                        OwnerName = c.String(nullable: false, maxLength: 30),
                        PhoneNumber = c.String(nullable: false, maxLength: 20),
                        VehicleType = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Subscriptions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        VehicleId = c.Int(nullable: false),
                        PlanType = c.String(nullable: false),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Vehicles", t => t.VehicleId, cascadeDelete: true)
                .Index(t => t.VehicleId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false, maxLength: 30),
                        Password = c.String(nullable: false, maxLength: 30),
                        Role = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Subscriptions", "VehicleId", "dbo.Vehicles");
            DropForeignKey("dbo.EntryExits", "VehicleId", "dbo.Vehicles");
            DropForeignKey("dbo.ParkingSpots", "FloorId", "dbo.Floors");
            DropForeignKey("dbo.EntryExits", "SpotId", "dbo.ParkingSpots");
            DropIndex("dbo.Subscriptions", new[] { "VehicleId" });
            DropIndex("dbo.ParkingSpots", new[] { "FloorId" });
            DropIndex("dbo.EntryExits", new[] { "SpotId" });
            DropIndex("dbo.EntryExits", new[] { "VehicleId" });
            DropTable("dbo.Users");
            DropTable("dbo.Subscriptions");
            DropTable("dbo.Vehicles");
            DropTable("dbo.Floors");
            DropTable("dbo.ParkingSpots");
            DropTable("dbo.EntryExits");
        }
    }
}
