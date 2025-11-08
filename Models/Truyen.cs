using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace DoAnWeb.Models
{
    public class Truyen
    {
        [Key]
        public string MaTruyen { get; set; }
        public string TenTruyen { get; set; }
        public string MaTL { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string imgUrl { get; set; }

        // Liên kết với TheLoai
        public virtual TheLoai TheLoai { get; set; }
    }
}