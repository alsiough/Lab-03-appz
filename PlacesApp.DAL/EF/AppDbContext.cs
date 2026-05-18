using Microsoft.EntityFrameworkCore;
using PlacesApp.DAL.Entities;

namespace PlacesApp.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<PlaceEntity> Places { get; set; }
        public DbSet<ReviewEntity> Reviews { get; set; }
        public DbSet<QuestionEntity> Questions { get; set; }
        public DbSet<AnswerEntity> Answers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("PlacesDb");
        }
    }
}