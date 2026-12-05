using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsDelayOrder
{
    public partial class Form2 : Form
    {
        private const uint WS_EX_LAYERED = 0x80000;

        private const int WS_EX_TRANSPARENT = 0x20;

        private const int GWL_STYLE = (-16);

        private const int GWL_EXSTYLE = (-20);

        private const int LWA_ALPHA = 0x0;

        //private SimulateButton[] sb;

        private SimulateButton[] cb;
        public Form2(SimulateButton[] cb)
        {
            InitializeComponent();
            CanPenetrate();//使窗体有鼠标穿透功能
            //this.sb = sb;
            this.cb = cb;
        }

        [DllImport("user32", EntryPoint = "SetWindowLong")]

        private static extern uint SetWindowLong(

        IntPtr hwnd,

        int nIndex,

        uint dwNewLong

        );



        [DllImport("user32", EntryPoint = "GetWindowLong")]

        private static extern uint GetWindowLong(

        IntPtr hwnd,

        int nIndex

        );



        [DllImport("user32", EntryPoint = "SetLayeredWindowAttributes")]

        private static extern int SetLayeredWindowAttributes(

        IntPtr hwnd,

        int crKey,

        int bAlpha,

        int dwFlags

        );



        /// <summary>

        /// 使窗体有鼠标穿透功能

        /// </summary>

        public void CanPenetrate()
        {

            uint intExTemp = GetWindowLong(this.Handle, GWL_EXSTYLE);

            uint oldGWLEx = SetWindowLong(this.Handle, GWL_EXSTYLE, WS_EX_TRANSPARENT | WS_EX_LAYERED);

            //SetLayeredWindowAttributes(this.Handle, 0, 100, LWA_ALPHA);

        }



        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Graphics g = this.CreateGraphics();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            System.Drawing.Color Mycolor = System.Drawing.Color.FromArgb(64, Color.Black);//说明：1-（128/255）=1-0.5=0.5 透明度为0.5，即50%
            System.Drawing.SolidBrush sb1 = new System.Drawing.SolidBrush(Mycolor);

            
            if (cb != null)
            {
                foreach (SimulateButton b in this.cb)
                { 
                    g.FillEllipse(sb1, b.PointX - 5, b.PointY - 5, 10, 10); //实色效果

                }
            }

        }




        public void repaint(SimulateButton[] sb)
        {
            if (sb == null)
            {
                this.Invalidate();
                return;
            }
            System.Drawing.Graphics g = this.CreateGraphics();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            System.Drawing.Color Mycolor = System.Drawing.Color.FromArgb(64, Color.Black);//说明：1-（128/255）=1-0.5=0.5 透明度为0.5，即50%
            System.Drawing.SolidBrush sb1 = new System.Drawing.SolidBrush(Mycolor);

            foreach (SimulateButton b in sb)
            {
                g.FillEllipse(sb1, b.PointX - 5, b.PointY - 5, 10, 10); //实色效果
                g.FillEllipse(sb1, b.PointX + b.Distance - 5, b.PointY - 5, 10, 10); //实色效果
            }
        }
    }
}
