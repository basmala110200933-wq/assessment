using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assesment.Model
{
    public class Appointment
    {
        [Key]
        public int AppointmentID { get; set; }
        public int DoctorID { get; set; }
        [ForeignKey("DoctorID")]
        public User user { get; set; }
        public int PatientID {  get; set; }
        [ForeignKey("PatientID")]
        public Patient patient { get; set; }
        public DateTime PDateTime {  get; set; }
       public string AStatus {  get; set; }
        public string Reason { get; set; }
    }
}
