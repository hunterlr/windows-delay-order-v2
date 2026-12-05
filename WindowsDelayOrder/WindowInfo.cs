using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsDelayOrder
{
    class WindowInfo
    {
        private IntPtr _Hwnd;

        public IntPtr Hwnd
        {
            get { return _Hwnd; }
            set { _Hwnd = value; }
        }

        private string _WindowText;

        public string WindowText
        {
            get { return _WindowText; }
            set { _WindowText = value; }
        }

        private string _ClassName;

        public string ClassName
        {
            get { return _ClassName; }
            set { _ClassName = value; }
        }

        private Win32API.WINDOWINFO _WndInfo;

        public Win32API.WINDOWINFO WndInfo
        {
            get { return _WndInfo; }
            set { _WndInfo = value; }
        }

        private MSHTML.IHTMLDocument2 _Document;


        public MSHTML.IHTMLDocument2 Document
        {
            get { return _Document; }
            set { _Document = value; }
        }

        private System.Diagnostics.Process _Process;

        public System.Diagnostics.Process Process
        {
            get { return _Process; }
            set { _Process = value; }
        }

        public WindowInfo(IntPtr hWnd)
        {
            this._Hwnd = hWnd;
        }
    }
}
