using FormGiris.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGiris.Data
{
    internal class KutuphaneDbContext : DbContext
    {
        public DbSet<Uye> Uyeler { get; set; }
        public DbSet<Kitap> Kitaplar { get; set; }
        public DbSet<Tur> Turler { get; set; }
        public DbSet<Odunc> OduncAlimlari { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=BUSRA-EV\\SQLEXPRESS;Database=KutuphaneDb;Trusted_Connection=True;TrustServerCertificate=True;\r\n");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Türler
            modelBuilder.Entity<Tur>().HasData(
                new Tur { Id = 1, Ad = "Dünya Klasikleri" },
                new Tur { Id = 2, Ad = "Fantastik" },
                new Tur { Id = 3, Ad = "Korku" },
                new Tur { Id = 4, Ad = "Bilim" },
                new Tur { Id = 5, Ad = "Tarih" }
            );

            // Dünya Klasikleri
            modelBuilder.Entity<Kitap>().HasData(
                new Kitap { Id = 1, Ad = "Suç ve Ceza", Yazar = "Fyodor Dostoyevski", Koken = "Rusya", TurId = 1 },
                new Kitap { Id = 2, Ad = "Anna Karenina", Yazar = "Lev Tolstoy", Koken = "Rusya", TurId = 1 },
                new Kitap { Id = 3, Ad = "Yüzyıllık Yalnızlık", Yazar = "Gabriel García Márquez", Koken = "Kolombiya", TurId = 1 },
                new Kitap { Id = 4, Ad = "Kürk Mantolu Madonna", Yazar = "Sabahattin Ali", Koken = "Türkiye", TurId = 1 },
                new Kitap { Id = 5, Ad = "Tutunamayanlar", Yazar = "Oğuz Atay", Koken = "Türkiye", TurId = 1 },
                new Kitap { Id = 6, Ad = "Korku", Yazar = "Stefan Zweig", Koken = "Avusturya", TurId = 1 }
            );

            // Fantastik
            modelBuilder.Entity<Kitap>().HasData(
                new Kitap { Id = 7, Ad = "The Lord of the Rings", Yazar = "J.R.R. Tolkien", Koken = "İngiltere", TurId = 2 },
                new Kitap { Id = 8, Ad = "Harry Potter ve Felsefe Taşı", Yazar = "J.K. Rowling", Koken = "İngiltere", TurId = 2 },
                new Kitap { Id = 9, Ad = "A Game Of Thrones", Yazar = "George R.R. Martin", Koken = "ABD", TurId = 2 },
                new Kitap { Id = 10, Ad = "The Name Of the Wind", Yazar = "Patrick Rothfuss", Koken = "ABD", TurId = 2 },
                new Kitap { Id = 11, Ad = "Puslu Kıtalar Atlası", Yazar = "İhsan Oktay Anar", Koken = "Türkiye", TurId = 2 },
                new Kitap { Id = 12, Ad = "Varislerin Oyunu", Yazar = "Shanbhag", Koken = "Hindistan", TurId = 2 },
                new Kitap { Id = 13, Ad = "The Whisperer in Darkness", Yazar = "H.P. Lovecraft", Koken = "ABD", TurId = 2 }
            );

            // Korku
            modelBuilder.Entity<Kitap>().HasData(
                new Kitap { Id = 14, Ad = "Dracula", Yazar = "Bram Stoker", Koken = "İrlanda", TurId = 3 },
                new Kitap { Id = 15, Ad = "Frankenstein", Yazar = "Mary Shelley", Koken = "İngiltere", TurId = 3 },
                new Kitap { Id = 16, Ad = "The Shining", Yazar = "Stephen King", Koken = "ABD", TurId = 3 },
                new Kitap { Id = 17, Ad = "Kabus", Yazar = "Dean Koontz", Koken = "ABD", TurId = 3 },
                new Kitap { Id = 18, Ad = "The Haunting of Hill House", Yazar = "Shirley Jackson", Koken = "ABD", TurId = 3 }
            );

            // Bilim
            modelBuilder.Entity<Kitap>().HasData(
                new Kitap { Id = 19, Ad = "Cosmos", Yazar = "Carl Sagan", Koken = "ABD", TurId = 4 },
                new Kitap { Id = 20, Ad = "The Gene", Yazar = "Siddhartha Mukherjee", Koken = "ABD", TurId = 4 },
                new Kitap { Id = 21, Ad = "Bilimle Sohbetler", Yazar = "Albert Einstein", Koken = "Almanya", TurId = 4 },
                new Kitap { Id = 22, Ad = "The Selfish Gene", Yazar = "Richard Dawkins", Koken = "İngiltere", TurId = 4 },
                new Kitap { Id = 23, Ad = "A Brief History Of Time", Yazar = "Stephen Hawking", Koken = "İngiltere", TurId = 4 }
            );

            // Tarih
            modelBuilder.Entity<Kitap>().HasData(
                new Kitap { Id = 24, Ad = "Nutuk", Yazar = "Mustafa Kemal Atatürk", Koken = "Türkiye", TurId = 5 },
                new Kitap { Id = 25, Ad = "The Silk Roads", Yazar = "Peter Frankopan", Koken = "İngiltere", TurId = 5 },
                new Kitap { Id = 26, Ad = "Türk Medeniyeti Tarihi", Yazar = "Osman Turan", Koken = "Türkiye", TurId = 5 },
                new Kitap { Id = 27, Ad = "Tanrının Kırbacı Atilla", Yazar = "Franz Altheim", Koken = "Almanya", TurId = 5 },
                new Kitap { Id = 28, Ad = "Osman's Dream", Yazar = "Caroline Finkel", Koken = "İngiltere", TurId = 5 },
                new Kitap { Id = 29, Ad = "Cumhuriyetin Doğuşu", Yazar = "Erik Jan Zürcher", Koken = "Hollanda", TurId = 5 }
            );
        }
    }
}
