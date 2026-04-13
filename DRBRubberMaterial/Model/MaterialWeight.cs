using System;
using System.ComponentModel.DataAnnotations;

namespace DRBRubberMaterial.Model
{
    public class MaterialWeight
    {
        public int Id { get; set; }

        [Required]
        public int MaterialId { get; set; }

        [Required]
        [StringLength(20)]
        public string MaterialNo { get; set; }

        [Required]
        [StringLength(50)]
        public string RecipeNo { get; set; }
        public decimal? WeightMachine1 { get; set; }
        public decimal? WeightMachine2 { get; set; }
        public decimal? WeightPerSheet { get; set; }
        public decimal? WeightRemixPerSheet { get; set; }
        public virtual Material Material { get; set; }
    }
}