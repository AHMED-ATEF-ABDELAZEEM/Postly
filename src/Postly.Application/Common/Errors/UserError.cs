using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Application.Common.Result;

namespace Postly.Application.Common.Errors
{
    public class UserError
    {
        public static Error InvalidCredentials => new Error("User.InvalidCredentials", "Invalid Email Or Password");

        public static Error DuplicatedEmail = new Error("User.DuplicatedEmail", "This Email Is Already Registered, Please Use Another Email.");

        public static Error EmailNotConfirmed = new Error("User.EmailNotConfirmed", "Your Email Is Not Confirmed, Please Confirm Your Email To Proceed.");
        public static Error RegistrationFailed = new Error("User.RegistrationFailed", "User Registration Failed, Please Try Again Later.");

    }
}
