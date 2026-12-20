using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SSCafe.MenuManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<AboutFeature> AboutFeatures { get; set; }
        public DbSet<HeroBanner> HeroBanners { get; set; }
        public DbSet<BookATable> BookATables { get; set; }
    }
}
