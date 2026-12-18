using ChudoShoesApp.Helpers;
using ChudoShoesApp.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ChudoShoesApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private ChudoShoesContext _db = new ChudoShoesContext();
    private MessageHelper _mh = new MessageHelper();
    public MainWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginEnter.Text;

        var user = _db.Users.Where(u => u.Login == login).FirstOrDefault();

        if (user == null) 
        {
            _mh.ShowError("Логин введен неверно");
            return;
        }
        else
        {
            CurrentSession.CurrentUser = user;
            new CatalogWindow(user).Show();
            Close();
        }
    }

    private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
    {
        new CatalogWindow().Show();
        Close();
    }
}