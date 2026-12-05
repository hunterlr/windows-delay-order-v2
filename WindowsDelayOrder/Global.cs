using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;

//关闭登录
using WebSocketSharp;

namespace WindowsDelayOrder
{
    class Global
    {
        public static bool isauto = false;

        public static bool autocancel = false;

        public static string uid = "";

        //public static string username = "";

        public static bool flag = false;
        public static bool isclose = false;

        //关闭登录
        // 服务端地址不保存在代码里：运行时读 exe 同目录下的 server.txt，
        // 第一行 http 接口地址，第二行 websocket 地址；文件不存在就留空。
        public static string url = ReadServer(0);
        public static string urlws = ReadServer(1);

        private static string ReadServer(int index)
        {
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "server.txt");
                if (System.IO.File.Exists(path))
                {
                    string[] lines = System.IO.File.ReadAllLines(path);
                    if (index < lines.Length) return lines[index].Trim();
                }
            }
            catch { }
            return string.Empty;
        }
        public static WebSocket ws;

        public static int delaytime = 1500;
    }
}
