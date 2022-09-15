using System;
using System.Collections.Generic;
using System.Linq;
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
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Inventories;
using Peninsular.Api.Client.Api.Inventories;
using Peninsular.Windows;

namespace Peninsular.UserControls.Inventories
{
	/// <summary>
	/// Lógica de interacción para Inventories.xaml
	/// </summary>
	public partial class Inventories : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;
		private Inventory _inventory;
		private bool _inventoryLoad = false;
		private bool _loading = false;

		public Inventories()
		{
			InitializeComponent();
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			_loading = true;
			DpInventoryDateFrom.SelectedDate = DateTime.Today;
			DpInventoryDateTo.SelectedDate = DateTime.Today;
			_loading = false;
			InventoryDisplayPanel(1);
			LvInventoriesRefresh();
		}
		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		#region Inventories
		private void LvInventoriesRefresh()
		{
			LvInventoriesRefresh(0);
		}
		private void LvInventoriesRefresh(int inventoryId)
		{
			if (_loading) return;
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();

			var dateFrom = new DateTime(DpInventoryDateFrom.SelectedDate.Value.Year, DpInventoryDateFrom.SelectedDate.Value.Month, DpInventoryDateFrom.SelectedDate.Value.Day);
			var dateTo = new DateTime(DpInventoryDateTo.SelectedDate.Value.Year, DpInventoryDateTo.SelectedDate.Value.Month, DpInventoryDateTo.SelectedDate.Value.Day, 23, 59, 59);

			var inventoryGetByDateRangeApi = new InventoryGetByDateRangeApi();
			var inventoryGetByDateRangeRQ = new InventoryGetByDateRangeRQ { DateFrom = dateFrom, DateTo = dateTo };
			var inventoryGetByDateRangeRS = inventoryGetByDateRangeApi.Post(inventoryGetByDateRangeRQ);
			if (inventoryGetByDateRangeRS.Status == "Ok" && inventoryGetByDateRangeRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<InventoryItem>();
				foreach (var item in inventoryGetByDateRangeRS.Response.Inventories)
				{
					items.Add(new InventoryItem
					{
						InventoryId = item.InventoryId,
						Warehouse = item.Warehouse,
						User = item.User,
						CreatedDate = item.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
						ClosedDate = item.ClosedDate != DateTime.MinValue ? item.ClosedDate.ToString("dd/MM/yyyy HH:mm") : string.Empty,
						Device = item.Device,
						Status = item.Status == InventoryStatus.Preparation ? "En preparación" : item.Status == InventoryStatus.Ready ? "Listo" : item.Status == InventoryStatus.Assigned ? "Asignado a un dispositivo" : "Completado"
					});
				}
				LvInventories.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (inventoryId != 0)
			{
				foreach (var item in LvInventories.Items)
				{
					if (((InventoryItem)item).InventoryId == inventoryId)
					{
						LvInventories.SelectedItem = item;
						break;
					}
				}
			}
			LvInventories_SelectionChanged(LvInventories, null);
			this.Cursor = Cursors.Arrow;
			LvInventories.Focus();
		}
		private void LvInventories_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvInventories.SelectedItems.Count > 0)
			{
				BtInventoryView.IsEnabled = true;
				BtInventoryDelete.IsEnabled = true;
			}
			else
			{
				BtInventoryView.IsEnabled = false;
				BtInventoryDelete.IsEnabled = false;
			}

