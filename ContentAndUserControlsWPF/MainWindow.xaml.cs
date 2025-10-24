using ContentAndUserControlsWPF.Data;
using System.Windows;

namespace ContentAndUserControlsWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Person person = new Person
        {
            Name = "luffy",
            Age = 18
        };

        public MainWindow()
        {
            InitializeComponent();
            //login view gets set as the first login window made
            //MainContent.Content = new LoginView();


            //provide binding information between UI elements and display data 
            this.DataContext = person;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string personData = $"{person.Name} is {person.Age} years old";
            MessageBox.Show(personData);
        }
    }
}