using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab_2._2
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
        private void TextBoxes_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateCloseButtonState(); 
        }

        
        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Открытие выполнено.");
        }

        
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            UpdateCloseButtonState(); 
        }

        
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        
        private void UpdateCloseButtonState()
        {
            if (string.IsNullOrEmpty(textBox1.Text) && string.IsNullOrEmpty(textBox2.Text))
            {
                btnClose.IsEnabled = true; 
            }
            else
            {
                btnClose.IsEnabled = false; 
            }
        }

        
        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            UpdateCloseButtonState(); 
        }
    }
}