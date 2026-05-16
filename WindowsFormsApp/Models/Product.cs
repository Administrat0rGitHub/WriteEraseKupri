namespace WindowsFormsApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Product")]
    public partial class Product
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Product()
        {
            OrderProduct = new HashSet<OrderProduct>();
        }

        [Key]
        public int IdProduct { get; set; }

        [Required]
        [StringLength(150)]
        public string Sku { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; }

        [Required]
        [StringLength(150)]
        public string UnitOfMeasurement { get; set; }

        public double Price { get; set; }

        public int MaxDiscount { get; set; }

        public int ManufacturerId { get; set; }

        public int SupplierId { get; set; }

        public int Category { get; set; }

        public int RealDiscount { get; set; }

        public int Stock { get; set; }

        [Column(TypeName = "ntext")]
        [Required]
        public string Description { get; set; }

        [StringLength(150)]
        public string Photo { get; set; }

        public virtual Categories Categories { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderProduct> OrderProduct { get; set; }

        public virtual Supplier Supplier { get; set; }

        internal bool isNew()
        {
            return IdProduct < 1;
        }
    }
}
