using _25._09._25_Task.Data;

namespace _25._09._25_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
          

            SQL sql= new SQL();
            //sql.ExecuteCommand("INSERT INTO Students (FirstName, LastName, Age) VALUES ('Zulfuqar', 'Aliyev', 20)");
            sql.ExecuteQuery("SELECT * FROM Students");
        }
    }
}
