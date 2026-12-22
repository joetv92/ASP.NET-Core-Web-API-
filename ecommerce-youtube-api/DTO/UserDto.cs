using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace DTO
{ 
    public class UserDto
    {


        public int UserId { get; set; }

        public string Email { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public string City { get; set; } 
        public UserDto()
        {

        }
        public UserDto(User user)
        {
            if (user == null)
                return;

            UserId = user.UserId;
            Email = user.Email;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Phone = user.Phone;
            Address = user.Address;
            City = user.City;
        }
        public User ToUser()
        {
            return new User
            { 
                Email = Email,
                FirstName = FirstName,
                LastName = LastName,
                Phone = Phone,
                Address = Address,
                City = City
            };
        }

    }
}
