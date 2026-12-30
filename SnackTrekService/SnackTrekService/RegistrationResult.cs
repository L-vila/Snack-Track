using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Snack_trek_database
{
    public class RegistrationResult
    {
        //DATA TRANSFER OBJECT USED TO SEND A RESPONSE WHEN THE REGISTER FUNCTION IS CALLED - A TRUE OR FALSE AS WELL AS A MESSAGE (REASON FOR FAILURE)
        public bool Success { get; set; }
        public string Message { get; set; }
    }

}


