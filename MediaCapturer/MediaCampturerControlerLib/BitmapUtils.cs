using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaCampturerControlerLib
{
    public class BitmapUtils
    {
        public static Bitmap EscalarImagen(Bitmap originalImage, int height, int width)
        {
            var brush = new SolidBrush(Color.Black);
            float scale = Math.Min(width / originalImage.Width, height / originalImage.Height);

            var bmp = new Bitmap((int)width, (int)height);
            var graph = Graphics.FromImage(bmp);

            var scaleWidth = (int)(originalImage.Width * scale);
            var scaleHeight = (int)(originalImage.Height * scale);

            graph.FillRectangle(brush, new RectangleF(0, 0, width, height));
            graph.DrawImage(originalImage, ((int)width - scaleWidth) / 2, ((int)height - scaleHeight) / 2, scaleWidth, scaleHeight);

            return bmp;

        }
    }
}
