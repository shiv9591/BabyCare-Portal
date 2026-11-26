using Core;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class CompanyContext : DbContext
    {
      
        public CompanyContext(DbContextOptions<CompanyContext> options) : base(options)
        {
        }


        public DbSet<Article> Articles { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Store> Stores { get; set; }

        public DbSet<State> States { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }

        public DbSet<UserBaby> UserBabies { get; set; }
        public DbSet<UserBabyPhoto> UserBabyPhotos { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Mfg> Mfgs { get; set; }

        public DbSet<ProductRating> ProductRatings { get; set; }
        public DbSet<Offer> Offers { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<ProductOrderDetail> ProductOrderDetails { get; set; }
        public DbSet<ProductOrderOffer> ProductOrderOffers { get; set; }
        public DbSet<ProductOrderPayment> ProductOrderPayments { get; set; }

        public DbSet<DispatchAgency> DispatchAgencys { get; set; }
        public DbSet<OrderDispatch> OrderDispatchs { get; set; }

        public DbSet<ArticleCategory> articleCategories { get; set; }
        public DbSet<OrderComplaintSolution> OrderComplaintSolutions { get; set; }

        public DbSet<Expert> Experts { get; set; }
        public DbSet<ArticleRating> ArticleRatings { get; set; }
        public DbSet<QuerySolution> QuerySolutions { get; set; } 
        public DbSet<ExpertQuery> ExpertQuerys { get; set; }
       



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var relationship in modelBuilder.Model
                                   .GetEntityTypes()
                                   .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        //internal async Task<Cart> FindAsync(long cartid)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
