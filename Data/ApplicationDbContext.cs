using CMS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace CMS.Data
{
    public partial class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TblCategory> TblCategories { get; set; }
        public virtual DbSet<TblCompanyInfo> TblCompanyInfos { get; set; }
        public virtual DbSet<TblCustomer> TblCustomers { get; set; }
        public virtual DbSet<TblCustomerLedger> TblCustomerLedgers { get; set; }
        public virtual DbSet<TblDepartment> TblDepartments { get; set; }
        public virtual DbSet<TblEmployee> TblEmployees { get; set; }
        public virtual DbSet<TblInventroyTransaction> TblInventroyTransactions { get; set; }
        public virtual DbSet<TblPayment> TblPayments { get; set; }
        public virtual DbSet<TblProduct> TblProducts { get; set; }
        public virtual DbSet<TblProductBarcode> TblProductBarcodes { get; set; }
        public virtual DbSet<TblSale> TblSales { get; set; }
        public virtual DbSet<TblSaleItem> TblSaleItems { get; set; }
        public virtual DbSet<TblShift> TblShifts { get; set; }
        public virtual DbSet<TblUnit> TblUnits { get; set; }
        public virtual DbSet<TblPermissionAction> TblPermissionAction { get; set; }
        public virtual DbSet<TblUserPermission> TblUserPermission { get; set; }
        public virtual DbSet<TblModule> TblModule { get; set; }
        public virtual DbSet<TblMenu> TblMenu { get; set; }
        public virtual DbSet<TblCompanyInfo> TblCompanyInfo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TblCompanyInfo>(entity =>
            {
                entity.HasKey(e => e.Comid);

                entity.ToTable("TBL_COMPANY_INFO");

                entity.Property(e => e.Comid).HasColumnName("COMID");
                entity.Property(e => e.ComAddress)
                    .HasMaxLength(250)
                    .HasColumnName("COM_ADDRESS");
                entity.Property(e => e.ComContact)
                    .HasMaxLength(50)
                    .HasColumnName("COM_CONTACT");
                entity.Property(e => e.ComEmail)
                    .HasMaxLength(50)
                    .HasColumnName("COM_EMAIL");
                entity.Property(e => e.ComName)
                    .HasMaxLength(50)
                    .HasColumnName("COM_NAME");
                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS");
                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasColumnName("STATUS");
            });

            modelBuilder.Entity<TblMenu>(entity =>
            {
                entity.HasKey(e => e.MenuId);

                entity.ToTable("Menus");

                entity.Property(e => e.MenuName)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Url)
                    .HasMaxLength(300);

                entity.HasOne<TblModule>()
                    .WithMany()
                    .HasForeignKey(e => e.ModuleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TblModule>(entity =>
            {
                entity.HasKey(e => e.ModuleId);

                entity.ToTable("Modules");

                entity.Property(e => e.ModuleName)
                    .HasMaxLength(100)
                    .IsRequired();
            });

            modelBuilder.Entity<TblPermissionAction>(entity =>
            {
                entity.HasKey(e => e.ActionId);

                entity.ToTable("PermissionActions");

                entity.Property(e => e.ActionName)
                    .HasMaxLength(50)
                    .IsRequired();
            });

            modelBuilder.Entity<TblUserPermission>(entity =>
            {
                entity.HasKey(e => e.UserPermissionId)
                    .HasName("PK_UserPermissions");

                entity.ToTable("UserPermissions");

                entity.Property(e => e.UserId)
                    .HasColumnType("nvarchar(50)");

                entity.Property(e => e.IsAllowed)
                    .HasDefaultValue(true);

                // 👇 NEW ADDITIONS (RELATIONS)

                entity.HasOne(x => x.Module)
                    .WithMany()
                    .HasForeignKey(x => x.ModuleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Menu)
                    .WithMany()
                    .HasForeignKey(x => x.MenuId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Action)
                    .WithMany()
                    .HasForeignKey(x => x.ActionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TblCategory>(entity =>
            {
                entity.ToTable("TBL_CATEGORY");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("NAME");
            });

            modelBuilder.Entity<TblCompanyInfo>(entity =>
            {
                entity.HasKey(e => e.Comid);

                entity.ToTable("TBL_COMPANY_INFO");

                entity.Property(e => e.Comid).HasColumnName("COMID");
                entity.Property(e => e.ComAddress)
                    .HasMaxLength(250)
                    .HasColumnName("COM_ADDRESS");
                entity.Property(e => e.ComContact)
                    .HasMaxLength(50)
                    .HasColumnName("COM_CONTACT");
                entity.Property(e => e.ComEmail)
                    .HasMaxLength(50)
                    .HasColumnName("COM_EMAIL");
                entity.Property(e => e.ComName)
                    .HasMaxLength(50)
                    .HasColumnName("COM_NAME");
                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS");
                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasColumnName("STATUS");
            });

            modelBuilder.Entity<TblCustomer>(entity =>
            {
                entity.ToTable("TBL_CUSTOMER");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATED_AT");
                entity.Property(e => e.CreditLimit)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("CREDIT_LIMIT");
                entity.Property(e => e.CurrentDue)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("CURRENT_DUE");
                entity.Property(e => e.CustomerCode)
                    .HasMaxLength(50)
                    .HasColumnName("CUSTOMER_CODE");
                entity.Property(e => e.CustomerType).HasColumnName("CUSTOMER_TYPE");
                entity.Property(e => e.EmployeeId).HasColumnName("EMPLOYEE_ID");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("NAME");
                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .HasColumnName("PHONE");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.TblCustomers)
                    .HasForeignKey(d => d.EmployeeId)
                    .HasConstraintName("FK_TBL_CUSTOMER_TBL_EMPLOYEE");
            });

            modelBuilder.Entity<TblCustomerLedger>(entity =>
            {
                entity.ToTable("TBL_CUSTOMER_LEDGER");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.BalanceAfter)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("BALANCE_AFTER");

                entity.Property(e => e.CreditAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("CREDIT_AMOUNT");

                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.DebitAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("DEBIT_AMOUNT");

                entity.Property(e => e.ReferenceId).HasColumnName("REFERENCE_ID");

                entity.Property(e => e.ReferenceType)
                    .HasMaxLength(50)
                    .HasColumnName("REFERENCE_TYPE");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.TransactionDate)
                    .HasColumnType("datetime")
                    .HasColumnName("TRANSACTION_DATE");

                entity.Property(e => e.TransactionType).HasColumnName("TRANSACTION_TYPE");

                entity.Property(e => e.UserId)
                    .HasMaxLength(450)
                    .HasColumnName("USER_ID");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.TblCustomerLedgers)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_TBL_CUSTOMER_LEDGER_TBL_CUSTOMER");

                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .HasPrincipalKey(u => u.Id)
                    .HasConstraintName("FK_TBL_CUSTOMER_LEDGER_AspNetUsers");
            });

            modelBuilder.Entity<TblDepartment>(entity =>
            {
                entity.ToTable("TBL_DEPARTMENT");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("NAME");
            });

            modelBuilder.Entity<TblEmployee>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tb");

                entity.ToTable("TBL_EMPLOYEE");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATED_AT");
                entity.Property(e => e.DepartmentId).HasColumnName("DEPARTMENT_ID");
                entity.Property(e => e.Designation)
                    .HasMaxLength(100)
                    .HasColumnName("DESIGNATION");
                entity.Property(e => e.EmployeeCode)
                    .HasMaxLength(50)
                    .HasColumnName("EMPLOYEE_CODE");
                entity.Property(e => e.FullName)
                    .HasMaxLength(100)
                    .HasColumnName("FULL_NAME");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");
                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .HasColumnName("PHONE");

                entity.HasOne(d => d.Department)
                    .WithMany(p => p.TblEmployees)
                    .HasForeignKey(d => d.DepartmentId)
                    .HasConstraintName("FK_TBL_EMPLOYEE_TBL_DEPARTMENT");
            });

            modelBuilder.Entity<TblInventroyTransaction>(entity =>
            {
                entity.ToTable("TBL_INVENTROY_TRANSACTION");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ProductId)
                    .HasColumnName("PRODUCT_ID");

                entity.Property(e => e.Quantity)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("QUANTITY");

                entity.Property(e => e.ReferenceId)
                    .HasColumnName("REFERENCE_ID");

                entity.Property(e => e.ReferenceType)
                    .HasMaxLength(50)
                    .HasColumnName("REFERENCE_TYPE");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.TransactionDate)
                    .HasColumnType("datetime")
                    .HasColumnName("TRANSACTION_DATE");

                entity.Property(e => e.TransectionType)
                    .HasColumnName("TRANSECTION_TYPE");

                entity.Property(e => e.UnitCost)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("UNIT_COST");

                entity.Property(e => e.UserId)
                    .HasMaxLength(450)
                    .HasColumnName("USER_ID");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.TblInventroyTransactions)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_TBL_INVENTROY_TRANSACTION_TBL_PRODUCT");

                entity.HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .HasPrincipalKey(u => u.Id)
                    .HasConstraintName("FK_TBL_INVENTROY_TRANSACTION_AspNetUsers");
            });

            modelBuilder.Entity<TblPayment>(entity =>
            {
                entity.ToTable("TBL_PAYMENT");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("AMOUNT");
                entity.Property(e => e.PaidAt)
                    .HasColumnType("datetime")
                    .HasColumnName("PAID_AT");
                entity.Property(e => e.PaymentMethod).HasColumnName("PAYMENT_METHOD");
                entity.Property(e => e.ReceivedByUserId).HasColumnName("RECEIVED_BY_USER_ID");
                entity.Property(e => e.ReferenceNo)
                    .HasMaxLength(100)
                    .HasColumnName("REFERENCE_NO");
                entity.Property(e => e.SaleId).HasColumnName("SALE_ID");

                entity.HasOne(d => d.Sale)
                    .WithMany(p => p.TblPayments)
                    .HasForeignKey(d => d.SaleId)
                    .HasConstraintName("FK_TBL_PAYMENT_TBL_SALE");
            });

            modelBuilder.Entity<TblProduct>(entity =>
            {
                entity.ToTable("TBL_PRODUCT");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");
                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATED_AT");
                entity.Property(e => e.HasBarcode).HasColumnName("HAS_BARCODE");
                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");
                entity.Property(e => e.Name)
                    .HasMaxLength(150)
                    .HasColumnName("NAME");
                entity.Property(e => e.Sku)
                    .HasMaxLength(50)
                    .HasColumnName("SKU");
                entity.Property(e => e.TrackStock).HasColumnName("TRACK_STOCK");
                entity.Property(e => e.UnitId).HasColumnName("UNIT_ID");
                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("UNIT_PRICE");
            });


            modelBuilder.Entity<TblProductBarcode>(entity =>
            {
                entity.ToTable("TBL_PRODUCT_BARCODE");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Barcode)
                    .HasMaxLength(100)
                    .HasColumnName("BARCODE");
                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATED_AT");
                entity.Property(e => e.IsPrimary).HasColumnName("IS_PRIMARY");
                entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.TblProductBarcodes)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_TBL_PRODUCT_BARCODE_TBL_PRODUCT");
            });

            modelBuilder.Entity<TblPayment>(entity =>
            {
                entity.ToTable("TBL_PAYMENT");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("AMOUNT");
                entity.Property(e => e.PaidAt)
                    .HasColumnType("datetime")
                    .HasColumnName("PAID_AT");
                entity.Property(e => e.PaymentMethod).HasColumnName("PAYMENT_METHOD");
                entity.Property(e => e.ReceivedByUserId)
                    .HasMaxLength(450)
                    .HasColumnName("RECEIVED_BY_USER_ID");
                entity.Property(e => e.ReferenceNo)
                    .HasMaxLength(100)
                    .HasColumnName("REFERENCE_NO");
                entity.Property(e => e.SaleId).HasColumnName("SALE_ID");

                entity.HasOne(d => d.Sale).WithMany(p => p.TblPayments)
                    .HasForeignKey(d => d.SaleId)
                    .HasConstraintName("FK_TBL_PAYMENT_TBL_SALE");
            });

            modelBuilder.Entity<TblSale>(entity =>
            {
                entity.ToTable("TBL_SALE");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.CashierId)
                    .HasMaxLength(450)
                    .HasColumnName("CASHIER_ID");
                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMER_ID");
                entity.Property(e => e.DiscountAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("DISCOUNT_AMOUNT");
                entity.Property(e => e.DueAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("DUE_AMOUNT");
                entity.Property(e => e.InvoiceNo)
                    .HasMaxLength(50)
                    .HasColumnName("INVOICE_NO");
                entity.Property(e => e.PaidAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("PAID_AMOUNT");
                entity.Property(e => e.PaymentStatus).HasColumnName("PAYMENT_STATUS");
                entity.Property(e => e.Remarks)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS");
                entity.Property(e => e.SaleDate)
                    .HasColumnType("datetime")
                    .HasColumnName("SALE_DATE");
                entity.Property(e => e.ShiftId).HasColumnName("SHIFT_ID");
                entity.Property(e => e.SubTotal)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("SUB_TOTAL");
                entity.Property(e => e.TotalAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("TOTAL_AMOUNT");
            });

            modelBuilder.Entity<TblSaleItem>(entity =>
            {
                entity.ToTable("TBL_SALE_ITEM");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.BarcodeScaned)
                    .HasMaxLength(100)
                    .HasColumnName("BARCODE_SCANED");
                entity.Property(e => e.DiscountAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("DISCOUNT_AMOUNT");
                entity.Property(e => e.LineTotal)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("LINE_TOTAL");
                entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");
                entity.Property(e => e.Quantity)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("QUANTITY");
                entity.Property(e => e.Remarks)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS");
                entity.Property(e => e.SaleId).HasColumnName("SALE_ID");
                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("UNIT_PRICE");

                entity.HasOne(d => d.Product).WithMany(p => p.TblSaleItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_TBL_SALE_ITEM_TBL_PRODUCT");
            });

            modelBuilder.Entity<TblShift>(entity =>
            {
                entity.ToTable("TBL_SHIFT");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.CashierId).HasColumnName("CASHIER_ID");
                entity.Property(e => e.ClosedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("CLOSED_AT");
                entity.Property(e => e.ClosingCash)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("CLOSING_CASH");
                entity.Property(e => e.ExpectedCash)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("EXPECTED_CASH");
                entity.Property(e => e.OpenedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("OPENED_AT");
                entity.Property(e => e.OpeningCash)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("OPENING_CASH");
                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Cashier)
                    .WithMany(p => p.InverseCashier)
                    .HasForeignKey(d => d.CashierId)
                    .HasConstraintName("FK_TBL_SHIFT_TBL_USER");
            });

            modelBuilder.Entity<TblUnit>(entity =>
            {
                entity.ToTable("TBL_UNIT");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME");
                entity.Property(e => e.Symbol)
                    .HasMaxLength(10)
                    .HasColumnName("SYMBOL");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}