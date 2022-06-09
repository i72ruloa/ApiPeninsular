using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models.Inventories;
using Peninsular.Api.Client.Api.Inventories;
using Peninsular.Windows;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Peninsular.UserControls.Inventories
{
	/// <summary>
	/// Lógica de interacción para Inventories.xaml
	/// </summary>
	public partial class Inventories : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		public Inventories()
		{
			InitializeComponent();
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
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
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var inventoryGetAllApi = new InventoryGetAllApi();
			var inventoryGetAllRQ = new InventoryGetAllRQ { };
			var inventoryGetAllRS = inventoryGetAllApi.Post(inventoryGetAllRQ);
			if (inventoryGetAllRS.Status == "Ok" && inventoryGetAllRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<InventoryItem>();
				foreach (var item in inventoryGetAllRS.Response.Inventories)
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
				var inventoryNewApi = new InventoryNewApi();
				var inventoryNewRQ = new InventoryNewRQ { Warehouse = warehouse.Reference };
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
			//_isInventoryNew = false;
			//_isInventoryChanged = false;
			//TbValues.Visibility = Visibility.Visible;
			//if (LvInventories.SelectedItems.Count > 0)
			//{
			//	this.Cursor = Cursors.Wait;
			//	var settings = Settings.GetInstance();
			//	var inventoryGetByIdApi = new InventoryGetByIdApi();
			//	var inventoryGetByIdRQ = new InventoryGetByIdRQ { InventoryId = ((InventoryItem)LvInventories.SelectedItem).InventoryId };
			//	var inventoryGetByIdRS = inventoryGetByIdApi.Post(inventoryGetByIdRQ);
			//	if (inventoryGetByIdRS.Status == "Ok" && inventoryGetByIdRS.Response.Status == ResponseStatus.Success)
			//	{
			//		_inventory = inventoryGetByIdRS.Response.Inventory;
			//		InventoryLoad();
			//		InventoryDisplayPanel(2);
			//	}
			//	else
			//	{
			//		MainOpacity(0.5d);
			//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//		MainOpacity(1d);
			//	}
			//	this.Cursor = Cursors.Arrow;
			//}
		}
		private void BtInventoryDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			//var inventory = (InventoryItem)LvInventories.SelectedItem;
			//if (Message.ShowWindow($"¿Desea eliminar la inventorya {inventory.Description}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			//{
			//	var settings = Settings.GetInstance();
			//	var inventoryDelApi = new InventoryDelApi();
			//	var inventoryDelRQ = new InventoryDelRQ { InventoryId = inventory.InventoryId };
			//	var inventoryDelRS = inventoryDelApi.Post(inventoryDelRQ);
			//	if (inventoryDelRS.Status == "Ok" && inventoryDelRS.Response.Status == ResponseStatus.Success)
			//		LvInventoriesRefresh();
			//	else
			//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//}
			MainOpacity(1d);
		}
		private void BtInventoryRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvInventories.SelectedItems.Count > 0)
				LvInventoriesRefresh(((InventoryItem)LvInventories.SelectedItem).InventoryId);
			else
				LvInventoriesRefresh();
		}

		private void BtInventoryOk_Click(object sender, RoutedEventArgs e)
		{
			if (InventoryCheck())
			{
				InventorySave();
				InventoryDisplayPanel(1);
			}
		}
		private void BtInventoryCancel_Click(object sender, RoutedEventArgs e)
		{
			InventoryDisplayPanel(1);
		}
		private void BtInventoryApply_Click(object sender, RoutedEventArgs e)
		{
			if (InventoryCheck())
			{
				InventorySave();
			}
		}

		private bool InventoryCheck()
		{
			//if (string.IsNullOrEmpty(TbInventoryDescription.Text))
			//{
			//	TbInventory.IsSelected = true;
			//	MainOpacity(0.5d);
			//	Message.ShowWindow("El campo descripción es obligatorio.", Message.MessageType.Ok);
			//	MainOpacity(1d);
			//	TbInventoryDescription.Focus();
			//	return false;
			//}

			return true;
		}

		private void InventoryLoad()
		{
			var settings = Settings.GetInstance();

			//if (_inventory.CreatedDate != DateTime.MinValue)
			//	TbInventoryCreated.Content = $"{_inventory.CreatedUser} - {_inventory.CreatedDate.ToString("dd/MM/yyyy HH:mm:ss")}";
			//else
			//	TbInventoryCreated.Content = string.Empty;

			//if (_inventory.UpdatedDate.HasValue)
			//	TbInventoryUpdated.Content = $"{_inventory.UpdatedUser} - {_inventory.UpdatedDate.Value.ToString("dd/MM/yyyy HH:mm:ss")}";
			//else
			//	TbInventoryUpdated.Content = string.Empty;

		}
		private void InventoryRestore()
		{
		}
		private void InventorySave()
		{
			this.Cursor = Cursors.Wait;

			//InventoryRestore();

			//var settings = Settings.GetInstance();
			//if (_isInventoryNew)
			//{
			//	var inventoryAddApi = new InventoryAddApi();
			//	var inventoryAddRQ = new InventoryAddRQ
			//	{
			//		Description = _inventory.Description
			//	};
			//	var inventoryAddRS = inventoryAddApi.Post(inventoryAddRQ);
			//	if (inventoryAddRS.Status == "Ok" || inventoryAddRS.Response.Status == ResponseStatus.Success)
			//		_inventory.InventoryId = inventoryAddRS.Response.InventoryId;
			//	else
			//	{
			//		MainOpacity(0.5d);
			//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//		MainOpacity(1d);
			//	}
			//}
			//else
			//{
			//	var inventoryUpdApi = new InventoryUpdApi();
			//	var inventoryUpdRQ = new InventoryUpdRQ
			//	{
			//		InventoryId = _inventory.InventoryId,
			//		Description = _inventory.Description
			//	};
			//	var inventoryUpdRS = inventoryUpdApi.Post(inventoryUpdRQ);
			//	if (inventoryUpdRS.Status != "Ok" || inventoryUpdRS.Response.Status != ResponseStatus.Success)
			//	{
			//		MainOpacity(0.5d);
			//		Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			//		MainOpacity(1d);
			//	}
			//}

			//_isInventoryNew = false;
			//TbValues.Visibility = Visibility.Visible;
			//_isInventoryChanged = true;
			this.Cursor = Cursors.Arrow;
		}

		private void InventoryDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					//Buttons.OkClick.DeRegisterHandler(ehInventoryOk);
					//Buttons.CancelClick.DeRegisterHandler(ehInventoryCancel);
					//Buttons.ApplyClick.DeRegisterHandler(ehInventoryApply);
					//Buttons.ApplyEnabled.DeRegisterObject(InventoryPanel1);
					//if (_isInventoryChanged)
					//	LvInventoriesRefresh(_inventory.InventoryId);
					//InventoryPanel1.Visibility = Visibility.Visible;
					//InventoryPanel2.Visibility = Visibility.Collapsed;
					//TbInventory.IsSelected = true;
					break;
				case 2:
					//Buttons.OkClick.RegisterHandler(ehInventoryOk);
					//Buttons.CancelClick.RegisterHandler(ehInventoryCancel);
					//Buttons.ApplyClick.RegisterHandler(ehInventoryApply);
					//Buttons.ApplyEnabled.RegisterObject(InventoryPanel1);
					//Buttons.ApplyEnabled.SetValue(InventoryPanel1, false);
					//InventoryPanel1.Visibility = Visibility.Collapsed;
					//InventoryPanel2.Visibility = Visibility.Visible;
					//InventoryValueDisplayPanel(1);
					break;
			}
		}

		private void InventoryPanel2_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtInventoryOk_Click(Buttons, null);
					break;
				case Key.Escape:
					BtInventoryCancel_Click(Buttons, null);
					break;
			}
		}
		private void InventoryPanel2_TextChanged(object sender, TextChangedEventArgs e)
		{
			//Buttons.ApplyEnabled.SetValue(InventoryPanel1, true);
		}
		private void InventoryPanel2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			//Buttons.ApplyEnabled.SetValue(InventoryPanel1, true);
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
	}
}
