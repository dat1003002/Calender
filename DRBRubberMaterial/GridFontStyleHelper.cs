using System;
using System.Drawing;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;

namespace DRBRubberMaterial
{
    public static class GridFontStyleHelper
    {
        public static void ApplyHeader(this GridView gv)
        {
            var h = gv.Appearance.HeaderPanel;

            h.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            h.ForeColor = Color.Black;
            h.TextOptions.HAlignment = HorzAlignment.Center;
            h.Options.UseFont = true;
            h.Options.UseForeColor = true;
            h.Options.UseTextOptions = true;
            gv.RefreshData();
        }
    }
}