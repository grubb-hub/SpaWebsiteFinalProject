using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebSpa.Models;

namespace WebSpa.Data
{
    public class WebSpaContext : DbContext
    {
        public WebSpaContext (DbContextOptions<WebSpaContext> options)
            : base(options)
        {
        }

        public DbSet<WebSpa.Models.Service> Service { get; set; } = default!;

        public DbSet<Appointment> Appointments { get; set; }
    }
}
