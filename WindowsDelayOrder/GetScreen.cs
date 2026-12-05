using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsDelayOrder
{
    class GetScreen
    {
        public static string getScreen()
        { 
            //获取整个屏幕图像,不包括任务栏
            //Rectangle ScreenArea = Screen.GetWorkingArea(this);
            
            //Bitmap bmp = new Bitmap(ScreenArea.Width, ScreenArea.Height);


            Bitmap bmp = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(0, 0, 0, 0, new Size(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height));
            }

            MemoryStream ms = new MemoryStream();
            bmp.Save(ms,ImageFormat.Jpeg);
            
            byte[] arr = new byte[ms.Length];
            ms.Position = 0;
            ms.Read(arr,0,(int)ms.Length);
            ms.Close();

            string basestr = Convert.ToBase64String(arr);
            return basestr;
        }

    }
}
