using Agsw.Peninsular.Models.Zebra.Deliveries;
using Agsw.Peninsular.Models.Zebra.Pickings;
using Peninsular.Api.Client.Api;
using System;
using System.Collections.Generic;
using System.Linq;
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
		private Picking _picking;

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
				var key = string.Empty;
				var deliveryList = new List<DeliveryList>();
				var deliveries = deliveryGetByConoRS.Response.Deliveries;
				foreach (var delivery in deliveries)
				{
					if (key != $"{delivery.Cono}|{delivery.Divi}|{delivery.Cuno}|{delivery.Orno}|{delivery.Dlix}")
					{
						deliveryList.Add(new DeliveryList
						{
							Division = delivery.Divi,
							Customer = $"{delivery.Cuno} - ",
							Delivery = $"{delivery.Orno} - {delivery.Dlix.ToString("####0")}",
							Tag = deliveries.Where(i => i.Cono == delivery.Cono && i.Divi == delivery.Divi && i.Cuno == delivery.Cuno && i.Orno == delivery.Orno && i.Dlix == delivery.Dlix).ToList()
						});
						key = $"{delivery.Cono}|{delivery.Divi}|{delivery.Cuno}|{delivery.Orno}|{delivery.Dlix}";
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
			BtSelect_Click(BtSelect, new RoutedEventArgs());
		}

		private void BtSelect_Click(object sender, RoutedEventArgs e)
		{
			if (LvDeliveries.Items.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				var deliveryAddApi = new DeliveryAddApi();
				var deliveryAddRQ = new DeliveryAddRQ { Id_Picking = _picking.Id, Deliveries = new List<Delivery>() };

				foreach (DeliveryList item in LvDeliveries.SelectedItems)
				{
					foreach (var delivery in item.Tag)
					{
						deliveryAddRQ.Deliveries.Add(new Delivery
						{
							Cono = delivery.Cono,
							Divi = delivery.Divi,
							Cuno = delivery.Cuno,
							Orno = delivery.Orno,
							Dlix = delivery.Dlix,
							Ponr = delivery.Ponr,
							Itno = delivery.Itno,
							Whlo = delivery.Whlo,
							Whsl = delivery.Whsl,
							Bano = delivery.Bano,
							Bref = delivery.Bref,
							Trqt = delivery.Trqt * -1M
						});
					}
				}

				var deliveryAddRS = deliveryAddApi.Post(deliveryAddRQ);
				if (deliveryAddRS.Status == "Ok" && deliveryAddRS.Response.Status == Agsw.Peninsular.Models.Enums.ResponseStatus.Success)
					this.Close();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				BtSelect.IsEnabled = false;
				this.Cursor = Cursors.Arrow;
			}

		}
		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		public static void ShowWindow(Picking picking)
		{
			var window = new Deliveries();
			window._picking = picking;
			window.ShowDialog();
			//return window._user;
		}

		public class DeliveryList
		{
			public string Division { get; set; }
			public string Customer { get; set; }
			public string Delivery { get; set; }
			public string Cuno { get; set; }
			public List<Delivery> Tag { get; set; }
		}
	}
}
