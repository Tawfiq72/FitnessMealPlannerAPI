namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ingredients",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        CaloriesPer100g = c.Int(nullable: false),
                        ProteinPer100g = c.Double(nullable: false),
                        CarbsPer100g = c.Double(nullable: false),
                        FatPer100g = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MealIngredients",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MealId = c.Int(nullable: false),
                        IngredientId = c.Int(nullable: false),
                        Quantity = c.Double(nullable: false),
                        Unit = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Ingredients", t => t.IngredientId, cascadeDelete: true)
                .ForeignKey("dbo.Meals", t => t.MealId, cascadeDelete: true)
                .Index(t => t.MealId)
                .Index(t => t.IngredientId);
            
            CreateTable(
                "dbo.Meals",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                        Description = c.String(),
                        Calories = c.Int(nullable: false),
                        ProteinGrams = c.Double(nullable: false),
                        CarbsGrams = c.Double(nullable: false),
                        FatGrams = c.Double(nullable: false),
                        ServingSize = c.Double(nullable: false),
                        ServingUnit = c.String(maxLength: 20),
                        ImageUrl = c.String(maxLength: 500),
                        IsPublic = c.Boolean(nullable: false),
                        MealType = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MealPlanItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MealPlanId = c.Int(nullable: false),
                        MealId = c.Int(nullable: false),
                        MealTime = c.Int(nullable: false),
                        Servings = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meals", t => t.MealId, cascadeDelete: true)
                .ForeignKey("dbo.MealPlans", t => t.MealPlanId, cascadeDelete: true)
                .Index(t => t.MealPlanId)
                .Index(t => t.MealId);
            
            CreateTable(
                "dbo.MealPlans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false),
                        Title = c.String(maxLength: 150),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false, maxLength: 100),
                        Name = c.String(nullable: false, maxLength: 50),
                        PasswordHash = c.String(nullable: false, maxLength: 100),
                        DateOfBirth = c.DateTime(),
                        HeightCM = c.Double(),
                        WeightKG = c.Double(),
                        ActivityLevel = c.Int(nullable: false),
                        Goal = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Reminders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Title = c.String(maxLength: 200),
                        Message = c.String(),
                        RemindAt = c.DateTime(nullable: false),
                        IsSent = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.UserMealLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        MealId = c.Int(nullable: false),
                        ConsumedAt = c.DateTime(nullable: false),
                        Servings = c.Double(nullable: false),
                        CaloriesSnapshot = c.Int(nullable: false),
                        ProteinSnapshot = c.Double(nullable: false),
                        CarbsSnapshot = c.Double(nullable: false),
                        FatSnapshot = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meals", t => t.MealId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.MealId);
            
            CreateTable(
                "dbo.UserPreferences",
                c => new
                    {
                        UserId = c.Int(nullable: false),
                        DietType = c.String(maxLength: 50),
                        Allergies = c.String(),
                    })
                .PrimaryKey(t => t.UserId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MealIngredients", "MealId", "dbo.Meals");
            DropForeignKey("dbo.MealPlanItems", "MealPlanId", "dbo.MealPlans");
            DropForeignKey("dbo.MealPlans", "UserId", "dbo.Users");
            DropForeignKey("dbo.UserPreferences", "UserId", "dbo.Users");
            DropForeignKey("dbo.UserMealLogs", "UserId", "dbo.Users");
            DropForeignKey("dbo.UserMealLogs", "MealId", "dbo.Meals");
            DropForeignKey("dbo.Reminders", "UserId", "dbo.Users");
            DropForeignKey("dbo.MealPlanItems", "MealId", "dbo.Meals");
            DropForeignKey("dbo.MealIngredients", "IngredientId", "dbo.Ingredients");
            DropIndex("dbo.UserPreferences", new[] { "UserId" });
            DropIndex("dbo.UserMealLogs", new[] { "MealId" });
            DropIndex("dbo.UserMealLogs", new[] { "UserId" });
            DropIndex("dbo.Reminders", new[] { "UserId" });
            DropIndex("dbo.MealPlans", new[] { "UserId" });
            DropIndex("dbo.MealPlanItems", new[] { "MealId" });
            DropIndex("dbo.MealPlanItems", new[] { "MealPlanId" });
            DropIndex("dbo.MealIngredients", new[] { "IngredientId" });
            DropIndex("dbo.MealIngredients", new[] { "MealId" });
            DropTable("dbo.UserPreferences");
            DropTable("dbo.UserMealLogs");
            DropTable("dbo.Reminders");
            DropTable("dbo.Users");
            DropTable("dbo.MealPlans");
            DropTable("dbo.MealPlanItems");
            DropTable("dbo.Meals");
            DropTable("dbo.MealIngredients");
            DropTable("dbo.Ingredients");
        }
    }
}
