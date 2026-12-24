using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GCTL.Data.Models;

public partial class GCTL_ERP_DBContext : DbContext
{
    public GCTL_ERP_DBContext()
    {
    }

    public GCTL_ERP_DBContext(DbContextOptions<GCTL_ERP_DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CaDefCountry> CaDefCountries { get; set; }
    public virtual DbSet<CaDefCurrency> CaDefCurrencies { get; set; }
    public virtual DbSet<CoreAccessCode> CoreAccessCodes { get; set; }
    public virtual DbSet<CoreBranch> CoreBranches { get; set; }
    public virtual DbSet<CoreCompany> CoreCompanies { get; set; }
    public virtual DbSet<CoreMenuTab> CoreMenuTabs { get; set; }
    public virtual DbSet<CoreNotice> CoreNotices { get; set; }
    public virtual DbSet<CorePeriodInfo> CorePeriodInfos { get; set; }
    public virtual DbSet<CoreUserInfo> CoreUserInfos { get; set; }
    public virtual DbSet<CoreUserLog> CoreUserLogs { get; set; }
    public virtual DbSet<Country> Countries { get; set; }
    public virtual DbSet<DeleteHistory> DeleteHistories { get; set; }
    public virtual DbSet<HrmAtdShift> HrmAtdShifts { get; set; }
    public virtual DbSet<HrmDefBloodGroup> HrmDefBloodGroups { get; set; }
    public virtual DbSet<HrmDefDepartment> HrmDefDepartments { get; set; }
    public virtual DbSet<HrmDefDesignation> HrmDefDesignations { get; set; }
    public virtual DbSet<HrmDefDivision> HrmDefDivisions { get; set; }
    public virtual DbSet<HrmDefEmpType> HrmDefEmpTypes { get; set; }
    public virtual DbSet<HrmDefEmployeeStatus> HrmDefEmployeeStatuses { get; set; }
    public virtual DbSet<HrmDefGradeType> HrmDefGradeTypes { get; set; }
    public virtual DbSet<HrmDefMaritalStatus> HrmDefMaritalStatuses { get; set; }
    public virtual DbSet<HrmDefNationality> HrmDefNationalities { get; set; }
    public virtual DbSet<HrmDefReligion> HrmDefReligions { get; set; }
    public virtual DbSet<HrmDefSex> HrmDefSexes { get; set; }
    public virtual DbSet<HrmEisDefDisbursementMethod> HrmEisDefDisbursementMethods { get; set; }
    public virtual DbSet<HrmEisDefEmploymentNature> HrmEisDefEmploymentNatures { get; set; }
    public virtual DbSet<HrmEmpDigitalSignature> HrmEmpDigitalSignatures { get; set; }
    public virtual DbSet<HrmEmployee> HrmEmployees { get; set; }
    public virtual DbSet<HrmEmployeeOfficialInfo> HrmEmployeeOfficialInfos { get; set; }
    public virtual DbSet<HrmEmployeePhoto> HrmEmployeePhotos { get; set; }
    public virtual DbSet<NoticeDocumentFile> NoticeDocumentFiles { get; set; }
    public virtual DbSet<SalesCustomer> SalesCustomers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CaDefCountry>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("PK__CA_Def_C__10D1609FCC9EB6C2");

            entity.ToTable("CA_Def_Country");

            entity.Property(e => e.CountryId).HasMaxLength(50);
            entity.Property(e => e.CountryName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Ioccode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("IOCCode");
            entity.Property(e => e.Isocode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ISOCode");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Tc)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TC");
        });

