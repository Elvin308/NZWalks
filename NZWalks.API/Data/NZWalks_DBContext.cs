using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalks_DBContext: DbContext
    {
        public NZWalks_DBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Walk> Walks { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Difficulty> Difficulties { get; set; }


        //seeding data to the database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

             modelBuilder.Entity<Region>().HasData(
                new Region
                {
                    Id = Guid.Parse("a33426fd-a17a-410a-834a-f0e1413d9a37"),
                    Name = "Northland",
                    Code = "NTL",
                    RegionImageUrl = "https://www.northlandnz.com"
                },
                new Region
                {
                    Id = Guid.Parse("b8ae0b0f-e7ad-490b-a05e-af337269de4b"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImageUrl = "https://www.aucklandnz.com"
                }
            );
        }
    }
}
