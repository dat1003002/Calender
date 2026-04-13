using System;

namespace DRBRubberMaterial.Model
{
    public class MaterialHistory
    {
        public int Id { get; set; }
        public decimal? Content { get; set; }
        public string RecipeNoHangCanXuLy { get; set; }
        public string CompoundInfoHangCanXuLy { get; set; }
        public string RecipeNoHangDangSanXuat { get; set; }
        public string CompoundInfoHangDangSanXuat { get; set; }
        public string MayDangSanXuat { get; set; }
        public decimal TrongLuong { get; set; }
        public decimal TrongLuongHangNguyen { get; set; }
        public decimal TrongLuongCSTL { get; set; }
        public decimal TrongLuongThucTe { get; set; }
        public int SoLuongTamTieuChuan { get; set; }
        public int SoLuongTamCaoSuTron { get; set; }
        public int SoLuongTamCaoSuTronLai { get; set; }
        public string TrangThai { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}