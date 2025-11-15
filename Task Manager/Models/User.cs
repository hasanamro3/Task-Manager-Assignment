
using System.ComponentModel.DataAnnotations;

namespace Task_Manager.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        private string? _name { get; set; }
        public string? Name
        { 
            get
            {
                return _name;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length > 3)
                {
                    _name = value;
                }
                else 
                {
                    _name= "Invalid Name";
                }
            } 
        }
        public string? _Email { get; set; }
        public string? Email 
        { 
            get
            {
                return _Email;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Contains("@") && value.Contains("."))
                {
                    _Email = value;
                }
                else
                    _Email = "Invalid Email";

            } 
        }
        public List<TaskApp> Tasks { get; set; } = new List<TaskApp>();
        public User AddUser(User user)
        {
            return new User { UserId = user.UserId,Name=user.Name,Email=user.Email };
        }
        public void AddUserTask(TaskApp task)
        {
            Tasks.Add(task);
        }
        public void RemoveUserTask(int taskId)
        {
            Tasks.Remove(Tasks[taskId]);
        }
        public List<TaskApp> GetActiveUserTasks()
        {
            var tasks = new List<TaskApp>();
            foreach (var task in Tasks)
            {
                if (task.Status != StatusType.Done)
                {
                    tasks.Add(task);
                }
            }
            return tasks;
        }
    }

}
