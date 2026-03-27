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
using Ych2.DBCon;

namespace Ych2.Pages
{
    /// <summary>
    /// Логика взаимодействия для PartnerHistoryPage.xaml
    /// </summary>
    public partial class PartnerHistoryPage : Page
    {
        private Partners currentPartner;

        public string PartnerName => currentPartner?.NamePartner ?? "Неизвестный партнёр";

        public PartnerHistoryPage(Partners partner)
        {
            InitializeComponent();
            currentPartner = partner;
            DataContext = this; 

            LoadSalesHistory();
        }

        private void LoadSalesHistory()
        {
            try
            {
                var db = Conn.comfortEntities;

                var sales = db.RequestDetails
                    .Where(d => d.Request.Id_partner == currentPartner.Id_partner && d.Request.Id_status == 5)
                    .Select(d => new
                    {
                        ProductName = d.Products.NameProduct,
                        Quantity = d.Quantity,
                        SaleDate = d.Request.RequestDate
                    })
                    .OrderByDescending(s => s.SaleDate)
                    .ToList();

                SalesList.ItemsSource = sales;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}