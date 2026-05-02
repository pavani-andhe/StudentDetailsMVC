using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentDetailsMVC.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required,StringLength(51)]
        public string Name { get; set; }
        [Range(1,120)]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; }
    }
}