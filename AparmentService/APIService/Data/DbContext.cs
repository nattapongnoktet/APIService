using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace APIService.Entities;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CenterDatum> CenterData { get; set; }

    public virtual DbSet<FurnitureMaster> FurnitureMasters { get; set; }

    public virtual DbSet<MasterBuilding> MasterBuildings { get; set; }

    public virtual DbSet<MasterCar> MasterCars { get; set; }

    public virtual DbSet<MasterFloor> MasterFloors { get; set; }

    public virtual DbSet<MasterResidence> MasterResidences { get; set; }

    public virtual DbSet<MasterRole> MasterRoles { get; set; }

    public virtual DbSet<MasterRoom> MasterRooms { get; set; }

    public virtual DbSet<MasterUser> MasterUsers { get; set; }

    public virtual DbSet<MasterZipCode> MasterZipCodes { get; set; }

    public virtual DbSet<Sheet1> Sheet1s { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserMapping> UserMappings { get; set; }

    public virtual DbSet<VwMasterResidence> VwMasterResidences { get; set; }

    public virtual DbSet<VwUserMapping> VwUserMappings { get; set; }

//     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//         => optionsBuilder.UseSqlServer("Server=LAPTOP-AOR65640\\MSSQL2019;Database=WMAparment;User Id=sa;Password=1qazxsw2;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Thai_CI_AS");

        modelBuilder.Entity<CenterDatum>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DataDesription).HasMaxLength(255);
            entity.Property(e => e.DataName).HasMaxLength(255);
            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.TypeData).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCreate).HasMaxLength(50);
            entity.Property(e => e.UserUpdate).HasMaxLength(50);
        });

        modelBuilder.Entity<FurnitureMaster>(entity =>
        {
            entity.HasKey(e => e.RowId);

            entity.ToTable("FurnitureMaster");

            entity.Property(e => e.RowId).HasColumnName("RowID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.FurnitureId).HasColumnName("FurnitureID");
            entity.Property(e => e.FurnitureName).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.RoomUse).HasMaxLength(100);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<MasterBuilding>(entity =>
        {
            entity.ToTable("MasterBuilding");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.BuildingName).HasMaxLength(255);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.ResidenceId).HasColumnName("ResidenceID");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<MasterCar>(entity =>
        {
            entity.HasKey(e => e.RowId);

            entity.ToTable("MasterCar");

            entity.Property(e => e.RowId).HasColumnName("RowID");
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.CarColor).HasMaxLength(100);
            entity.Property(e => e.CarId).HasColumnName("CarID");
            entity.Property(e => e.CarNo).HasMaxLength(100);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<MasterFloor>(entity =>
        {
            entity.ToTable("MasterFloor");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.BuildingId)
                .HasMaxLength(50)
                .HasColumnName("BuildingID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Floor).HasMaxLength(50);
            entity.Property(e => e.ResidenceId)
                .HasMaxLength(50)
                .HasColumnName("ResidenceID");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<MasterResidence>(entity =>
        {
            entity.ToTable("MasterResidence");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.BillingDay).HasMaxLength(50);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(500);
            entity.Property(e => e.Latitude)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnType("text");
            entity.Property(e => e.Longitude)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnType("text");
            entity.Property(e => e.OwnerId)
                .HasMaxLength(50)
                .HasColumnName("OwnerID");
            entity.Property(e => e.PaymentLastDay).HasMaxLength(50);
            entity.Property(e => e.Province).HasMaxLength(500);
            entity.Property(e => e.ResidenceEng)
                .HasMaxLength(1000)
                .HasColumnName("ResidenceENG");
            entity.Property(e => e.ResidenceTh)
                .HasMaxLength(1000)
                .HasColumnName("ResidenceTH");
            entity.Property(e => e.ResidenceType).HasMaxLength(100);
            entity.Property(e => e.Road).HasMaxLength(500);
            entity.Property(e => e.Soi).HasMaxLength(500);
            entity.Property(e => e.SubDistrict).HasMaxLength(500);
            entity.Property(e => e.Tel).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCreate).HasMaxLength(50);
            entity.Property(e => e.UserUpdate).HasMaxLength(50);
        });

        modelBuilder.Entity<MasterRole>(entity =>
        {
            entity.HasKey(e => e.RowId);

            entity.ToTable("MasterRole");

            entity.Property(e => e.RowId).HasColumnName("RowID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.RoleId).HasMaxLength(50);
            entity.Property(e => e.RoleName).HasMaxLength(100);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCreate).HasMaxLength(50);
            entity.Property(e => e.UserUpdate).HasMaxLength(50);
        });

        modelBuilder.Entity<MasterRoom>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MasterRoom");

            entity.Property(e => e.BuildingId)
                .HasMaxLength(50)
                .HasColumnName("BuildingID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Floor).HasMaxLength(50);
            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.LimitPerson).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ResidenceId)
                .HasMaxLength(50)
                .HasColumnName("ResidenceID");
            entity.Property(e => e.RoomName).HasMaxLength(100);
            entity.Property(e => e.RoomSize).HasMaxLength(100);
            entity.Property(e => e.RoomType).HasMaxLength(100);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasMaxLength(50);
        });

        modelBuilder.Entity<MasterUser>(entity =>
        {
            entity.HasKey(e => e.RowId);

            entity.ToTable("MasterUser");

            entity.Property(e => e.RowId)
                .HasMaxLength(50)
                .HasColumnName("RowID");
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Bod)
                .HasColumnType("datetime")
                .HasColumnName("BOD");
            entity.Property(e => e.CardId).HasColumnName("CardID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(300);
            entity.Property(e => e.Gender).HasMaxLength(100);
            entity.Property(e => e.LineId)
                .HasMaxLength(500)
                .HasColumnName("LineID");
            entity.Property(e => e.Name).HasMaxLength(500);
            entity.Property(e => e.Nationality).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(4000);
            entity.Property(e => e.Province).HasMaxLength(500);
            entity.Property(e => e.Road).HasMaxLength(500);
            entity.Property(e => e.RoleId).HasMaxLength(50);
            entity.Property(e => e.Soi).HasMaxLength(500);
            entity.Property(e => e.SubDistrict).HasMaxLength(500);
            entity.Property(e => e.Surname).HasMaxLength(500);
            entity.Property(e => e.Tel).HasMaxLength(50);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCreate).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<MasterZipCode>(entity =>
        {
            entity.HasKey(e => e.RowId);

            entity.ToTable("MasterZipCode");

            entity.Property(e => e.RowId).HasColumnName("RowID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DistrictEng).HasMaxLength(500);
            entity.Property(e => e.DistrictId).HasColumnName("DistrictID");
            entity.Property(e => e.DistrictThai).HasMaxLength(500);
            entity.Property(e => e.ProvinceEng).HasMaxLength(500);
            entity.Property(e => e.ProvinceId).HasColumnName("ProvinceID");
            entity.Property(e => e.ProvinceThai).HasMaxLength(500);
            entity.Property(e => e.TambonEng).HasMaxLength(500);
            entity.Property(e => e.TambonId).HasColumnName("TambonID");
            entity.Property(e => e.TambonThai).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Zone).HasMaxLength(100);
        });

        modelBuilder.Entity<Sheet1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sheet1$");

            entity.Property(e => e.DistrictEng).HasMaxLength(255);
            entity.Property(e => e.DistrictEngShort).HasMaxLength(255);
            entity.Property(e => e.DistrictId).HasColumnName("DistrictID");
            entity.Property(e => e.DistrictThai).HasMaxLength(255);
            entity.Property(e => e.DistrictThaiShort).HasMaxLength(255);
            entity.Property(e => e.ProvinceEng).HasMaxLength(255);
            entity.Property(e => e.ProvinceId).HasColumnName("ProvinceID");
            entity.Property(e => e.ProvinceThai).HasMaxLength(255);
            entity.Property(e => e.TambonEng).HasMaxLength(255);
            entity.Property(e => e.TambonEngShort).HasMaxLength(255);
            entity.Property(e => e.TambonId).HasColumnName("TambonID");
            entity.Property(e => e.TambonThai).HasMaxLength(255);
            entity.Property(e => e.TambonThaiShort).HasMaxLength(255);
            entity.Property(e => e.Zone).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserName);

            entity.ToTable("User");

            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .HasColumnName("USER_NAME");
            entity.Property(e => e.CreateBy)
                .HasMaxLength(50)
                .HasColumnName("CREATE_BY");
            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasColumnName("CREATE_DATE");
            entity.Property(e => e.InvalidLogin).HasColumnName("INVALID_LOGIN");
            entity.Property(e => e.IsLock).HasColumnName("IS_LOCK");
            entity.Property(e => e.LastUpdateBy)
                .HasMaxLength(50)
                .HasColumnName("LAST_UPDATE_BY");
            entity.Property(e => e.LastUpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("LAST_UPDATE_DATE");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("ROLE");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<UserMapping>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("UserMapping");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.ResidenceId)
                .HasMaxLength(50)
                .HasColumnName("ResidenceID");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCreate).HasMaxLength(255);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .HasColumnName("UserID");
            entity.Property(e => e.UserUpdate).HasMaxLength(255);
        });

        modelBuilder.Entity<VwMasterResidence>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwMasterResidence");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.BillingDay).HasMaxLength(255);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(500);
            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.Latitude)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnType("text");
            entity.Property(e => e.Longitude)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnType("text");
            entity.Property(e => e.OwnerId)
                .HasMaxLength(50)
                .HasColumnName("OwnerID");
            entity.Property(e => e.PaymentLastDay).HasMaxLength(255);
            entity.Property(e => e.Province).HasMaxLength(500);
            entity.Property(e => e.ResidenceEng)
                .HasMaxLength(1000)
                .HasColumnName("ResidenceENG");
            entity.Property(e => e.ResidenceTh)
                .HasMaxLength(1000)
                .HasColumnName("ResidenceTH");
            entity.Property(e => e.ResidenceType).HasMaxLength(100);
            entity.Property(e => e.Road).HasMaxLength(500);
            entity.Property(e => e.Soi).HasMaxLength(500);
            entity.Property(e => e.SubDistrict).HasMaxLength(500);
            entity.Property(e => e.Tel).HasMaxLength(500);
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCreate).HasMaxLength(50);
            entity.Property(e => e.UserUpdate).HasMaxLength(50);
        });

        modelBuilder.Entity<VwUserMapping>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwUserMapping");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(1001);
            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.ResidenceId)
                .HasMaxLength(50)
                .HasColumnName("ResidenceID");
            entity.Property(e => e.ResidenceTh)
                .HasMaxLength(1000)
                .HasColumnName("ResidenceTH");
            entity.Property(e => e.UpdateDate).HasColumnType("datetime");
            entity.Property(e => e.UserCreate).HasMaxLength(255);
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .HasColumnName("UserID");
            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.UserUpdate).HasMaxLength(255);
        });

       
    }

   partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
