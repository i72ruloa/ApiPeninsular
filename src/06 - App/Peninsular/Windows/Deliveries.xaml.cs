using Agsw.Peninsular.Models.Zebra.Deliveries;
using Peninsular.Api.Client.Api;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Peninsular.Windows
{
	/// <summary>
	/// Lógica de interacción para Deliveries.xaml
	/// </summary>
	public partial class Deliveries : Window
	{
		public Deliveries()
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			this.Cursor = Cursors.Wait;
			var deliveryGetByConoApi = new DeliveryGetByConoApi();
			var deliveryGetByConoRQ = new DeliveryGetByConoRQ { Cono = 1M };
			var deliveryGetByConoRS = deliveryGetByConoApi.Post(deliveryGetByConoRQ);
			if (deliveryGetByConoRS.Status == "Ok" && deliveryGetByConoRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
			{
				var deliveryList = new List<DeliveryList>();
				foreach (var division in deliveryGetByConoRS.Response.Divisions)
				{
					foreach (var customer in division.Customers)
					{
						foreach (var delivery in customer.Deliveries)
						{
							deliveryList.Add(new DeliveryList
							{
								Division = division.Divi,
								Customer = $"{customer.Cuno} - {customer.Cunm}",
								Delivery = $"{delivery.Orno} - {delivery.Dlix.ToString("####0")}",
								Cuno = customer.Cuno,
								Dlix = delivery
							});
						}
					}
				}
				LvDeliveries.ItemsSource = deliveryList;
			}
			else
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			BtSelect.IsEnabled = false;
			this.Cursor = Cursors.Arrow;
		}

		private void LvDeliveries_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvDeliveries.Items.Count > 0)
				BtSelect.IsEnabled = true;
			else
				BtSelect.IsEnabled = false;
		}
		private void LvDeliveries_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{

		}

		private void BtSelect_Click(object sender, RoutedEventArgs e)
		{

		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		public static void ShowWindow()
		{
			var window = new Deliveries();
			window.ShowDialog();
			//return window._user;
		}

		public class DeliveryList
		{
			public string Division { get; set; }
			public string Customer { get; set; }
			public string Delivery { get; set; }
			public string Cuno { get; set; }
			public Delivery Dlix { get; set; }
		}
	}
}
