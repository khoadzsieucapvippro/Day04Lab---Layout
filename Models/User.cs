using System;

namespace Day04Lab_Layout.Models
{
    public class User
    {
        public int Id { get; set; }               
        public string FullName { get; set; }      
        public string Email { get; set; }         
        public string Role { get; set; }          
        public string Status { get; set; }        
        public DateTime CreatedAt { get; set; }   
        public string AvatarUrl { get; set; }     
    }
}
