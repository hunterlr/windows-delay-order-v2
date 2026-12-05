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
        // 服务端地址：仓库里用本机占位，部署时改成你自己的地址。
        //public static string url = "http://127.0.0.1:9999/api/";

        
        //public static string urlws = "ws://localhost:9998";

        public static bool flag = false;
        public static bool isclose = false;


        //关闭登录
        public static string urlws = "ws://127.0.0.1:6667";
        public static string url = "http://127.0.0.1:6666/api/";
        public static WebSocket ws;

        public static int delaytime = 1500;
    }
}
