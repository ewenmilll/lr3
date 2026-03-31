namespace WindowsFormsApp3.FolderForModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Table_Motorbike
    {
        public int ID { get; set; }

        [StringLength(100)]
        public string Model { get; set; }

        [StringLength(100)]
        public string Brand { get; set; }

        public int? Price { get; set; }

        public int? Horsepower { get; set; }

        public int? Mileage { get; set; }

        [StringLength(50)]
        public string Picture { get; set; }
    }
}
