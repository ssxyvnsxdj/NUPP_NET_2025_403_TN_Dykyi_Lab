using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Infrastructure.Models;

namespace VeterinaryClinic.Infrastructure
{
    public class VeterinaryClinicContext : DbContext
    {
        public DbSet<AnimalModel> Animals { get; set; }
        public DbSet<DogModel> Dogs { get; set; }
        public DbSet<CatModel> Cats { get; set; }
        public DbSet<OwnerModel> Owners { get; set; }
        public DbSet<MedicalRecordModel> MedicalRecords { get; set; }
        public DbSet<DoctorModel> Doctors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Вказуємо SQLite як СУБД та ім'я файлу БД
            optionsBuilder.UseSqlite("Data Source=veterinary_clinic.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Table-per-Type (TPT) - Таблиця на тип для наслідування
            modelBuilder.Entity<DogModel>().ToTable("Dogs");
            modelBuilder.Entity<CatModel>().ToTable("Cats");

            // 2. Зв'язок Один-до-багатьох (Один Власник має багато Тварин)
            modelBuilder.Entity<OwnerModel>()
                .HasMany(o => o.Animals)
                .WithOne(a => a.Owner)
                .HasForeignKey(a => a.OwnerId);

            // 3. Зв'язок Один-до-одного (Одна Тварина має одну Медкарту)
            modelBuilder.Entity<AnimalModel>()
                .HasOne(a => a.MedicalRecord)
                .WithOne(m => m.Animal)
                .HasForeignKey<MedicalRecordModel>(m => m.AnimalId);

            // 4. Зв'язок Багато-до-багатьох (Багато Лікарів лікують багато Тварин)
            modelBuilder.Entity<DoctorModel>()
                .HasMany(d => d.Patients)
                .WithMany(a => a.Doctors);
        }
    }
}