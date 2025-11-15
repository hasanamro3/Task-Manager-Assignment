using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Task_Manager.Models
{
    public class TaskApp : TaskGeneral
    {
        public int TaskAppId { get; set; }

        private string? _Title { get; set; }
        public string? Title 
        {
            get
            {
                return _Title;
            }
            set
            {
                if (!string.IsNullOrEmpty(value)) 
                {
                    _Title = value;
                }
                else
                {
                    _Title = "No Title";
                }
            }

        }

        public string? Description { get; set; }

        public DateTime DeuDate { get; set; }

        public StatusType Status { get; set; }
        public override void MarkAsDone() 
        {
            if(Status == StatusType.Done)
            {
                Console.WriteLine("Already Done ");
            }
            Status = StatusType.Done;
        }
        public List<TaskApp> Tasks { get; set; } = new List<TaskApp>();
        public override void ListAllTasks()
        {

            if (Tasks.Count == 0)  Console.WriteLine("There ar no tasks.");

            foreach (var task in Tasks)   
            Console.WriteLine($"{task.TaskAppId},{task.Title},{task.Description}");
        
        } 
        public override List<TaskApp> SearchTitle(string title)
        {
            if (string.IsNullOrEmpty(Title))
            {
                Console.WriteLine("Invalid data. ");
            }
            var list = new List<TaskApp>();
            foreach (var task in Tasks)
            {
                if(task?.Title?.ToLower() == title.ToLower())
                {
                    list.Add(task);
                }
            }
            if (list.Count == 0) Console.WriteLine("No result founded.");
          
            return list;
        }
        public override List<TaskApp> SearchStatus(StatusType status)
        {

            if (status == StatusType.UnKnown|| status == null)
                Console.WriteLine("Invalid status.");
            
            var list=new List<TaskApp>();
            foreach (var task in Tasks)
            {
                if (task.Status == status)
                {
                   list.Add(task);
                }
            }
            if (list.Count == 0) Console.WriteLine("No result founded.");

            return list;

        }
        public override void AddTask(TaskApp task)
        {
            Tasks.Add(task);
        }
       
    }
  public enum StatusType
    {
        Pending = 1,
        InProgress,
        Done,
        UnKnown
    }
}
