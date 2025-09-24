using AForge.Video;
using AForge.Video.DirectShow;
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
    public partial class Form1 : Form
    {
        
        private Bitmap originalBitmap = null;
        private Bitmap processedBitmap = null;

        private Bitmap foregroundBitmap = null;
        private Bitmap backgroundBitmap = null;

        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;

        public Form1()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count > 0)
            {
                foreach (FilterInfo device in videoDevices)
                {
                    cmbWebcams.Items.Add(device.Name);
                }
                cmbWebcams.SelectedIndex = 0;
            }

            cmbEffects.Items.Add("Basic Copy");
            cmbEffects.Items.Add("Greyscale");
            cmbEffects.Items.Add("Color Inversion");
            cmbEffects.Items.Add("Sepia");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files(*.png; *.jpg; *.jpeg; *.gif; *.bmp)|*.png; *.jpg; *.jpeg; *.gif; *.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                originalBitmap = new Bitmap(openFileDialog1.FileName);
                picOriginal.Image = originalBitmap;

                processedBitmap = null;
                picProcessed.Image = null;
                cmbEffects.SelectedIndex = -1;
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bitmap imageToSave = null;

            if (tabControl1.SelectedTab == tabPage1)
            {
                imageToSave = processedBitmap ?? originalBitmap;
            }
            else if (tabControl1.SelectedTab == tabPage2) 
            {
                if (picResult.Image != null)
                {
                    imageToSave = new Bitmap(picResult.Image);
                }
            }

            if (imageToSave == null)
            {
                MessageBox.Show("There is no image on the current tab to save.", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            saveFileDialog1.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp|GIF Image|*.gif";
            saveFileDialog1.Title = "Save Processed Image";
            saveFileDialog1.FileName = "processed_image.png"; 

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                imageToSave.Save(saveFileDialog1.FileName);
            }
        }

        private void cmbEffects_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (originalBitmap == null || cmbEffects.SelectedItem == null)
            {
                return;
            }

            string selectedEffect = cmbEffects.SelectedItem.ToString();

            switch (selectedEffect)
            {
                case "Basic Copy": 
                    processedBitmap = new Bitmap(originalBitmap);
                    break;
                case "Greyscale":
                    processedBitmap = ApplyGreyscale(originalBitmap);
                    break;
                case "Color Inversion":
                    processedBitmap = ApplyInvert(originalBitmap);
                    break;
                case "Sepia":
                    processedBitmap = ApplySepia(originalBitmap);
                    break;
            }

            picProcessed.Image = processedBitmap;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (processedBitmap == null)
            {
                MessageBox.Show("No effect has been previewed to apply.");
                return;
            }

            originalBitmap = new Bitmap(processedBitmap);
            picOriginal.Image = originalBitmap;

            processedBitmap = null;
            picProcessed.Image = null;
            cmbEffects.SelectedIndex = -1; 
        }


        private Bitmap ApplyGreyscale(Bitmap source)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);
            for (int x = 0; x < source.Width; x++)
            {
                for (int y = 0; y < source.Height; y++)
                {
                    Color pixel = source.GetPixel(x, y);
                    int grey = (pixel.R + pixel.G + pixel.B) / 3;
                    result.SetPixel(x, y, Color.FromArgb(grey, grey, grey));
                }
            }
            return result;
        }

        private Bitmap ApplyInvert(Bitmap source)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);
            for (int x = 0; x < source.Width; x++)
            {
                for (int y = 0; y < source.Height; y++)
                {
                    Color pixel = source.GetPixel(x, y);
                    result.SetPixel(x, y, Color.FromArgb(255 - pixel.R, 255 - pixel.G, 255 - pixel.B));
                }
            }
            return result;
        }

        private Bitmap ApplySepia(Bitmap source)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);
            for (int x = 0; x < source.Width; x++)
            {
                for (int y = 0; y < source.Height; y++)
                {
                    Color pixel = source.GetPixel(x, y);
                    int r = pixel.R;
                    int g = pixel.G;
                    int b = pixel.B;

                    int tr = (int)(0.393 * r + 0.769 * g + 0.189 * b);
                    int tg = (int)(0.349 * r + 0.686 * g + 0.168 * b);
                    int tb = (int)(0.272 * r + 0.534 * g + 0.131 * b);

                    if (tr > 255) tr = 255;
                    if (tg > 255) tg = 255;
                    if (tb > 255) tb = 255;

                    result.SetPixel(x, y, Color.FromArgb(tr, tg, tb));
                }
            }
            return result;
        }

        private void btnHistogram_Click(object sender, EventArgs e)
        {
            Bitmap bitmapToAnalyze = processedBitmap ?? originalBitmap;

            if (bitmapToAnalyze == null)
            {
                MessageBox.Show("Please load an image first.");
                return;
            }

            int[] redHistogram = new int[256];
            int[] greenHistogram = new int[256];
            int[] blueHistogram = new int[256];

            for (int x = 0; x < bitmapToAnalyze.Width; x++)
            {
                for (int y = 0; y < bitmapToAnalyze.Height; y++)
                {
                    Color pixel = bitmapToAnalyze.GetPixel(x, y);
                    redHistogram[pixel.R]++;
                    greenHistogram[pixel.G]++;
                    blueHistogram[pixel.B]++;
                }
            }

            HistogramForm histogramForm = new HistogramForm(redHistogram, greenHistogram, blueHistogram);
            histogramForm.ShowDialog();
        }

        private void btnLoadForeground_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files(*.png; *.jpg; *.jpeg; *.gif; *.bmp)|*.png; *.jpg; *.jpeg; *.gif; *.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                foregroundBitmap = new Bitmap(openFileDialog1.FileName);
                picForeground.Image = foregroundBitmap;
            }
        }

        private void btnLoadBackground_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files(*.png; *.jpg; *.jpeg; *.gif; *.bmp)|*.png; *.jpg; *.jpeg; *.gif; *.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                backgroundBitmap = new Bitmap(openFileDialog1.FileName);
                picBackground.Image = backgroundBitmap;
            }
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (foregroundBitmap == null || backgroundBitmap == null)
            {
                MessageBox.Show("Please load both a foreground and a background image.");
                return;
            }

            Bitmap result = ProcessSubtraction(foregroundBitmap, backgroundBitmap);
            if (result != null)
            {
                picResult.Image = result;
            }
        }

        private Bitmap ProcessSubtraction(Bitmap imageB_foreground, Bitmap imageA_background)
        {
            Bitmap resizedBackground = new Bitmap(imageA_background, imageB_foreground.Size);
            Bitmap resultImage = new Bitmap(imageB_foreground.Width, imageB_foreground.Height);

            Color greenKey = Color.FromArgb(0, 255, 0);
            int greyGreen = (greenKey.R + greenKey.G + greenKey.B) / 3;
            int threshold = 50;

            for (int x = 0; x < imageB_foreground.Width; x++)
            {
                for (int y = 0; y < imageB_foreground.Height; y++)
                {
                    Color pixel = imageB_foreground.GetPixel(x, y);
                    Color backPixel = resizedBackground.GetPixel(x, y);

                    int grey = (pixel.R + pixel.G + pixel.B) / 3;
                    int subtractValue = Math.Abs(grey - greyGreen);

                    if (pixel.G > pixel.R && pixel.G > pixel.B && subtractValue < threshold)
                    {
                        resultImage.SetPixel(x, y, backPixel);
                    }
                    else
                    {
                        resultImage.SetPixel(x, y, pixel);
                    }
                }
            }
            return resultImage;
        }

        private void btnStartWebcam_Click(object sender, EventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning) return;

            videoSource = new VideoCaptureDevice(videoDevices[cmbWebcams.SelectedIndex].MonikerString);
            videoSource.NewFrame += videoSource_NewFrame;
            videoSource.Start();
        }

        private void videoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();
            picForeground.Image = frame;

            if (picBackground.Image != null)
            {
                Bitmap currentBackground = new Bitmap(picBackground.Image);
                Bitmap result = ProcessSubtraction(frame, currentBackground);
                if (result != null)
                {
                    picResult.Image = result;
                }
            }
        }

        private void btnStopWebcam_Click(object sender, EventArgs e)
        {
            StopWebcam();
        }

        private void StopWebcam()
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.NewFrame -= videoSource_NewFrame;
                videoSource = null;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopWebcam();
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}

