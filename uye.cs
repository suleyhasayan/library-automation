using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kütüphaneotomasyonv2
{
    [Table("table_uye")]
    public class uye
    {
        [Key]
        public int uye_id { get; set; }

        [Required, MaxLength(50)]
        public string uye_ad { get; set; }

        [Required, MaxLength(50)]
        public string uye_soyad { get; set; }

        [Required, MaxLength(15)]
        public string uye_telefon { get; set; }

        public virtual ICollection<uyekitap> uyekitaps { get; set; }
    }
}
