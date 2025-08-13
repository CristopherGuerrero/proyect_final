using Microsoft.EntityFrameworkCore;
using MyGram.Models;

namespace MyGram.Data;

public class MyGramDbContext : DbContext
{
    public MyGramDbContext(DbContextOptions<MyGramDbContext> options) : base(options) { }
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Post>().HasKey(p => p.Id);
        modelBuilder.Entity<Comment>().HasKey(c => c.Id);
        modelBuilder.Entity<Post>()
            .HasMany(p => p.Comments)
            .WithOne(c => c.Post!)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        var baseDate = new DateTime(2025, 8, 1);

        modelBuilder.Entity<Post>().HasData(
            new Post
            {
                Id = 1,
                Username = "ExploradorDelDesierto",
                UserAvatar = "https://via.placeholder.com/32/FF7F50/FFFFFF?text=EX",
                ImageUrl = "https://images.unsplash.com/photo-1547820102-18ee91008061",
                Caption = "Atardecer magico en el desierto. El calor del dia se convierte en la brisa fresca de la noche.",
                Likes = 1250,
                Date = new DateTime(baseDate.Year, baseDate.Month, 1, 18, 15, 0),
                Location = "Desierto de Sahara"
            },
            new Post
            {
                Id = 2,
                Username = "UrbanJungleNYC",
                UserAvatar = "https://via.placeholder.com/32/87CEEB/FFFFFF?text=NY",
                ImageUrl = "https://images.unsplash.com/photo-1577717903265-c725553574c8",
                Caption = "Manhattan en pleno verano. El calor de la ciudad es intenso, pero la energia es inigualable.",
                Likes = 2100,
                Date = new DateTime(baseDate.Year, baseDate.Month, 5, 15, 30, 0),
                Location = "Manhattan, NYC"
            },
            new Post
            {
                Id = 3,
                Username = "ExploradorDelDesierto",
                UserAvatar = "https://via.placeholder.com/32/FF7F50/FFFFFF?text=EX",
                ImageUrl = "https://images.unsplash.com/photo-1518177147-be5555627685",
                Caption = "Noches estrelladas en el desierto. La quietud y la inmensidad te hacen sentir pequeno.",
                Likes = 980,
                Date = new DateTime(baseDate.Year, baseDate.Month, 10, 21, 0, 0),
                Location = "Desierto de Atacama"
            }
        );

        modelBuilder.Entity<Comment>().HasData(
            new Comment { Id = 1, Username = "ViajeroFeliz", Text = "Impresionante vista. Me encanta el desierto.", PostId = 1 },
            new Comment { Id = 2, Username = "AventuraSiempre", Text = "El calor del desierto es algo que hay que experimentar.", PostId = 1 },
            new Comment { Id = 3, Username = "NYCLover", Text = "Demasiado calor en la ciudad. Pero vale la pena.", PostId = 2 },
            new Comment { Id = 4, Username = "SkylineViews", Text = "Esa vista de Manhattan es iconica.", PostId = 2 },
            new Comment { Id = 5, Username = "NaturalezaPura", Text = "Que maravilla. La noche en el desierto es especial.", PostId = 3 },
            new Comment { Id = 6, Username = "CieloEstrellado", Text = "La contaminacion luminica en la ciudad no permite ver esto.", PostId = 3 }
        );
    }
}
