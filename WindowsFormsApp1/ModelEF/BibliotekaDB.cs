
using System;
using System.ComponentModel.DataAnnotations.Schema;

using System.Data.Entity;
using System.Linq;

namespace WindowsFormsApp1.ModelEF
{
    public partial class BibliotekaDB : DbContext
    {
        public BibliotekaDB()
            : base("name=BibliotekaDB1")
        {
        }

        public virtual DbSet<autor> autor { get; set; }
        public virtual DbSet<book> book { get; set; }
        public virtual DbSet<ex> ex { get; set; }
        public virtual DbSet<genre> genre { get; set; }
        public virtual DbSet<izd> izd { get; set; }
        public DbSet<admin> admin { get; set; }

        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<autor>()
                .Property(e => e.surname)
                .IsUnicode(false);

            modelBuilder.Entity<autor>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<autor>()
                .Property(e => e.otches)
                .IsUnicode(false);

            modelBuilder.Entity<autor>()
                .HasMany(e => e.book)
                .WithRequired(e => e.autor)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<book>()
                .Property(e => e.ISBN)
                .IsUnicode(false);

            modelBuilder.Entity<book>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<book>()
                .Property(e => e.lang)
                .IsUnicode(false);

            modelBuilder.Entity<book>()
                .Property(e => e.annot)
                .IsUnicode(false);

            modelBuilder.Entity<book>()
                .Property(e => e.dop)
                .IsUnicode(false);

            modelBuilder.Entity<ex>()
                .Property(e => e.mest)
                .IsUnicode(false);

            modelBuilder.Entity<ex>()
                .Property(e => e.coast)
                .HasPrecision(19, 4);

            modelBuilder.Entity<ex>()
                .HasMany(e => e.book)
                .WithRequired(e => e.ex)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<genre>()
                .Property(e => e.namegenre)
                .IsUnicode(false);

            modelBuilder.Entity<genre>()
                .HasMany(e => e.book)
                .WithRequired(e => e.genre)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<izd>()
                .Property(e => e.nameizd)
                .IsUnicode(false);

            modelBuilder.Entity<izd>()
                .Property(e => e.adres)
                .IsUnicode(false);
        }
    }
}
