using System.IO;
using System.Text.Json;

class Programm
{
	public static void WriteToJson(Employee employee)
	{
		string path = @"C:\Users\Emin\Desktop\ConsoleApp12\ConsoleApp1\ConsoleApp1\Models\Data\Database.json";
		List<Employee> jsonEmployees;
		if (File.Exists(path))
		{
			string existingJson = File.ReadAllText(path);
			if (!string.IsNullOrEmpty(existingJson))
			{
				jsonEmployees = JsonSerializer.Deserialize<List<Employee>>(existingJson);
			}
			else
			{
				jsonEmployees = new List<Employee>();
			}

		}
		else
		{
			jsonEmployees = new List<Employee>();
		}
			jsonEmployees.Add(employee);
		
		string json = JsonSerializer.Serialize(jsonEmployees);
		using FileStream filestream = new FileStream(path, FileMode.Open);
		using StreamWriter streamWriter = new StreamWriter(filestream);
		streamWriter.WriteLine(json);

	}
	public static void SearchInJsonById(int id)
	{
		string path = @"C:\Users\Emin\Desktop\ConsoleApp12\ConsoleApp1\ConsoleApp1\Models\Data\Database.json";
		
		List<Employee> newObject;
		if (File.Exists(path))
		{
			string existingJson = File.ReadAllText(path);

			if (!string.IsNullOrEmpty(existingJson))
				newObject = JsonSerializer.Deserialize<List<Employee>>(existingJson);
			
			else
				newObject = new List<Employee>();
			
		}
		else
			newObject = new List<Employee>();
		
		Employee epmloyee = newObject.FirstOrDefault(e => e.Id == id);
		if (epmloyee != null)
			Console.WriteLine(epmloyee.ShowInfo());
		else
			Console.WriteLine("Employee not found.");

	}
	public static void RemoveFromJson(int id)
	{
		string path = @"C:\Users\Emin\Desktop\ConsoleApp12\ConsoleApp1\ConsoleApp1\Models\Data\Database.json";
		List<Employee> newObject = new List<Employee>();

		if (File.Exists(path))
		{
			string existingJson = File.ReadAllText(path);

			if (!string.IsNullOrEmpty(existingJson))
				newObject = JsonSerializer.Deserialize<List<Employee>>(existingJson);

			Employee employee = newObject.FirstOrDefault(e => e.Id == id);
			if (employee != null)
				newObject.Remove(employee);
			else
				Console.WriteLine("Employee not found.");

			string json = JsonSerializer.Serialize(newObject);
			using FileStream filestream = new FileStream(path, FileMode.Create);
			using StreamWriter streamWriter = new StreamWriter(filestream);
			streamWriter.WriteLine(json);
			Console.WriteLine("Employee removed");

		}
	}

	public static void Main(string[] args)
	{
		
		Console.WriteLine("1 - Add employee");
		Console.WriteLine("2 - Get employee by id");
		Console.WriteLine("3 - Remove employee");
		Console.WriteLine("4 - Quit");


		Deportament deportament = new Deportament();

		while (true)
		{
			int number = int.Parse(Console.ReadLine());
			if (number == 1)
			{
				Console.WriteLine("Enter Id:");
				int id = int.Parse(Console.ReadLine());
				Console.WriteLine("Enter Name:");
				string name = Console.ReadLine();
				Console.WriteLine("Enter Salary:");
				int salary = int.Parse(Console.ReadLine());

				Employee employee = new Employee(id, name, salary);

				deportament.AddEmployee(employee);
				WriteToJson(employee);



			}
			else if (number == 2)
			{
				Console.WriteLine("Enter Id:");
				int id = int.Parse(Console.ReadLine());
				SearchInJsonById(id);
			}
			else if (number == 3)
			{
				Console.WriteLine("Enter Id:");
				int id = int.Parse(Console.ReadLine());
				RemoveFromJson(id);
			}
			else if (number == 4)
				break;
					
		}
	}
}