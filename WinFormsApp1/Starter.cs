using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp
{
    public static class Starter
    {
        public static void StartForm(MainForm form)
        {
            Application.EnableVisualStyles();
            Application.Run(form);
        }
    }
}
