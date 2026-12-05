using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

//关闭登录
using WebSocketSharp;


namespace WindowsDelayOrder
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);



#if !SOCKET
                Application.Run(new Form1());
#else
                Application.Run(new LoginForm());
#endif
            //Application.Run(new LoginForm());


            //Application.Run(new Form1());
            //LoginForm login = new LoginForm();
            //login.ShowDialog();
            //if (login.DialogResult == DialogResult.OK)
            //{
            //    Application.Run(new Form1());
            //}
            //else
            //{
            //    return;
            //}
        }
    }
}
