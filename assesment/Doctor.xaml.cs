using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using assesment.Data;
using assesment.Model;
using Microsoft.EntityFrameworkCore;

namespace assesment
{
    /// <summary>
    /// Interaction logic for Doctor.xaml
    /// </summary>
    public partial class Doctor : Window
    {
        DContext con = new DContext();
        public Doctor()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            List<string> li = new List<string> { "Cancelled", "Examined", "Waiting" };
            cmbox.ItemsSource= li;
            var qq = con.Appointments.Include(p => p.patient).Select(s => new
            {
                AppointmentID=s.AppointmentID,
                PatientID=s.patient.PatientID,
                PName=s.patient.PName,
                Reason=s.Reason,
                PDateTime=DateTime.Now,
                AStatus=s.AStatus
            }).ToList();
            dgrecep.ItemsSource= qq;
        }
        private void dgrecep_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgrecep.SelectedItem != null)
            {
                dynamic dd = dgrecep.SelectedItem;
                cmbox.Text = dd.AStatus.ToString();
            }      
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (dgrecep.SelectedItem == null)
            {
                MessageBox.Show("select from data to edit");
                return;
            }
            if (cmbox.SelectedItem == null)
            {
                MessageBox.Show("select drop down");
            }
            dynamic dd = dgrecep.SelectedItem;
            int appid = dd.AppointmentID;
            var select = con.Appointments.Include(p => p.patient).FirstOrDefault(a => a.AppointmentID== appid);
            if (select != null)
            {
                select.AStatus = cmbox.SelectedItem.ToString();
                con.Appointments.Update(select);
                con.SaveChanges();
                MessageBox.Show("done edit");
                LoadData();
            }
        }
    }
}
