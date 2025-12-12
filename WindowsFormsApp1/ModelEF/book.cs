namespace WindowsFormsApp1.ModelEF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("book")]
    public partial class book
    {
        [Key]
        [StringLength(25)]
        public string ISBN { get; set; }

        [Required]
        [StringLength(100)]
        public string name { get; set; }

        public long kautor { get; set; }

        public int? year { get; set; }

        public int? kizd { get; set; }

        public long kgenre { get; set; }

        public int st { get; set; }

        [Required]
        [StringLength(2)]
        public string lang { get; set; }

        [Required]
        [StringLength(1000)]
        public string annot { get; set; }

        [StringLength(300)]
        public string dop { get; set; }

        public long INV { get; set; }

        public virtual autor autor { get; set; }

        public virtual ex ex { get; set; }

        public virtual genre genre { get; set; }

        public virtual izd izd { get; set; }
    }
}
