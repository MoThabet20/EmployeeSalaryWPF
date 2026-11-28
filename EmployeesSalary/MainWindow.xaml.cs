using System.Text;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using EmployeesSalary.Domains;
using System.Text.Json;
using Newtonsoft.Json;
namespace EmployeesSalary
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //open json file and read it into a list of employees
            string fileContent = File.ReadAllText("Employees.json");
            //validation : check if the file exists
            if (!File.Exists("Employees.json"))
            {
                MessageBox.Show("The file does not exist.");
                return;
            }

            //before deserializing, check if the file is empty
            if (string.IsNullOrEmpty(fileContent))
            {
                MessageBox.Show("The file is empty.");
                return;
            }
            //deserialize the json into a list of employees
            List<Employee> employeesList = JsonConvert.DeserializeObject<List<Employee>>(fileContent);
            
            //check on the list
            if(employeesList==null)
            {
                MessageBox.Show("List is empty");
                return;
            }
            
            //loop on employee list
            foreach (var employee in employeesList)
            {
                switch (employee.Job)
                {
                    case "Engineer":
                        //logic for calculate salary according to job
                        employee.TotalSalary = employee.BasicSalary   
                        -employee.TotalPenalties-employee.DaysAbsence + employee.Bonus;
                        break;
                    case "Sales":
                        //logic for calculate salary according to job
                        employee.TotalSalary = employee.BasicSalary
                        + (employee.TotalSales*employee.CommissionPercent)
                        - employee.TotalPenalties
                        - employee.DaysLate
                        - employee.DaysAbsence;
                        break;
                    case "Admin":
                        //logic for calculate salary according to job
                        employee.TotalSalary = employee.BasicSalary
                            - employee.TotalPenalties
                            - (1.5m * (employee.DaysLate )) 
                            -(2 * (employee.DaysAbsence ));
                        break;
                }
                //MessageBox.Show($"{employee.Job} details: {employee.Name}, Total Salary: {TotalSalary}");
            }
            grdEmplyees.ItemsSource = employeesList;
        }


    }
}