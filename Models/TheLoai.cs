using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace DoAnWeb.Models
{
    
    public class TheLoai
    {
        [Key]
        public string MaTL { get; set; }
        public string TenTL { get; set; }
        public string MoTa { get; set; }

        // Quan hệ 1-nhiều
        public virtual ICollection<Truyen> Truyens { get; set; }
    }
}