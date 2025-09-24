using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageProcessingAbac
{
    public partial class HistogramForm : Form
    {
        private readonly int[] redValues;
        private readonly int[] greenValues;
        private readonly int[] blueValues;

        public HistogramForm(int[] red, int[] green, int[] blue)
        {
            InitializeComponent();
            this.redValues = red;
            this.greenValues = green;
            this.blueValues = blue;
        }
        
        private void HistogramForm_Load(object sender, EventArgs e)
        {
            DrawHistogram();
        }

        private void DrawHistogram()
        {
            Bitmap histBitmap = new Bitmap(picHistogram.Width, picHistogram.Height);

            using (Graphics g = Graphics.FromImage(histBitmap))
            {
                g.Clear(Color.White);
         
                int maxHistValue = 0;
                for (int i = 0; i < 256; i++)
                {
                    if (redValues[i] > maxHistValue) maxHistValue = redValues[i];
                    if (greenValues[i] > maxHistValue) maxHistValue = greenValues[i];
                    if (blueValues[i] > maxHistValue) maxHistValue = blueValues[i];
                }

                float scaleFactor = (float)(picHistogram.Height - 10) / maxHistValue; 

                Pen redPen = new Pen(Color.FromArgb(128, 255, 0, 0));
                Pen greenPen = new Pen(Color.FromArgb(128, 0, 255, 0));
                Pen bluePen = new Pen(Color.FromArgb(128, 0, 0, 255));

                for (int i = 0; i < 256; i++)
                {
                    int redHeight = (int)(redValues[i] * scaleFactor);
                    int greenHeight = (int)(greenValues[i] * scaleFactor);
                    int blueHeight = (int)(blueValues[i] * scaleFactor);

                    g.DrawLine(redPen, i, picHistogram.Height, i, picHistogram.Height - redHeight);
                    g.DrawLine(greenPen, i, picHistogram.Height, i, picHistogram.Height - greenHeight);
                    g.DrawLine(bluePen, i, picHistogram.Height, i, picHistogram.Height - blueHeight);
                }

                redPen.Dispose();
                greenPen.Dispose();
                bluePen.Dispose();
            }

            picHistogram.Image = histBitmap;
        }
    }
}
