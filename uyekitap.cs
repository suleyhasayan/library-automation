using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kütüphaneotomasyonv2
{
    [Table("table_uyekitap")]
    public class uyekitap
    {
        [Key]
        public int uyekitap_id { get; set; }

        [Required]
        public int uye_id { get; set; }

        [Required]
        public int kitap_id { get; set; }

        [ForeignKey("uye_id")]
        public virtual uye uye { get; set; }

        [ForeignKey("kitap_id")]
        public virtual kitap kitap { get; set; }
    }
}
