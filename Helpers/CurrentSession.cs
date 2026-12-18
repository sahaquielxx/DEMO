using ChudoShoesApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChudoShoesApp.Helpers
{
    internal static class CurrentSession
    {
        public static User CurrentUser { get; set; }
    }
}
