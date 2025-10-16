using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Comapny.Dal
{
    public class CNRContext:DbContext
    {
        public CNRContext()
        {

        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CNRContext>().ToTable("CNR");
        }
        public DbSet<CNRContext> cnrContexts { get; set; }

    }
}