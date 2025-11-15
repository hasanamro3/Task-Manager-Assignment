
using System;
using Task_Manager.Models;

public class Program
{
    public static void Main(string[] args)
    {
        User user = new User();
        user.Name = "hasan";        
        user.Email = "example@gmail.com"; 
      
        Console.WriteLine($"User Name: {user.Name}");
        Console.WriteLine($"User Email: {user.Email}\n");
        Console.WriteLine();

        HomeTask homeTask = new HomeTask
        {
            TaskAppId = 1,
            Room = "Kitchen",
            Title ="Cleaning",
            Description = "Clean the dishes",
            Status = StatusType.Pending
        };
        StudyTask studyTask = new StudyTask
        {
            TaskAppId = 2,
            Subject = "Math",
            Title = "Solving",
            Description = "Solve algebra exercises",
            Status = StatusType.InProgress
        };
        WorkTask workTask = new WorkTask
        {
            TaskAppId = 3,
            Company = "Tech Corp",
            Title = "Finishing",
            Description = "Finish project report",
            Status = StatusType.Pending
        };

        Console.WriteLine($"HomeTask Room: {homeTask.Room}");
        Console.WriteLine($"StudyTask Subject: {studyTask.Subject}");
        Console.WriteLine($"WorkTask Company: {workTask.Company}\n");

        Console.WriteLine();

        TaskApp taskManager = new TaskApp();
        taskManager.AddTask(homeTask);
        taskManager.AddTask(studyTask);
        taskManager.AddTask(workTask);

        Console.WriteLine("Listing all tasks:");
        taskManager.ListAllTasks();
        Console.WriteLine();

        TaskGeneral generalHomeTask = homeTask;
        TaskGeneral generalStudyTask = studyTask;

        Console.WriteLine("Marking tasks as done using polymorphism:");
        generalHomeTask.MarkAsDone();
        generalStudyTask.MarkAsDone();

        Console.WriteLine($"HomeTask Status: {homeTask.Status}");
        Console.WriteLine($"StudyTask Status: {studyTask.Status}\n");


        user.AddUserTask(homeTask);
        user.AddUserTask(studyTask);
        user.AddUserTask(workTask);


        var activelists = user.GetActiveUserTasks();
        foreach (var task in activelists)
        {
            Console.WriteLine($"User Active tasks: {task.Title}, {task.Status}");
        }

    }
}
