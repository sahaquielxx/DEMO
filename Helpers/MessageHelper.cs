using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace ChudoShoesApp.Helpers
{
    internal class MessageHelper
    {
        public void ShowInfo(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK);
        }
        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK);
        }
        public void ShowWarning(string message)
        {
            MessageBox.Show(message, "Предупреждение!", MessageBoxButton.OK);
        }
    }
}
