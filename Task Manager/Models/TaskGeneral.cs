using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_Manager.Models
{
    public abstract class TaskGeneral
    {
      public abstract void MarkAsDone();
      public abstract void ListAllTasks();
      public abstract List<TaskApp> SearchTitle(string title);
      public abstract List<TaskApp> SearchStatus(StatusType status);
     public abstract void AddTask(TaskApp task);
    }
}
