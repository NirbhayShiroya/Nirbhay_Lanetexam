using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskManagementApi.Model
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public int CreatedBy { get; set; }
        public int AssignedTo { get; set; }

        public User AssignedUser { get; set; }
    }
}