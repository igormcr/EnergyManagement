using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TsaEnergy.Models.Entities;
using TsaEnergy.Models;
using Grafana.Models;
using TsaEnergy.Models.Entities._Base;

namespace TsaEnergy.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Asset> Asset { get; set; }
        public DbSet<Grafanas> Grafana { get; set; }
        public DbSet<PanelsGrafana> PanelsGrafana { get; set; }
        public DbSet<DataSourceItemModel> DataSourceItemModel { get; set; }
        public DbSet<SystemParameters> SystemParameters { get; set; }
        public DbSet<OpcDa> OpcDa { get; set; }
        public DbSet<OpcDaItem> opcDaItem { get; set; }
        public DbSet<SqlDataSource> SqlDataSource { get; set; }
        public DbSet<DataSourceAndItem> DataSourceAndItem { get; set; }
        public DbSet<TableControl> TableControls { get; set; }
        public DbSet<Models.Entities.Dashboard> Dashboards { get; set; }
        public DbSet<Models.Entities.DataSourceModel> DatasourceModel { get; set; }
        //    protected override void OnModelCreating(ModelBuilder modelBuilder)
        //    {
        //        base.OnModelCreating(modelBuilder); // Call the base implementation if necessary

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder); // Call the base implementation if necessary

        //    modelBuilder.Entity<Asset>().HasKey(a => a.idAsset);

        //}

        // You can keep the UserController class unchanged
        public class UserController : Controller
        {
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly ApplicationDbContext _context;

            public UserController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
            {
                _userManager = userManager;
                _context = context;
            }

            // Example action for user registration
            public async Task<IActionResult> Register(string email, string password)
            {
                var user = new ApplicationUser { UserName = email, Email = email };
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    // User successfully registered
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Registration failed, handle errors
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(); // Return to registration view with errors
                }
            }
        }
    }
}
