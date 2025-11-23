using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;


namespace kütüphaneotomasyonv2
{
    class uyeDBcontext : DbContext

    {
        public uyeDBcontext() : base("name=uyeDBcontext")
        {

        }

        public DbSet<uye> uyes { get; set; }
        public DbSet<kitap> kitaps { get; set; }
        public DbSet<uyekitap> uyekitaps { get; set; }



    }
}
