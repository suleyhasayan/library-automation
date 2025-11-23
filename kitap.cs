using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kütüphaneotomasyonv2
{
    [Table("table_kitap")]
    public class kitap
    {
        [Key]
        public int kitap_id { get; set; }

        [Column("kitap_isim")]
        [Required, MaxLength(50)]
        public string kitap_adi { get; set; }

        [Column("kitap_alma_tarih")]
        [Required]
        public DateTime kitap_alma_tarih { get; set; }

        public virtual ICollection<uyekitap> uyekitaps { get; set; }
    }
}
