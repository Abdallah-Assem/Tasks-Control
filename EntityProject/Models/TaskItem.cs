using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityProject.Models
{
    public enum Status
    {
        Pending,
        InProgress,
        Completed
    }
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedDate{ get; set; }
        // Foreign Key from User
        public int UserId { get; set; }
        public virtual User User { get; set; }
        // Foreign Key from Category
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
    }
}
