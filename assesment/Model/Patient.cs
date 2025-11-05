using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assesment.Model
{
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }
        [Required]
        public string PName { get; set; }
        public string Phone { get; set; }
        public int age {  get; set; }
       public string Notes {  get; set; }
        public ICollection<Appointment> Appointments { get; set; }
    }
}
