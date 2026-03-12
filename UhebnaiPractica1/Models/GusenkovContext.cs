using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UhebnaiPractica1.Models;

public partial class GusenkovContext : DbContext
{
    public GusenkovContext()
    {
    }

    public GusenkovContext(DbContextOptions<GusenkovContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<CriticalThresholdTemplate> CriticalThresholdTemplates { get; set; }

    public virtual DbSet<IssuesFound> IssuesFounds { get; set; }

    public virtual DbSet<MachinePaymentType> MachinePaymentTypes { get; set; }

    public virtual DbSet<Maintenance> Maintenances { get; set; }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<NotificationTemplate> NotificationTemplates { get; set; }

    public virtual DbSet<Operator> Operators { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<PaymentType> PaymentTypes { get; set; }

    public virtual DbSet<Place> Places { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<ServicePriority> ServicePriorities { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Timezone> Timezones { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VendingMachine> VendingMachines { get; set; }

    public virtual DbSet<WorkMode> WorkModes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host = ngknn.ru; Port = 5442; Database = Gusenkov; Username = 21P; Password = 123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("C");

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("company_pkey");

            entity.ToTable("company", "vinding");

            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<CriticalThresholdTemplate>(entity =>
        {
            entity.HasKey(e => e.CriticalThresholdTemplateId).HasName("critical_threshold_template_pkey");

            entity.ToTable("critical_threshold_template", "vinding");

            entity.Property(e => e.CriticalThresholdTemplateId).HasColumnName("critical_threshold_template_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<IssuesFound>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issues_found_pkey");

            entity.ToTable("issues_found", "vinding");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        modelBuilder.Entity<MachinePaymentType>(entity =>
        {
            entity.HasKey(e => e.MachinePaymentTypeId).HasName("machine_payment_type_pkey");

            entity.ToTable("machine_payment_type", "vinding");

            entity.HasIndex(e => new { e.VendingMachineId, e.PaymentTypeId }, "machine_payment_type_vending_machine_id_payment_type_id_key").IsUnique();

            entity.Property(e => e.MachinePaymentTypeId).HasColumnName("machine_payment_type_id");
            entity.Property(e => e.PaymentTypeId).HasColumnName("payment_type_id");
            entity.Property(e => e.VendingMachineId)
                .HasMaxLength(150)
                .HasColumnName("vending_machine_id");

            entity.HasOne(d => d.PaymentType).WithMany(p => p.MachinePaymentTypes)
                .HasForeignKey(d => d.PaymentTypeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("machine_payment_type_payment_type_id_fkey");

            entity.HasOne(d => d.VendingMachine).WithMany(p => p.MachinePaymentTypes)
                .HasForeignKey(d => d.VendingMachineId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("machine_payment_type_vending_machine_id_fkey");
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.HasKey(e => e.MaintenanceId).HasName("maintenance_pkey");

            entity.ToTable("maintenance", "vinding");

            entity.Property(e => e.MaintenanceId).HasColumnName("maintenance_id");
            entity.Property(e => e.IssuesFoundId).HasColumnName("issues_found_id");
            entity.Property(e => e.MaintenanceDate).HasColumnName("maintenance_date");
            entity.Property(e => e.UserId)
                .HasMaxLength(150)
                .HasColumnName("user_id");
            entity.Property(e => e.VendingMachineId)
                .HasMaxLength(150)
                .HasColumnName("vending_machine_id");
            entity.Property(e => e.WorkDescription).HasColumnName("work_description");

            entity.HasOne(d => d.IssuesFound).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.IssuesFoundId)
                .HasConstraintName("maintenance_issues_found_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("maintenance_user_id_fkey");

            entity.HasOne(d => d.VendingMachine).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.VendingMachineId)
                .HasConstraintName("maintenance_vending_machine_id_fkey");
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("model_pkey");

            entity.ToTable("model", "vinding");

            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.HasKey(e => e.NotificationTemplateId).HasName("notification_template_pkey");

            entity.ToTable("notification_template", "vinding");

            entity.Property(e => e.NotificationTemplateId).HasColumnName("notification_template_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Operator>(entity =>
        {
            entity.HasKey(e => e.OperatorId).HasName("operators_pkey");

            entity.ToTable("operators", "vinding");

            entity.Property(e => e.OperatorId).HasColumnName("operator_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.PaymentMethodId).HasName("payment_method_pkey");

            entity.ToTable("payment_method", "vinding");

            entity.Property(e => e.PaymentMethodId).HasColumnName("payment_method_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PaymentType>(entity =>
        {
            entity.HasKey(e => e.PaymentTypeId).HasName("payment_type_pkey");

            entity.ToTable("payment_type", "vinding");

            entity.HasIndex(e => e.Name, "payment_type_name_key").IsUnique();

            entity.Property(e => e.PaymentTypeId).HasColumnName("payment_type_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.HasKey(e => e.PlaceId).HasName("place_pkey");

            entity.ToTable("place", "vinding");

            entity.Property(e => e.PlaceId).HasColumnName("place_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("product_pkey");

            entity.ToTable("product", "vinding");

            entity.Property(e => e.ProductId)
                .HasMaxLength(150)
                .HasColumnName("product_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.MinStock).HasColumnName("min_stock");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.QuantityAvailable).HasColumnName("quantity_available");
            entity.Property(e => e.SalesTrend).HasColumnName("sales_trend");
            entity.Property(e => e.VendingMachineId)
                .HasMaxLength(150)
                .HasColumnName("vending_machine_id");

            entity.HasOne(d => d.VendingMachine).WithMany(p => p.Products)
                .HasForeignKey(d => d.VendingMachineId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_product_machine");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("role_pkey");

            entity.ToTable("role", "vinding");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SalesId).HasName("sales_pkey");

            entity.ToTable("sales", "vinding");

            entity.Property(e => e.SalesId).HasColumnName("sales_id");
            entity.Property(e => e.MachineId)
                .HasMaxLength(150)
                .HasColumnName("machine_id");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
            entity.Property(e => e.ProductId)
                .HasMaxLength(150)
                .HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Timestamps)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("timestamps");
            entity.Property(e => e.TotalPrice)
                .HasPrecision(10, 2)
                .HasColumnName("total_price");

            entity.HasOne(d => d.Machine).WithMany(p => p.Sales)
                .HasForeignKey(d => d.MachineId)
                .HasConstraintName("sales_machine_id_fkey");

            entity.HasOne(d => d.PaymentMethodNavigation).WithMany(p => p.Sales)
                .HasForeignKey(d => d.PaymentMethod)
                .HasConstraintName("sales_payment_method_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.Sales)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("sales_product_id_fkey");
        });

        modelBuilder.Entity<ServicePriority>(entity =>
        {
            entity.HasKey(e => e.ServicePriorityId).HasName("service_priority_pkey");

            entity.ToTable("service_priority", "vinding");

            entity.Property(e => e.ServicePriorityId).HasColumnName("service_priority_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("status_pkey");

            entity.ToTable("status", "vinding");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Timezone>(entity =>
        {
            entity.HasKey(e => e.TimezoneId).HasName("timezone_pkey");

            entity.ToTable("timezone", "vinding");

            entity.Property(e => e.TimezoneId).HasColumnName("timezone_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UsersId).HasName("users_pkey");

            entity.ToTable("users", "vinding");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.UsersId)
                .HasMaxLength(150)
                .HasColumnName("users_id");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.IsEngineer).HasColumnName("is_engineer");
            entity.Property(e => e.IsManager).HasColumnName("is_manager");
            entity.Property(e => e.IsOperator).HasColumnName("is_operator");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(150)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .HasColumnName("phone");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_role_id_fkey");
        });

        modelBuilder.Entity<VendingMachine>(entity =>
        {
            entity.HasKey(e => e.VendingMachinesId).HasName("vending_machines_pkey");

            entity.ToTable("vending_machines", "vinding");

            entity.Property(e => e.VendingMachinesId)
                .HasMaxLength(150)
                .HasColumnName("vending_machines_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.Coordinates)
                .HasMaxLength(100)
                .HasColumnName("coordinates");
            entity.Property(e => e.CriticalThresholdTemplateId).HasColumnName("critical_threshold_template_id");
            entity.Property(e => e.EngineerId)
                .HasMaxLength(150)
                .HasColumnName("engineer_id");
            entity.Property(e => e.InstallDate).HasColumnName("install_date");
            entity.Property(e => e.KitOnlineId)
                .HasMaxLength(100)
                .HasColumnName("kit_online_id");
            entity.Property(e => e.LastMaintenanceDate).HasColumnName("last_maintenance_date");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .HasColumnName("location");
            entity.Property(e => e.ManagerId)
                .HasMaxLength(150)
                .HasColumnName("manager_id");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Notes)
                .HasMaxLength(100)
                .HasColumnName("notes");
            entity.Property(e => e.NotificationTemplateId).HasColumnName("notification_template_id");
            entity.Property(e => e.OperatorsId).HasColumnName("operators_id");
            entity.Property(e => e.PlaceId).HasColumnName("place_id");
            entity.Property(e => e.RfidCashCollection)
                .HasMaxLength(100)
                .HasColumnName("rfid_cash_collection");
            entity.Property(e => e.RfidLoading)
                .HasMaxLength(100)
                .HasColumnName("rfid_loading");
            entity.Property(e => e.RfidService)
                .HasMaxLength(100)
                .HasColumnName("rfid_service");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100)
                .HasColumnName("serial_number");
            entity.Property(e => e.ServicePriorityId).HasColumnName("service_priority_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.TechnicianId)
                .HasMaxLength(150)
                .HasColumnName("technician_id");
            entity.Property(e => e.TimezoneId).HasColumnName("timezone_id");
            entity.Property(e => e.TotalIncome)
                .HasPrecision(12, 2)
                .HasColumnName("total_income");
            entity.Property(e => e.UserId)
                .HasMaxLength(150)
                .HasColumnName("user_id");
            entity.Property(e => e.WorkModeId).HasColumnName("work_mode_id");
            entity.Property(e => e.WorkingHours)
                .HasMaxLength(100)
                .HasColumnName("working_hours");

            entity.HasOne(d => d.Company).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("vending_machines_company_id_fkey");

            entity.HasOne(d => d.CriticalThresholdTemplate).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.CriticalThresholdTemplateId)
                .HasConstraintName("vending_machines_critical_threshold_template_id_fkey");

            entity.HasOne(d => d.Engineer).WithMany(p => p.VendingMachineEngineers)
                .HasForeignKey(d => d.EngineerId)
                .HasConstraintName("vending_machines_engineer_id_fkey");

            entity.HasOne(d => d.Manager).WithMany(p => p.VendingMachineManagers)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("vending_machines_manager_id_fkey");

            entity.HasOne(d => d.Model).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.ModelId)
                .HasConstraintName("vending_machines_model_id_fkey");

            entity.HasOne(d => d.NotificationTemplate).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.NotificationTemplateId)
                .HasConstraintName("vending_machines_notification_template_id_fkey");

            entity.HasOne(d => d.Operators).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.OperatorsId)
                .HasConstraintName("vending_machines_operators_id_fkey");

            entity.HasOne(d => d.Place).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.PlaceId)
                .HasConstraintName("vending_machines_place_id_fkey");

            entity.HasOne(d => d.ServicePriority).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.ServicePriorityId)
                .HasConstraintName("vending_machines_service_priority_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("vending_machines_status_id_fkey");

            entity.HasOne(d => d.Technician).WithMany(p => p.VendingMachineTechnicians)
                .HasForeignKey(d => d.TechnicianId)
                .HasConstraintName("vending_machines_technician_id_fkey");

            entity.HasOne(d => d.Timezone).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.TimezoneId)
                .HasConstraintName("vending_machines_timezone_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.VendingMachineUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("vending_machines_user_id_fkey");

            entity.HasOne(d => d.WorkMode).WithMany(p => p.VendingMachines)
                .HasForeignKey(d => d.WorkModeId)
                .HasConstraintName("vending_machines_work_mode_id_fkey");
        });

        modelBuilder.Entity<WorkMode>(entity =>
        {
            entity.HasKey(e => e.WorkModeId).HasName("work_mode_pkey");

            entity.ToTable("work_mode", "vinding");

            entity.Property(e => e.WorkModeId).HasColumnName("work_mode_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
