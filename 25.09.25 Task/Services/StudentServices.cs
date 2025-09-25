using _25._09._25_Task.Data;
using _25._09._25_Task.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25._09._25_Task.Services
{
    internal class StudentServices
    {
        private SQL _sql = new();

        public void Add(Student student)
        {
            int result = _sql.ExecuteCommand($"INSERT INTO Students (FirstName, LastName, Age) VALUES ('{student.FirstName}', '{student.LastName}', {student.Age})");
            if (result > 0)
            {
                Console.WriteLine("Completed");
            }
            else 
            {
                Console.WriteLine("Error");
            }

        }

        public void GetAll()
        {
            DataTable table = _sql.ExecuteQuery("SELECT * FROM Students");
            List<Student> students = new ();

            foreach (DataRow item in table.Rows)
            {
                students.Add(new Student
                    (
                    (int)item["Id"],
                    item["FirstName"].ToString(),
                    item["LastName"].ToString(),
                    (int)item["Age"])
                    );

            }

            foreach (var student in students)
            {
                Console.WriteLine($"Id: {student.Id}, FirstName: {student.FirstName}, LastName: {student.LastName}, Age: {student.Age}");
            }
        }



        public void DeleteById(int id)
        {
            int result = _sql.ExecuteCommand($"DELETE FROM Students WHERE Id = {id}");
            if (result > 0)
                Console.WriteLine("Deleted successfully.");
            else
                Console.WriteLine("No row deleted (id bulunamadı ya da hata).");
        }

        public void Update(int id, Student student)
        {
            int result = _sql.ExecuteCommand($"UPDATE Students SET FirstName = '{student.FirstName}', LastName = '{student.LastName}', Age = {student.Age} WHERE Id = {id}");
            if (result > 0)
                Console.WriteLine("Updated successfully.");
            else
                Console.WriteLine("No row updated (id bulunamadı ya da hata).");
        }




        public void StudentGetById(int id)
        {
            DataTable table = _sql.ExecuteQuery($"SELECT * FROM Students WHERE Id = {id}");
            List<Student> students = new();

            foreach (DataRow item in table.Rows)
            {
                students.Add(new Student
                    (
                    (int)item["Id"],
                    item["FirstName"].ToString(),
                    item["LastName"].ToString(),
                    (int)item["Age"])
                    );
            }

            foreach (var student in students)
            {
                Console.WriteLine($"Id: {student.Id}, FirstName: {student.FirstName}, LastName: {student.LastName}, Age: {student.Age}");
            }
        }

    }
}
