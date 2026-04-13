using System;
using System.ComponentModel.DataAnnotations;

namespace DRBRubberMaterial.Model
{
    public class Material
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string MaterialNo { get; set; }

        [Required]
        [StringLength(50)]
        public string RecipeNo { get; set; }

        [StringLength(250)]
        public string CompoundInfo { get; set; }

        public string Percent1 { get; set; }
        public decimal? Content1 { get; set; }

        public string Percent2 { get; set; }
        public decimal? Content2 { get; set; }

        public string Percent3 { get; set; }
        public decimal? Content3 { get; set; }

        public string Percent4 { get; set; }
        public decimal? Content4 { get; set; }

        public string Percent5 { get; set; }
        public decimal? Content5 { get; set; }

        public virtual MaterialWeight Weight { get; set; }
    }
}