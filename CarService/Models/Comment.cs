using System;
using System.ComponentModel.DataAnnotations;

namespace CarService.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime DatePosted { get; set; }
    }
}
