using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Reflection;

namespace DoAnWeb.Models
{
    public class DSTruyen: DbContext
    {
        public DSTruyen() : base("QLTruyen") { }
        public DbSet<TheLoai> TheLoais {  get; set; }
        public DbSet<Truyen> Truyens { get; set; }
    }
}