        modelBuilder.Entity<CaDefCurrency>(entity =>
        {
            entity.HasKey(e => e.CurrencyId).HasName("PK__CA_Def_C__14470AF02F499A13");

            entity.ToTable("CA_Def_Currency");

            entity.Property(e => e.CurrencyId).HasMaxLength(50);
            entity.Property(e => e.CurrencyName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.NegativeFormat)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ShortName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Symbol)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Tc)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TC");
        });

        modelBuilder.Entity<CoreAccessCode>(entity =>
        {
            entity.HasKey(e => e.AccessId).HasName("PK__Core_Acc__4130D05F6FE386D9");

            entity.ToTable("Core_AccessCode");

            entity.Property(e => e.AccessCodeId).HasMaxLength(50);
            entity.Property(e => e.ControllerName).HasMaxLength(100);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.MenuId).HasMaxLength(50);
            entity.Property(e => e.MenuText).HasMaxLength(100);
            entity.Property(e => e.OrderBy).HasDefaultValue(1);
            entity.Property(e => e.ParentId).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(250);
            entity.Property(e => e.UserType)
                .HasMaxLength(50)
                .HasDefaultValue("Employee");
            entity.Property(e => e.ViewName).HasMaxLength(100);
        });

        modelBuilder.Entity<CoreBranch>(entity =>
        {
            entity.HasKey(e => e.BranchCode);

            entity.ToTable("Core_Branch");

            entity.Property(e => e.BranchCode).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.BanglaBranch).HasMaxLength(100);
            entity.Property(e => e.BranchName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.CompanyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Fax).HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("datetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<CoreCompany>(entity =>
        {
            entity.HasKey(e => e.CompanyCode).HasName("PK__Core_Com__11A0134A0BB79B17");

            entity.ToTable("Core_Company");

            entity.HasIndex(e => e.CompanyCode, "IX_Company_CompanyCode");

            entity.HasIndex(e => e.CompanyCode, "IX_Core_Company_Code");

            entity.Property(e => e.CompanyCode).HasMaxLength(10);
            entity.Property(e => e.BaseCurrency).HasMaxLength(150);
            entity.Property(e => e.City).HasMaxLength(150);
            entity.Property(e => e.CompanyBanglaName).HasMaxLength(500);
            entity.Property(e => e.CompanyName).HasMaxLength(300);
            entity.Property(e => e.CompanyShortName).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Fax).HasMaxLength(100);
            entity.Property(e => e.HotLine).HasMaxLength(150);
            entity.Property(e => e.Ldate)
                .HasColumnType("datetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(100)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(150)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(100)
                .IsFixedLength()
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.Phone1).HasMaxLength(150);
            entity.Property(e => e.Phone2).HasMaxLength(100);
            entity.Property(e => e.RegNo).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(150);
            entity.Property(e => e.Tin)
                .HasMaxLength(150)
                .HasColumnName("TIN");
            entity.Property(e => e.Url).HasColumnName("URL");
            entity.Property(e => e.ZipCode).HasMaxLength(200);
        });

        modelBuilder.Entity<CoreMenuTab>(entity =>
        {
            entity.HasKey(e => e.AutoId);

            entity.ToTable("Core_MenuTab");

            entity.Property(e => e.ControllerName).HasMaxLength(100);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.MenuId).HasMaxLength(50);
            entity.Property(e => e.OrderBy).HasDefaultValue(1);
            entity.Property(e => e.ParentId).HasMaxLength(100);
            entity.Property(e => e.TableName).HasMaxLength(50);
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(250);
            entity.Property(e => e.ViewName).HasMaxLength(100);
        });

        modelBuilder.Entity<CoreNotice>(entity =>
        {
            entity.HasKey(e => e.Tc).HasName("PK__Core_Not__3214E468E2E25DDF");

            entity.ToTable("Core_Notice");

            entity.Property(e => e.EntryDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(150)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(250)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(100)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.NoticeId)
                .HasMaxLength(20)
                .HasColumnName("NoticeID");
            entity.Property(e => e.NoticeTitle).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<CorePeriodInfo>(entity =>
        {
            entity.HasKey(e => e.Tc);

            entity.ToTable("Core_PeriodInfo");

            entity.Property(e => e.Tc)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TC");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.PeriodInfoId)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.PeriodName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.PeriodNameAdj)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.ShortName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<CoreUserInfo>(entity =>
        {
            entity.ToTable("Core_UserInfo");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccessCode).HasMaxLength(250);
            entity.Property(e => e.CustomerId)
                .HasMaxLength(50)
                .HasColumnName("CustomerID");
            entity.Property(e => e.Dob)
                .HasMaxLength(150)
                .HasColumnName("DOB");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(100)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.EntryDate).HasColumnType("smalldatetime");
            entity.Property(e => e.FactoryId)
                .HasMaxLength(50)
                .HasColumnName("FactoryID");
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsMobile).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(150)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(250)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(250)
                .HasColumnName("LUser");
            entity.Property(e => e.OffEmail).HasMaxLength(150);
            entity.Property(e => e.OffPhone).HasMaxLength(50);
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.PerEmail).HasMaxLength(150);
            entity.Property(e => e.PerPhone).HasMaxLength(50);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.SecureCode).HasMaxLength(50);
            entity.Property(e => e.SingleSession).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Type).HasMaxLength(250);
            entity.Property(e => e.UserType).HasMaxLength(50);
            entity.Property(e => e.Username)
                .HasMaxLength(250)
                .HasColumnName("username");
            entity.Property(e => e.WorkStation).HasMaxLength(250);
        });

        modelBuilder.Entity<CoreUserLog>(entity =>
        {
            entity.HasKey(e => e.UlogId);

            entity.ToTable("Core_UserLog");

            entity.HasIndex(e => e.SessionId, "IX_CoreUserLog_SessionId");

            entity.Property(e => e.UlogId).HasColumnName("ULogID");
            entity.Property(e => e.Lip)
                .HasMaxLength(250)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(150)
                .HasColumnName("LMAC");
            entity.Property(e => e.Lmip)
                .HasMaxLength(250)
                .HasColumnName("LMIP");
            entity.Property(e => e.LoginDate).HasColumnType("smalldatetime");
            entity.Property(e => e.LogoutDate).HasColumnType("smalldatetime");
            entity.Property(e => e.SessionId).HasMaxLength(64);
            entity.Property(e => e.Username)
                .HasMaxLength(250)
                .HasColumnName("username");
            entity.Property(e => e.WorkStation).HasMaxLength(150);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("PK__Country__10D160BFC8D37DA6");

            entity.ToTable("Country");

            entity.HasIndex(e => e.CountryName, "UQ__Country__E056F20171F05A26").IsUnique();

            entity.HasIndex(e => e.CountryName, "UQ__Country__E056F201AAE41B2C").IsUnique();

            entity.Property(e => e.CountryId).HasColumnName("CountryID");
            entity.Property(e => e.CountryCode).HasMaxLength(10);
            entity.Property(e => e.CountryName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeletedAt).HasColumnType("datetime");
            entity.Property(e => e.Lip)
                .HasMaxLength(20)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(30)
                .HasColumnName("LMAC");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<DeleteHistory>(entity =>
        {
            entity.HasKey(e => e.AutoId).HasName("PK__DeleteHi__6B2329055CA6EA80");

            entity.ToTable("DeleteHistory");

            entity.Property(e => e.CompanyCode).HasMaxLength(50);
            entity.Property(e => e.Dhid)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("DHID");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(90)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(150)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(90)
                .HasColumnName("LUser");
            entity.Property(e => e.TableName).HasMaxLength(255);
            entity.Property(e => e.UserInfoEmployeeId)
                .HasMaxLength(50)
                .HasColumnName("UserInfoEmployeeID");
        });

        modelBuilder.Entity<HrmAtdShift>(entity =>
        {
            entity.HasKey(e => e.AutoId).HasName("PK__HRM_ATD___385EFE482423D0E1");

            entity.ToTable("HRM_ATD_Shift");

            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.AbsentTime).HasColumnType("datetime");
            entity.Property(e => e.LateTime).HasColumnType("datetime");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.LunchBreakHour).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LunchInTime)
                .HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.LunchOutTime)
                .HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Remarks)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.ShiftCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ShiftEndTime).HasColumnType("datetime");
            entity.Property(e => e.ShiftName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ShiftShortName)
                .IsRequired()
                .HasMaxLength(250);
            entity.Property(e => e.ShiftStartTime).HasColumnType("datetime");
            entity.Property(e => e.ShiftTypeId)
                .HasMaxLength(15)
                .HasColumnName("ShiftTypeID");
            entity.Property(e => e.Wef)
                .HasColumnType("datetime")
                .HasColumnName("WEF");
        });

        modelBuilder.Entity<HrmDefBloodGroup>(entity =>
        {
            entity.HasKey(e => e.BloodGroupCode).HasName("PK__HRM_Def___861C39E592FAF458");

            entity.ToTable("HRM_Def_BloodGroup");

            entity.Property(e => e.BloodGroupCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.BanglaBloodGroup)
                .HasMaxLength(30)
                .HasColumnName("banglaBloodGroup");
            entity.Property(e => e.BloodGroup)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<HrmDefDepartment>(entity =>
        {
            entity.HasKey(e => e.DepartmentCode).HasName("PK__HRM_Def___6EA8896CD5B659AF");

            entity.ToTable("HRM_Def_Department");

            entity.Property(e => e.DepartmentCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.BanglaDepartment).HasMaxLength(100);
            entity.Property(e => e.BanglaShortName).HasMaxLength(100);
            entity.Property(e => e.CompanyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DepartmentName).HasMaxLength(100);
            entity.Property(e => e.DepartmentShortName).HasMaxLength(50);
            entity.Property(e => e.EmployeeId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<HrmDefDesignation>(entity =>
        {
            entity.HasKey(e => e.DesignationCode);

            entity.ToTable("HRM_Def_Designation");

            entity.Property(e => e.DesignationCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.BanglaDesignation).HasMaxLength(100);
            entity.Property(e => e.BanglaShortName).HasMaxLength(100);
            entity.Property(e => e.DesignationName).HasMaxLength(100);
            entity.Property(e => e.DesignationShortName).HasMaxLength(50);
            entity.Property(e => e.GradeCode).HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.StepNoId).HasMaxLength(50);
        });

        modelBuilder.Entity<HrmDefDivision>(entity =>
        {
            entity.HasKey(e => e.AutoId).HasName("PK__HRM_Def___385EFE4850708DC4");

            entity.ToTable("HRM_Def_Division");

            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.BranchCode).HasMaxLength(50);
            entity.Property(e => e.CompanyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DivisionCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DivisionName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.DivisionShortName).HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("datetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<HrmDefEmpType>(entity =>
        {
            entity.HasKey(e => e.EmpTypeCode);

            entity.ToTable("HRM_Def_EmpType");

            entity.Property(e => e.EmpTypeCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.EmpTypeName).HasMaxLength(100);
            entity.Property(e => e.EmpTypeShortName).HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<HrmDefEmployeeStatus>(entity =>
        {
            entity.HasKey(e => e.EmployeeStatusId);

            entity.ToTable("HRM_Def_EmployeeStatus");

            entity.Property(e => e.EmployeeStatusId).HasMaxLength(50);
            entity.Property(e => e.EmployeeStatus)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EmployeeStatusCode)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.ShortName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<HrmDefGradeType>(entity =>
        {
            entity.HasKey(e => e.GradeTypeId).HasName("PK__HRM_Def___314515D954D042E7");

            entity.ToTable("HRM_Def_GradeType");

            entity.Property(e => e.GradeTypeId)
                .HasMaxLength(50)
                .HasColumnName("GradeTypeID");
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.BanglaGradeType).HasMaxLength(350);
            entity.Property(e => e.CompanyCode).HasMaxLength(50);
            entity.Property(e => e.GradeType).HasMaxLength(100);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.ShortName).HasMaxLength(50);
        });

        modelBuilder.Entity<HrmDefMaritalStatus>(entity =>
        {
            entity.HasKey(e => e.MaritalStatusCode).HasName("PK__HRM_Def___22B5C4190FB313A5");

            entity.ToTable("HRM_Def_MaritalStatus");

            entity.Property(e => e.MaritalStatusCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.MaritalStatus)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<HrmDefNationality>(entity =>
        {
            entity.HasKey(e => e.NationalityCode).HasName("PK__HRM_Def___1E433F0CF323C852");

            entity.ToTable("HRM_Def_Nationality");

            entity.Property(e => e.NationalityCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Nationality)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HrmDefReligion>(entity =>
        {
            entity.HasKey(e => e.ReligionCode).HasName("PK_HRM_Def_Religion_1");

            entity.ToTable("HRM_Def_Religion");

            entity.Property(e => e.ReligionCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Religion)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ShortName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<HrmDefSex>(entity =>
        {
            entity.HasKey(e => e.SexCode).HasName("PK__HRM_Def___91EA025F7B3072CB");

            entity.ToTable("HRM_Def_Sex");

            entity.Property(e => e.SexCode).HasMaxLength(50);
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Sex)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<HrmEisDefDisbursementMethod>(entity =>
        {
            entity.HasKey(e => e.Tc);

            entity.ToTable("HRM_EIS_Def_DisbursementMethod");

            entity.Property(e => e.Tc)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TC");
            entity.Property(e => e.DisbursementMethod)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DisbursementMethodId)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.ShortName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<HrmEisDefEmploymentNature>(entity =>
        {
            entity.HasKey(e => e.Tc);

            entity.ToTable("HRM_EIS_Def_EmploymentNature");

            entity.Property(e => e.Tc)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("TC");
            entity.Property(e => e.EmploymentNature)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EmploymentNatureId)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("smalldatetime");
            entity.Property(e => e.ShortName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<HrmEmpDigitalSignature>(entity =>
        {
            entity.HasKey(e => e.AutoId);

            entity.ToTable("HRM_EmpDigitalSignature");

            entity.Property(e => e.AutoId).HasColumnName("autoId");
            entity.Property(e => e.DigitalSignature)
                .IsRequired()
                .HasColumnType("image");
            entity.Property(e => e.EmployeeId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.ImgType)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<HrmEmployee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__HRM_Empl__7AD04FF19978A4A8");

            entity.ToTable("HRM_Employee");

            entity.HasIndex(e => new { e.EmployeeId, e.FirstName, e.DateOfBirthOrginal, e.FatherName }, "UQ_EmployeeHRM_Employee_EmployeeId_FName_DOB_FatherName").IsUnique();

            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.BirthCertificateNo)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.BloodGroupCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.BranchCode).HasMaxLength(50);
            entity.Property(e => e.CardNo)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.CompanyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DateOfBirthCertificate).HasColumnType("datetime");
            entity.Property(e => e.DateOfBirthOrginal).HasColumnType("datetime");
            entity.Property(e => e.FatherName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.FathersOccupation).HasMaxLength(100);
            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.FirstNameBangla).HasMaxLength(200);
            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.LastNameBangla).HasMaxLength(50);
            entity.Property(e => e.Ldate)
                .HasColumnType("datetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.MaritalStatusCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.MarriageDate).HasColumnType("datetime");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.MotherName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.MothersOccupation).HasMaxLength(100);
            entity.Property(e => e.NationalIdno)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("NationalIDNO");
            entity.Property(e => e.NationalityCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.NoOfDaughters)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.NoOfSon)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.PersonalEmail)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.PlaceOfBirth).IsRequired();
            entity.Property(e => e.ReligionCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.SexCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Spouse).HasMaxLength(100);
            entity.Property(e => e.Telephone)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.TinNo).HasMaxLength(100);
            entity.Property(e => e.UserInfoEmployeeId)
                .HasMaxLength(50)
                .HasColumnName("UserInfoEmployeeID");
        });

        modelBuilder.Entity<HrmEmployeeOfficialInfo>(entity =>
        {
            entity.HasKey(e => e.AutoId).HasName("PK__HRM_Empl__385EFE486BD821FB");

            entity.ToTable("HRM_EmployeeOfficialInfo");

            entity.HasIndex(e => e.EmployeeId, "UQ_EmployeeOfficialInfo_EmployeeId").IsUnique();

            entity.Property(e => e.AutoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("autoId");
            entity.Property(e => e.AppointmentLetterDate).HasColumnType("datetime");
            entity.Property(e => e.AppointmentLetterNo)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.AttendenceId)
                .HasMaxLength(50)
                .HasColumnName("AttendenceID");
            entity.Property(e => e.BranchCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.CompanyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.CompanyCodeSession)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("CompanyCode_Session");
            entity.Property(e => e.ConfirmationRefNo).HasMaxLength(100);
            entity.Property(e => e.ConfirmeDate).HasColumnType("datetime");
            entity.Property(e => e.ContractEndDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DepartmentCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DesignationCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DisbursementMethodId)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DivisionCode).HasMaxLength(50);
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.EmpTypeCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EmployeeId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.EmployeeStatus)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EmploymentNatureId)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ExpatriateBasicSalary).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ExpatriateConveyance).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ExpatriateHouseRent).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ExpatriateMedical).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.GradeCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.GrossSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Hod)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("HOD");
            entity.Property(e => e.IsAttendanceBonusEligible).HasMaxLength(10);
            entity.Property(e => e.IsExpatriate).HasMaxLength(50);
            entity.Property(e => e.IsExtraDutyEligible).HasMaxLength(10);
            entity.Property(e => e.IsGovtHolidayEligible).HasMaxLength(50);
            entity.Property(e => e.IsLunchBilEligible).HasMaxLength(10);
            entity.Property(e => e.IsOverTimeEligible).HasMaxLength(10);
            entity.Property(e => e.IsOverTimeEligibleHoliday)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.IsOverTimeEligibleOnlyWeekend)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.IsOverTimeEligibleRegular)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.IsSanitaryEmployee)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.JoiningDate).HasColumnType("datetime");
            entity.Property(e => e.JoiningSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Ldate)
                .HasColumnType("datetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lfa)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("LFA");
            entity.Property(e => e.LineCode).HasMaxLength(50);
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.MobileAllowance).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.MobileNo)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.ModeOfPaymentInBankPercentage).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.PayId)
                .HasMaxLength(50)
                .HasColumnName("PayID");
            entity.Property(e => e.PaymentPeriodId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("PaymentPeriodID");
            entity.Property(e => e.ProbationEffectDate).HasColumnType("datetime");
            entity.Property(e => e.ProbationPeriod)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ProbationPeriodType)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.ReportingTo)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.SalaryScaleId)
                .HasMaxLength(50)
                .HasColumnName("SalaryScaleID");
            entity.Property(e => e.SectionCode).HasMaxLength(50);
            entity.Property(e => e.ShiftCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.StepNoId).HasMaxLength(50);
            entity.Property(e => e.TecnicalSkillTypeId)
                .HasMaxLength(50)
                .HasColumnName("TecnicalSkillTypeID");
            entity.Property(e => e.UserInfoEmployeeId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("UserInfoEmployeeID");
        });

        modelBuilder.Entity<HrmEmployeePhoto>(entity =>
        {
            entity.HasKey(e => e.AutoId);

            entity.ToTable("HRM_EmployeePhoto");

            entity.Property(e => e.AutoId).HasColumnName("autoId");
            entity.Property(e => e.EmployeeId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.ImgType)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Photo)
                .IsRequired()
                .HasColumnType("image");
        });

        modelBuilder.Entity<NoticeDocumentFile>(entity =>
        {
            entity.HasKey(e => e.Tc).HasName("PK__NoticeDo__3214E46882A5CBC4");

            entity.ToTable("NoticeDocumentFile");

            entity.Property(e => e.Tc)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.NoticeId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("NoticeID");
        });

        modelBuilder.Entity<SalesCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("TC");

            entity.ToTable("Sales_Customer");

            entity.HasIndex(e => e.CompanyCode, "IX_Customer_CompanyCode");

            entity.HasIndex(e => e.CustomerType, "IX_Customer_CustomerType");

            entity.HasIndex(e => e.CustomerId, "IX_Sales_Customer_CustomerID");

            entity.HasIndex(e => e.CustomerId, "IX_Sales_Customer_Id_Perf");

            entity.HasIndex(e => e.CustomerType, "IX_Sales_Customer_Type");

            entity.Property(e => e.CustomerId)
                .HasMaxLength(50)
                .HasColumnName("CustomerID");
            entity.Property(e => e.Bin)
                .HasMaxLength(50)
                .HasColumnName("BIN");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.CompanyCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.ContatPerson1).HasMaxLength(50);
            entity.Property(e => e.ContatPerson2).HasMaxLength(50);
            entity.Property(e => e.ContatPerson3).HasMaxLength(50);
            entity.Property(e => e.CountryId).HasMaxLength(50);
            entity.Property(e => e.CreditLimit)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CreditLImit");
            entity.Property(e => e.CustomerAddress).HasMaxLength(200);
            entity.Property(e => e.CustomerCode).HasMaxLength(50);
            entity.Property(e => e.CustomerCompany).HasMaxLength(50);
            entity.Property(e => e.CustomerType).HasMaxLength(50);
            entity.Property(e => e.Designation1).HasMaxLength(50);
            entity.Property(e => e.Designation2).HasMaxLength(50);
            entity.Property(e => e.Designation3).HasMaxLength(50);
            entity.Property(e => e.DevitOrCredit).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Email1).HasMaxLength(150);
            entity.Property(e => e.Email2).HasMaxLength(150);
            entity.Property(e => e.Email3).HasMaxLength(150);
            entity.Property(e => e.EmployeeId)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.Fax)
                .HasMaxLength(150)
                .HasColumnName("FAX");
            entity.Property(e => e.Ldate)
                .HasColumnType("datetime")
                .HasColumnName("LDate");
            entity.Property(e => e.Lip)
                .HasMaxLength(50)
                .HasColumnName("LIP");
            entity.Property(e => e.Lmac)
                .HasMaxLength(50)
                .HasColumnName("LMAC");
            entity.Property(e => e.Luser)
                .HasMaxLength(50)
                .HasColumnName("LUser");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OpeningDate).HasColumnType("datetime");
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Phone1)
                .HasMaxLength(50)
                .HasColumnName("phone1");
            entity.Property(e => e.Phone2)
                .HasMaxLength(50)
                .HasColumnName("phone2");
            entity.Property(e => e.Phone3)
                .HasMaxLength(50)
                .HasColumnName("phone3");
            entity.Property(e => e.SalesPersonId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SalesPersonID");
            entity.Property(e => e.ShortName).HasMaxLength(50);
            entity.Property(e => e.StateOrProvince).HasMaxLength(50);
            entity.Property(e => e.Tin).HasMaxLength(50);
            entity.Property(e => e.Url)
                .HasMaxLength(150)
                .HasColumnName("URL");
            entity.Property(e => e.VatRegNo).HasMaxLength(50);
            entity.Property(e => e.ZipCode).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
