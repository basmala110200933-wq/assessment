using System.Numerics;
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
using assesment.Data;

namespace assesment
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DContext con = new DContext();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var usename = txtUser.Text;
            var Password = txtpass.Password;
            if (string.IsNullOrWhiteSpace(txtpass.Password) || string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("complete");
                return;
            }
            var user=con.Users.FirstOrDefault(u=>u.UName==usename&&u.UPassword==Password);
            if (user != null)
            {
                if(user.URole== "Doctor")
                {
                    Doctor d = new Doctor();
                    d.Show();
                    this.Close();
                }
                else if(user.URole== "Receptionist")
                {
                    Receptionist r = new Receptionist();
                    r.Show();
                    this.Close();
                }
            }
        }
    }
}