			if (LvInventories.SelectedItems.Count > 0 && ((InventoryItem)LvInventories.SelectedItem).Status != "En preparación")
				BtInventoryDelete.IsEnabled = false;
		}
		private void LvInventories_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtInventoryView_Click(BtInventoryView, new RoutedEventArgs());
		}

		private void BtInventoryAdd_Click(object sender, RoutedEventArgs e)
		{
			var warehouse = Warehouses.ShowWindow();
			if (warehouse != null)
			{
				this.Cursor = Cursors.Wait;
				var settings = Settings.GetInstance();
				var inventoryNewApi = new InventoryNewApi();
				var inventoryNewRQ = new InventoryNewRQ { UserId = settings.UserId, Warehouse = warehouse.Reference };
				var inventoryNewRS = inventoryNewApi.Post(inventoryNewRQ);
				if (inventoryNewRS.Status == "Ok" && inventoryNewRS.Response.Status == ResponseStatus.Success)
				{
					LvInventoriesRefresh(inventoryNewRS.Response.InventoryId);
				}
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
				this.Cursor = Cursors.Arrow;
			}
		}
		private void BtInventoryView_Click(object sender, RoutedEventArgs e)
		{
			if (LvInventories.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				_inventoryLoad = true;
				var inventoryGetByInventoryIdApi = new InventoryGetByInventoryIdApi();
				var inventoryGetByInventoryIdRQ = new InventoryGetByInventoryIdRQ { InventoryId = ((InventoryItem)LvInventories.SelectedItem).InventoryId };
				var inventoryGetByInventoryIdRS = inventoryGetByInventoryIdApi.Post(inventoryGetByInventoryIdRQ);
				if (inventoryGetByInventoryIdRS.Status == "Ok" && inventoryGetByInventoryIdRS.Response.Status == ResponseStatus.Success)
				{
					_inventory = inventoryGetByInventoryIdRS.Response.Inventory;
					CbInventoryLeidos.IsChecked = true;
					CbInventorySinLeer.IsChecked = true;
					CbInventoryNuevos.IsChecked = true;
					InventoryDisplayPanel(2);
					LvInventoriesDetailRefresh();
				}
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
				_inventoryLoad = false;
				this.Cursor = Cursors.Arrow;
			}
		}
		private void BtInventoryDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var inventory = (InventoryItem)LvInventories.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar la inventorio {inventory.InventoryId}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				var settings = Settings.GetInstance();
				var inventoryDelApi = new InventoryDelApi();
				var inventoryDelRQ = new InventoryDelRQ { InventoryId = inventory.InventoryId };
				var inventoryDelRS = inventoryDelApi.Post(inventoryDelRQ);
				if (inventoryDelRS.Status == "Ok" && inventoryDelRS.Response.Status == ResponseStatus.Success)
					LvInventoriesRefresh();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			}
			MainOpacity(1d);
		}
		private void BtInventoryRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvInventories.SelectedItems.Count > 0)
				LvInventoriesRefresh(((InventoryItem)LvInventories.SelectedItem).InventoryId);
			else
				LvInventoriesRefresh();
		}

		private void MnInventoryStatusPreparation_Click(object sender, RoutedEventArgs e)
		{
			var inventoryId = ((InventoryItem)LvInventories.SelectedItem).InventoryId;
			UpdateStatus(inventoryId, InventoryStatus.Preparation);
			LvInventoriesRefresh(inventoryId);
		}
		private void MnInventoryStatusReady_Click(object sender, RoutedEventArgs e)
		{
			var inventoryId = ((InventoryItem)LvInventories.SelectedItem).InventoryId;
			UpdateStatus(inventoryId, InventoryStatus.Ready);
			LvInventoriesRefresh(inventoryId);
		}
		private void MnInventoryStatusAssigned_Click(object sender, RoutedEventArgs e)
		{
			var inventoryId = ((InventoryItem)LvInventories.SelectedItem).InventoryId;
			UpdateStatus(inventoryId, InventoryStatus.Assigned);
			LvInventoriesRefresh(inventoryId);
		}
		private void MnInventoryStatusCompleted_Click(object sender, RoutedEventArgs e)
		{
			var inventoryId = ((InventoryItem)LvInventories.SelectedItem).InventoryId;
			UpdateStatus(inventoryId, InventoryStatus.Completed);
			LvInventoriesRefresh(inventoryId);
		}
		private void UpdateStatus(int inventoryId, InventoryStatus status)
		{
			this.Cursor = Cursors.Arrow;
			var inventoryUpdStatusApi = new InventoryUpdStatusApi();
			var inventoryUpdStatusRQ = new InventoryUpdStatusRQ { InventoryId = inventoryId, Status = status };
			var inventoryUpdStatusRS = inventoryUpdStatusApi.Post(inventoryUpdStatusRQ);
			if (inventoryUpdStatusRS.Status != "Ok" || inventoryUpdStatusRS.Response.Status != ResponseStatus.Success)
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}
			this.Cursor = Cursors.Wait;
		}
		private void DpInventoryDateFrom_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DpInventoryDateTo.SelectedDate != null && DpInventoryDateFrom.SelectedDate.Value > DpInventoryDateTo.SelectedDate.Value)
				DpInventoryDateTo.SelectedDate = DpInventoryDateFrom.SelectedDate.Value;
			LvInventoriesRefresh();
		}
		private void DpInventoryDateTo_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DpInventoryDateTo.SelectedDate.Value < DpInventoryDateFrom.SelectedDate.Value)
				DpInventoryDateFrom.SelectedDate = DpInventoryDateTo.SelectedDate.Value;
			LvInventoriesRefresh();
		}

		private void InventoryDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					InventoryPanel1.Visibility = Visibility.Visible;
					InventoryPanel2.Visibility = Visibility.Collapsed;
					break;
				case 2:
					InventoryPanel1.Visibility = Visibility.Collapsed;
					InventoryPanel2.Visibility = Visibility.Visible;
					break;
			}
		}

		protected class InventoryItem
		{
			public int InventoryId { get; set; }
			public string Warehouse { get; set; }
			public string User { get; set; }
			public string CreatedDate { get; set; }
			public string ClosedDate { get; set; }
			public string Device { get; set; }
			public string Status { get; set; }
		}

		#endregion

		#region Inventories detail
		private void LvInventoriesDetailRefresh()
		{
			LvInventoriesDetailRefresh(0M);
		}
		private void LvInventoriesDetailRefresh(decimal Id)
		{
			LbInventoryId.Content = $"{_inventory.InventoryId} - {_inventory.Warehouse}";

			InventoryMedidaItem inventoryMedidaItem = null;
			var inventoryMedidaItems = new List<InventoryMedidaItem>();
			var medida = decimal.Zero;
			var totalCantidad = 0;
			var totalKilos = decimal.Zero;
			var cantidad = 0;
			var kilos = decimal.Zero;
			var leidos = 0;
			var sinLeer = 0;
			var nuevos = 0;

			foreach (var item in _inventory.Items)
			{
				if (medida != item.Medida)
				{
					medida = item.Medida;
					if (inventoryMedidaItem != null)
					{
						inventoryMedidaItem.Cantidad = cantidad.ToString("###,###,##0");
						inventoryMedidaItem.Kilos = kilos.ToString("###,###,##0");
						inventoryMedidaItem.Leidos = leidos != 0 ? leidos.ToString("###,###,##0") : string.Empty;
						inventoryMedidaItem.SinLeer = sinLeer != 0 ? sinLeer.ToString("###,###,##0") : string.Empty;
						inventoryMedidaItem.Nuevos = nuevos != 0 ? nuevos.ToString("###,###,##0") : string.Empty;
						if (leidos != 0 || sinLeer != 0 || nuevos != 0)
							inventoryMedidaItems.Add(inventoryMedidaItem);
						cantidad = 0;
						kilos = decimal.Zero;
						leidos = 0;
						sinLeer = 0;
						nuevos = 0;
					}
					inventoryMedidaItem = new InventoryMedidaItem
					{
						Id = item.Medida,
						Medida = item.Medida.ToString("###,###,##0.00"),
						Articulos = new List<InventoryArticuloItem>()
					};
				}

				var check = false;
				var estado = string.Empty;
				if (CbInventoryLeidos.IsChecked.Value && item.Origin == InventoryOrigin.Movex && item.Read != DateTime.MinValue)
				{
					check = true;
					estado = "Leido";
				}
				if (!check && CbInventorySinLeer.IsChecked.Value && item.Origin == InventoryOrigin.Movex && item.Read == DateTime.MinValue)
				{
					check = true;
					estado = "Sin leer";
				}
				if (!check && CbInventoryNuevos.IsChecked.Value && item.Origin == InventoryOrigin.Device)
				{
					check = true;
					estado = "Nuevo";
				}

				if (check)
				{
					inventoryMedidaItem.Articulos.Add(new InventoryArticuloItem
					{
						Estado = estado,
						Timestamp = item.Read != DateTime.MinValue ? item.Read.ToString("dd/MM/hh HH:mm:ss") : String.Empty,
						Ticket = item.Ticket,
						Articulo = item.Articulo,
						ArticuloDescripcion = item.ArticuloDescripcion,
						AleacionI = item.AleacionI,
						AleacionE = item.AleacionE,
						Kilos = item.Kilos.ToString("###,###,##0"),
						Colada = item.Colada,
						Pedido = item.Pedido,
						Linea = item.Linea != 0 ? item.Linea.ToString() : string.Empty,
						Fecha = item.Fecha.ToString("dd/MM/yyyy"),
						Cliente = item.Cliente,
						ClienteNombre = item.ClienteNombre,
						ClienteFinal = item.ClienteFinal,
						ClienteFinalNombre = item.ClienteFinalNombre,
					});

					totalCantidad++;
					totalKilos += item.Kilos;
					cantidad++;
					kilos += item.Kilos;
					if (item.Origin == InventoryOrigin.Movex && item.Read != DateTime.MinValue)
						leidos++;
					if (item.Origin == InventoryOrigin.Movex && item.Read == DateTime.MinValue)
						sinLeer++;
					if (item.Origin == InventoryOrigin.Device)
						nuevos++;
				}
			}
			if (inventoryMedidaItem != null)
			{
				inventoryMedidaItem.Cantidad = cantidad.ToString("###,###,##0");
				inventoryMedidaItem.Kilos = kilos.ToString("###,###,##0");
				inventoryMedidaItem.Leidos = leidos != 0 ? leidos.ToString("###,###,##0") : string.Empty;
				inventoryMedidaItem.SinLeer = sinLeer != 0 ? sinLeer.ToString("###,###,##0") : string.Empty;
				inventoryMedidaItem.Nuevos = nuevos != 0 ? nuevos.ToString("###,###,##0") : string.Empty;
				if (leidos != 0 || sinLeer != 0 || nuevos != 0)
					inventoryMedidaItems.Add(inventoryMedidaItem);
			}
			LbInventoryItems.Content = $"Articulos: {totalCantidad.ToString("###,###,###")} - Peso: {totalKilos.ToString("###,###,###")}";

			LvInventoriesMedidas.ItemsSource = inventoryMedidaItems;

			if (Id != 0)
			{
				foreach (var item in LvInventoriesMedidas.Items)
				{
					if (((InventoryMedidaItem)item).Id == Id)
					{
						LvInventoriesMedidas.SelectedItem = item;
						break;
					}
				}
			}
		}

		private void LvInventoriesMedidas_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			List<InventoryArticuloItem> articulos = null;
			if (LvInventoriesMedidas.SelectedItems.Count > 0)
				articulos = ((InventoryMedidaItem)LvInventoriesMedidas.SelectedItem).Articulos;
			LvInventoriesArticulos.ItemsSource = articulos;
		}
		private void CbInventory_Checked(object sender, RoutedEventArgs e)
		{
			if (!_inventoryLoad)
			{
				if (LvInventoriesMedidas.SelectedItems.Count > 0)
					LvInventoriesDetailRefresh(((InventoryMedidaItem)LvInventoriesMedidas.SelectedItem).Id);
				else
					LvInventoriesDetailRefresh();
			}
		}

		private void BtBack_Click(object sender, RoutedEventArgs e)
		{
			InventoryDisplayPanel(1);
		}

		protected class InventoryMedidaItem
		{
			public decimal Id { get; set; }
			public string Medida { get; set; }
			public string Cantidad { get; set; }
			public string Kilos { get; set; }
			public string Leidos { get; set; }
			public string SinLeer { get; set; }
			public string Nuevos { get; set; }
			public List<InventoryArticuloItem> Articulos { get; set; }
		}
		protected class InventoryArticuloItem
		{
			public string Estado { get; set; }
			public string Timestamp { get; set; }
			public string Ticket { get; set; }
			public string Articulo { get; set; }
			public string ArticuloDescripcion { get; set; }
			public string AleacionI { get; set; }
			public string AleacionE { get; set; }
			public string Kilos { get; set; }
			public string Colada { get; set; }
			public string Pedido { get; set; }
			public string Linea { get; set; }
			public string Fecha { get; set; }
			public string Cliente { get; set; }
			public string ClienteNombre { get; set; }
			public string ClienteFinal { get; set; }
			public string ClienteFinalNombre { get; set; }
		}
		#endregion
	}
}
