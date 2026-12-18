using CrudLearn.Models;
using CrudLearn.SqlConnect;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace CrudLearn.Controllers
{

 //   [Authorize]
    public class HomeController : Controller
    {


       // [HttpGet]
        //public ActionResult Search(Class1 Obj)
        //{
        //    DotNet10Entities OBJE = new DotNet10Entities();
        //    var RESULT = OBJE.Employees.Where(a => a.ID == Obj.ID).FirstOrDefault();

        //    if (RESULT.ID == Obj.ID)
        //    {
        //        Class1 empl = new Class1();  

        //        empl.ID = RESULT.ID;     
        //        empl.CLASS = RESULT.CLASS;
        //        empl.EMAIL = RESULT.EMAIL;
        //        empl.SALARY = RESULT.SALARY;
        //        empl.ADDRESS = RESULT.ADDRESS;
        //        empl.MARKS = RESULT.MARKS;

        //        return View("Index", empl);

        //    }

        //    return View("Index");



        //}

        public ActionResult LogOut() {
            FormsAuthentication.SignOut();
            Session.Clear();    
            Session.Abandon();

            return RedirectToAction("Login"); 
        } 





        //=============================================================================================
        [HttpGet]
   //     [AllowAnonymous]
        public ActionResult SignUp()
        {


            return View();

        }

        [HttpPost]
    //    [AllowAnonymous]
        public ActionResult SignUp(LoginModel obj) {

            DotNet10Entities OBJE = new DotNet10Entities();
           
            LoginDetail log = new LoginDetail() { 
                id=obj.id,
                Name=obj.Name,
                Email = obj.Email ,
                Password=obj.Password,
            };    

            OBJE.LoginDetails.Add(log); 
            OBJE.SaveChanges(); 
          

           
            


            return RedirectToAction("Login");  
        
        }










        //=============================================================================================
        [HttpGet]
   //     [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
    //    [AllowAnonymous]    
        public ActionResult Login(LoginModel obj)
        {
            DotNet10Entities OBJE = new DotNet10Entities();


            var result = OBJE.LoginDetails.Where(a => a.Email == obj.Email).FirstOrDefault();

            if (result == null)
            {
                TempData["Logged"] = "Please Enter A Valid Email";

            }
            else
            {
                if (result.Email == obj.Email && result.Password == obj.Password)
                {
                    FormsAuthentication.SetAuthCookie(result.Email,false);
                    Session["Email"]=result.Password;
                    Session["Name"]=result.Name;    


                    return RedirectToAction("Index");

                }
                else
                {
                    TempData["Pwd"] = "Password Is Invalid";

                }


            }

            return View();

        }
        //==============================================================================================    
        [HttpGet]
    //    [AllowAnonymous]    
        public ActionResult Index()
        {
            DotNet10Entities obj = new DotNet10Entities();
           




            var res = obj.Employees.ToList();

            List<Class1> list = new List<Class1>();


            foreach (var item in res)
            {
                list.Add(new Class1()
                {
                    ID = item.ID,
                    CLASS = item.CLASS,
                    EMAIL = item.EMAIL,
                    SALARY = item.SALARY,
                    ADDRESS = item.ADDRESS,
                    MARKS = item.MARKS,
                    ImageUrl=item.ImageUrl

                });


            }

            return View(list);

            // ===============================USING API=============================================================

            // STEP = 1 CLIENT BANAO JO URL HIT KAREGA
            // HttpClient xxx = new HttpClient();

            // STEP = 2 URL DALO
            //var data = xxx.GetAsync("http://localhost:53901/API/GETDATA").Result;

            // STEP = 3 READ DATA YAHA JSON FORMAT ME DATA MILEGA
            // var newdata = data.Content.ReadAsStringAsync().Result;

            // STEP = 4 JO DATA JSON FORMAT ME MILA USSE CLASS FORMAT ME BADLO
            //var finaldata = JsonConvert.DeserializeObject<List<Class1>>(newdata);

            // return View(finaldata);

        }

        //===============================================================================================        

        public ActionResult Delete(int ID)
        {
            DotNet10Entities obj = new DotNet10Entities();
           var res = obj.Employees.Where(a => a.ID == ID).FirstOrDefault();

            obj.Employees.Remove(res);
            obj.SaveChanges();  


            return RedirectToAction("Index");
        }

//====================================================================================================


        [HttpGet]
        public ActionResult Create() {
            return View();
        }

        //[HttpPost]

        //public ActionResult Create(Class1 variable) {

        //    DotNet10Entities obj = new DotNet10Entities();

        //    Employee employee = new Employee(); 

        //    employee.ID = variable.ID;  
        //    employee.CLASS = variable.CLASS;    
        //    employee.EMAIL = variable.EMAIL;    
        //    employee.SALARY = variable.SALARY;  
        //    employee.ADDRESS = variable.ADDRESS;    
        //    employee.MARKS = variable.MARKS;
        //    employee.ImageUrl = variable.ImageUrl;


        //  var fileName = Path.GetFileName(model.ImageFile.FileName);


        //    var path = Path.Combine(Server.MapPath("~/Images"), fileName);
        //    model.ImageFile.SaveAs(path);
        //    employee.ImageUrl = Url.Content("~/Images/" + fileName);




        //    if (variable.ID == 0)  // jab update ke liye data jayaega to Create View SE Id ki value nahi ayegi kyoki waha ID nahi dalate kyoki ID identity ahi and wo nayi entry ke time sql se aati hai
        //    {
        //        obj.Employees.Add(employee);
        //        obj.SaveChanges();
        //    }
        //    else
        //    {

        //        obj.Entry(employee).State=System.Data.Entity.EntityState.Modified;
        //        obj.SaveChanges();
        //    }
        //    return RedirectToAction("Index");
        //}

        [HttpPost]
        public ActionResult Create(Class1 variable, HttpPostedFileBase imageFile)
        {
            using (DotNet10Entities obj = new DotNet10Entities())
            {
                Employee employee = new Employee
                {
                    ID = variable.ID,
                    CLASS = variable.CLASS,
                    EMAIL = variable.EMAIL,
                    SALARY = variable.SALARY,
                    ADDRESS = variable.ADDRESS,
                    MARKS = variable.MARKS
                };

                // Check if an image file is uploaded
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Generate a unique file name to avoid conflicts
                    var fileName = Path.GetFileName(imageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    imageFile.SaveAs(path);

                    // Set the ImageUrl property 
                    employee.ImageUrl = Url.Content("~/Images/" + fileName);
                }
                else
                {
                    // If no file is uploaded, keep the existing URL from the input model
                    employee.ImageUrl = variable.ImageUrl;
                }

                if (variable.ID == 0) // New entry
                {
                    obj.Employees.Add(employee);
                }
                else // Update existing entry
                {
                    var existingEmployee = obj.Employees.Find(variable.ID);
                    if (existingEmployee != null)
                    {
                        // Update properties
                        existingEmployee.CLASS = employee.CLASS;
                        existingEmployee.EMAIL = employee.EMAIL;
                        existingEmployee.SALARY = employee.SALARY;
                        existingEmployee.ADDRESS = employee.ADDRESS;
                        existingEmployee.MARKS = employee.MARKS;
                        existingEmployee.ImageUrl = employee.ImageUrl;

                        obj.Entry(existingEmployee).State = System.Data.Entity.EntityState.Modified;
                    }
                }

                obj.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int ID)
        {
            DotNet10Entities obj = new DotNet10Entities();

           var RESULT =  obj.Employees.Where(a =>a.ID == ID).FirstOrDefault();   // database se Respective Id ka data nikala

            Class1 empl = new Class1();  //model class ka object banaya

            empl.ID= RESULT.ID;      // model class me load
            empl.CLASS = RESULT.CLASS;  
            empl.EMAIL = RESULT.EMAIL;  
            empl.SALARY = RESULT.SALARY;    
            empl.ADDRESS = RESULT.ADDRESS;  
            empl.MARKS = RESULT.MARKS;  
            empl.ImageUrl = RESULT.ImageUrl;

            return View("Create" ,empl);  // view pe bhej diya
        }
    }
}