using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Laba14_Meshcheryakov_Fedorov_ISP_233_ISRPO
{
    /// <summary>
    /// Interaction logic for LeginView.xaml
    /// </summary>
    public partial class LeginView : UserControl
    {
        public LeginView()
        {
            InitializeComponent();
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.Content = new InvoiceView();
        }
    }

}
