namespace c__project
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<string> ToDo = new List<string>();
            int count = 0;
            while (true)
            {
                Console.Write($"enter task {count + 1} :");
                string task = Console.ReadLine();
                if (task == "done")
                {
                    break;

                }


                ToDo.Add(task);
                count++;
            }

            if (ToDo.Count == 0)

            {
                Console.WriteLine("no tasks to do today!");
            }
            else
            {
                Console.WriteLine("you can do it!");

                DisplayTasks(ToDo);

                DeleteTask(ToDo);

            }

            static void DisplayTasks(List<string> MyTasks)
            {
                int num = 1;
                Console.WriteLine("your ToDo list");
                foreach (string task in MyTasks)
                {
                    if (task.Contains("important"))
                    {
                        Console.WriteLine($"{num} {task} --[!]");
                    }
                    else
                    {
                        Console.WriteLine($"{num} {task}");


                    }

                    num++;
                }
            }  



            static void DeleteTask (List<string> tasks)
                    {
                        Console.Write("Enter task number to delete: ");

                        int num = int.Parse(Console.ReadLine());

                        if (num>0 && num<=tasks.Count)

                        {
                            tasks.RemoveAt(num - 1);
                            Console.WriteLine("task deleted successfully");
                            DisplayTasks(tasks);
                            
                        }
                        else
                        {
                            Console.WriteLine("Invalid task number");
                        }
                    }
                




            





        }
    }
}