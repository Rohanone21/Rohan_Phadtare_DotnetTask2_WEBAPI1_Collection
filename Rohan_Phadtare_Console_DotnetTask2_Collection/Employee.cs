using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Rohan_Phadtare_Console_DotnetTask2_Collection
{
    internal class Program
    {
        private static readonly HttpClient client = new HttpClient();

        static void Main(string[] args)
        {
            
            RunAsync().GetAwaiter().GetResult();
        }

        static async Task RunAsync()
        {
            client.BaseAddress = new Uri("https://localhost:44376/"); 

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n========= EMPLOYEE API CLIENT =========");
                Console.WriteLine("1. Get All Employees");
                Console.WriteLine("2. Get Employee By ID");
                Console.WriteLine("3. Get Employees By Department");
                Console.WriteLine("4. Add New Employee");
                Console.WriteLine("5. Update Employee Email (PATCH)");
                Console.WriteLine("6. Delete Employee");
                Console.WriteLine("7. Exit");
                Console.Write("Choose an option (1-7): ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\nFetching all employees...");
                        Console.WriteLine(await GetAll());
                        break;

                    case "2":
                        Console.Write("\nEnter Employee ID: ");
                        int id2 = int.Parse(Console.ReadLine());
                        Console.WriteLine(await GetById(id2));
                        break;

                    case "3":
                        Console.Write("\nEnter Department: ");
                        string dept = Console.ReadLine();
                        Console.WriteLine(await GetByDept(dept));
                        break;

                    case "4":
                        Console.WriteLine("\nEnter new employee details:");
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Department: ");
                        string department = Console.ReadLine();
                        Console.Write("Mobile No (10 digits): ");
                        string mobile = Console.ReadLine();
                        Console.Write("Email: ");
                        string email = Console.ReadLine();

                        var newEmp = new
                        {
                            Id = id,
                            Name = name,
                            Department = department,
                            MobileNo = mobile,
                            Email = email
                        };

                        await AddEmployee(newEmp);
                        break;

                    case "5":
                        Console.Write("\nEnter Employee ID to update email: ");
                        int id5 = int.Parse(Console.ReadLine());
                        Console.Write("Enter new email: ");
                        string newEmail = Console.ReadLine();
                        await PatchEmail(id5, newEmail);
                        break;

                    case "6":
                        Console.Write("\nEnter Employee ID to delete: ");
                        int id6 = int.Parse(Console.ReadLine());
                        await Delete(id6);
                        break;

                    case "7":
                        exit = true;
                        Console.WriteLine("\nExiting application...");
                        break;

                    default:
                        Console.WriteLine("\nInvalid option! Please try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress ENTER to continue...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

       

        static async Task<string> GetAll()
        {
            var res = await client.GetAsync("api/employees");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsStringAsync();
        }

        static async Task<string> GetById(int id)
        {
            var res = await client.GetAsync($"api/employees/{id}");
            if (!res.IsSuccessStatusCode)
                return $"Status: {res.StatusCode}";
            return await res.Content.ReadAsStringAsync();
        }

        static async Task<string> GetByDept(string dept)
        {
            var res = await client.GetAsync($"api/employees/bydept?department={dept}");
            if (!res.IsSuccessStatusCode)
                return $"Status: {res.StatusCode}";
            return await res.Content.ReadAsStringAsync();
        }

        static async Task AddEmployee(object emp)
        {
            var json = JsonConvert.SerializeObject(emp);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await client.PostAsync("api/employees", content);
            Console.WriteLine($"Add status: {res.StatusCode}");
            Console.WriteLine(await res.Content.ReadAsStringAsync());
        }

        static async Task PatchEmail(int id, string newEmail)
        {
            var patchObj = new { email = newEmail };
            var json = JsonConvert.SerializeObject(patchObj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var req = new HttpRequestMessage(new HttpMethod("PATCH"), $"api/employees/{id}/email") { Content = content };
            var res = await client.SendAsync(req);
            Console.WriteLine($"Patch status: {res.StatusCode}");
        }

        static async Task Delete(int id)
        {
            var res = await client.DeleteAsync($"api/employees/{id}");
            Console.WriteLine($"Delete status: {res.StatusCode}");
        }
    }
}
