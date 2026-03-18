using System;
using System.Collections.Generic;
using System.Text;
using CustomerCareProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCareProject.Data
{
    public class CustomerCareContext : DbContext
    {
        public CustomerCareContext()
        {
        }
        public CustomerCareContext(DbContextOptions<CustomerCareContext> options) :
            base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        
            //base.OnConfiguring(optionsBuilder);
            =>optionsBuilder.UseSqlServer(@"Server=.\sqlexpress;Initial Catalog=CustomerCare;
Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        


        // Identity & User
        public DbSet<UserModel> Users { get; set; }

        // Customer & Account
        public DbSet<CustomerModel> Customers { get; set; }
        public DbSet<ServiceAccountModel> ServiceAccounts { get; set; }
        public DbSet<PremiseModel> Premises { get; set; }

        // Service Module
        public DbSet<ServiceRequestModel> ServiceRequests { get; set; }
        public DbSet<ServiceOrderModel> ServiceOrders { get; set; }

        // Billing Module
        public DbSet<BillingCycleModel> BillingCycles { get; set; }
        public DbSet<BillModel> Bills { get; set; }
        public DbSet<AdjustmentModel> Adjustments { get; set; }

        // Complaints
        public DbSet<ComplaintModel> Complaints { get; set; }

        // Reports
        public DbSet<CustomerReportModel> CustomerReports { get; set; }

        // Notifications
        public DbSet<NotificationModel> Notifications { get; set; }
    }
}
