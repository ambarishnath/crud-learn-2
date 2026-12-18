using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CrudLearn.Models
{
    public class Class1
    {

        public int ID { get; set; }

        [Required(ErrorMessage ="Class Dalo Yar")]
        public Nullable<int> CLASS { get; set; }

        [Required(ErrorMessage = "EMAIL Dalo Yar")]
        public string EMAIL { get; set; }

        [Required(ErrorMessage = "SALARY Dalo Yar")]
        public Nullable<int> SALARY { get; set; }

        [Required(ErrorMessage = "ADDRESS Dalo Yar")]
        public string ADDRESS { get; set; }

        [Required(ErrorMessage = "MARKS Dalo Yar")]
        public Nullable<int> MARKS { get; set; }

        [Required(ErrorMessage = "BlankGivesException")]
        public string ImageUrl { get; set; }
        public bool IsMale { get; set; }
    }
}