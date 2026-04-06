using Avalonia.Controls;
using demopodgot060426.Models;
using MsBox.Avalonia;
using System.Linq;
using System.Threading.Tasks;

namespace demopodgot060426
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var ctx = new SchetinkinContext();
            var user = ctx.Users.FirstOrDefault(x=>x.Login == LoginBox.Text && x.Password == PasswordBox.Text);
            if (user != null)
            {
                ProductWindow productWindow = new ProductWindow(user);
                productWindow.Show();
                this.Close();
            }
            else
            {
                var message = MessageBoxManager.GetMessageBoxStandard("Ошибка","Неверный логин или пароль", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                message.ShowAsPopupAsync(this);
            }
        }

        private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ProductWindow productWindow = new ProductWindow();
            productWindow.Show();
            this.Close();
        }
    }
}