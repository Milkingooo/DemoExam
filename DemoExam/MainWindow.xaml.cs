using DemoExam.DataBase;
using DemoExam.Helpers;
using DemoExam.Statics;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace DemoExam
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ShoesShopEntities _db = new ShoesShopEntities();
        private MessageHelper _mh = new MessageHelper();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginEnter.Text;
            string password = PasswordEnter.Password;

            var user = _db.User.Where(x => x.Login == login && x.Password == password).FirstOrDefault();

            if (user == null)
            {
                _mh.ShowError("Введен не правильный логин или пароль!");
                return;
            } else
            {
                CurrentSession.CurrentUser = user;
                new ProductWindow().Show();
                Close();
            }

        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            new ProductWindow().Show();
            Close();
        }
    }
}
