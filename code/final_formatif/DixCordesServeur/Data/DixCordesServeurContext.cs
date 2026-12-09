using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DixCordesServeur.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace DixCordesServeur.Data
{
    public class DixCordesServeurContext : IdentityDbContext<User>
    {
        public DixCordesServeurContext (DbContextOptions<DixCordesServeurContext> options) : base(options){}

        public DbSet<Channel> Channels { get; set; } = default!;
        public DbSet<Message> Messages { get; set; } = default!;
        public DbSet<Reaction> Reactions { get; set; } = default!;
    }
}
