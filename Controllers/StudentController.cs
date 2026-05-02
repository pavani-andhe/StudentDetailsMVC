using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Web;
using System.Web.Mvc;
using StudentDetailsMVC.Models;

namespace StudentDetailsMVC.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Details()
        {
            Student objs = new Student()
            {
                StudentId = 1,
                Name = "Jonathan samuel",
                Age = 20,
                Email = "samuel@gmail.com",
                EnrollmentDate =new DateTime(2023,1,13)

            };
            return View(objs);
        }
        public ActionResult ListStudent()
        {
            List<Student> objstu = new List<Student>()
            {
                new Student(){StudentId=101,Name="Laxmi",Age=22,Email="laxmi@gmail.com",EnrollmentDate=new DateTime(2021,1,15)},
                new Student(){StudentId=102,Name="Pavani",Age=24,Email="pavani@gmail.com",EnrollmentDate=new DateTime(2021,1,15)},
                new Student(){StudentId=103,Name="priya",Age=26,Email="priya@gmail.com",EnrollmentDate=new DateTime(2021,1,15)},
                new Student(){StudentId=104,Name="chuchu",Age=22,Email="chuchu@gmail.com",EnrollmentDate=new DateTime(2021,1,15)},
            };
            return View(objstu);
        }
    }
}