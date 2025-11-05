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
using Azure;
using Microsoft.EntityFrameworkCore;
using static Azure.Core.HttpHeader;

namespace assesment
{
    /// <summary>
    /// Interaction logic for Receptionist.xaml
    /// </summary>
    public partial class Receptionist : Window
    {
        DContext con = new DContext();
        public Receptionist()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            List<string> list = new List<string> { "Scheduled", "Completed", "Cancelled" };
            cmb.ItemsSource= list;
            var dg = con.Appointments.Include(a=>a.patient).Select(s => new
            {
                AppointmentID=s.AppointmentID,
                PatientID=s.patient.PatientID,
                PName=s.patient.PName,
                Phone=s.patient.Phone,
                age=s.patient.age,
                Notes=s.patient.Notes,
                AStatus=s.AStatus,
                PDateTime=DateTime.Now,
                Reason=s.Reason,
            }).ToList();
            dgrecep.ItemsSource= dg;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtAppID.Text)
                ||string.IsNullOrWhiteSpace(txtPatientID.Text)
                ||string.IsNullOrWhiteSpace(txtPName.Text)
                ||string.IsNullOrWhiteSpace(txtPhone.Text)
                ||string.IsNullOrWhiteSpace(txtNotes.Text)
                || string.IsNullOrWhiteSpace(txtage.Text))
            {
                MessageBox.Show("Complete");
                return;
            }
            if(!int.TryParse(txtage.Text,out int ag)||!int.TryParse(txtPatientID.Text,out int id)||!int.TryParse(txtAppID.Text,out int app))
            {
                MessageBox.Show("invalid integer");
                return;
            }
            var newPatient = new Patient()
            {
                PatientID = int.Parse(txtPatientID.Text),
                PName = txtPName.Text,
                Phone = txtPhone.Text,
                Notes = txtNotes.Text,
                age = int.Parse(txtage.Text),
            };
            con.Patients.Add(newPatient);
            con.SaveChanges();
            var newApp = new Appointment()
            {
                AppointmentID=int.Parse(txtAppID.Text),
                DoctorID=2,
                PatientID=newPatient.PatientID,
                Reason=txtReason.Text,
                AStatus=cmb.SelectedItem.ToString(),
                PDateTime=DateTime.Now,
            };
            con.Appointments.Add(newApp);
            con.SaveChanges();
            txtAppID.Clear();
            txtNotes.Clear();
            txtPhone.Clear();
            txtReason.Clear();
            txtPName.Clear();
            txtPatientID.Clear();
            txtage.Clear();
            LoadData();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if(dgrecep.SelectedItem== null)
            {
                MessageBox.Show("select");
                return;
            }
            var select = con.Appointments.Include(a => a.patient).FirstOrDefault(p => p.AppointmentID == int.Parse(txtAppID.Text));
            if(select != null)
            {
                select.patient.PName=txtPName.Text;
                select.patient.Phone = txtPhone.Text;
                select.patient.PatientID = int.Parse(txtPatientID.Text);
                select.patient.age=int.Parse(txtage.Text);
                select.patient.Notes = txtNotes.Text;
                select.AppointmentID = int.Parse(txtAppID.Text);
                select.AStatus = cmb.SelectedItem.ToString();
                select.Reason = txtReason.Text;
                con.Appointments.Update(select);
                con.SaveChanges();
                LoadData();
            }
        }

        private void dgrecep_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgrecep.SelectedItem != null)
            {
                dynamic dd=dgrecep.SelectedItem;
                txtage.Text=dd.age.ToString();
                txtAppID.Text=dd.AppointmentID.ToString();
                txtNotes.Text=dd.Notes.ToString();
                txtPatientID.Text=dd.PatientID.ToString();
                txtPhone.Text=dd.Phone.ToString();
                txtPName.Text=dd.PName.ToString();
                txtReason.Text=dd.Reason.ToString();
                cmb.Text=dd.AStatus.ToString();
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (dgrecep.SelectedItem == null)
            {
                MessageBox.Show("select");
                return;
            }
            var select = con.Appointments.Include(a => a.patient).FirstOrDefault(p => p.AppointmentID == int.Parse(txtAppID.Text));
            var res = MessageBox.Show("Are you sure?", "Confirm", MessageBoxButton.YesNo);
            if(res==MessageBoxResult.Yes)
            {
                con.Appointments.Remove(select);
                con.SaveChanges();
                LoadData();
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (txtsearch.Text == null)
            {
                MessageBox.Show("please write to search");
                return;
            }
            var sss = con.Patients.FirstOrDefault(w => w.PName == txtsearch.Text);
            if (sss != null)
            {
                MessageBox.Show($"{sss.PatientID},{sss.PName},{sss.age},{sss.Notes},{sss.Phone}");
            }
            else
            {
                MessageBox.Show("Not found");
                return;
            }
        }
    }
}
