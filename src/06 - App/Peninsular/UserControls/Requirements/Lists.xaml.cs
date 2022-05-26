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
using Agsw.Peninsular.Models.Requirements;
using Peninsular.Api.Client.Api.Requirements;
using Peninsular.Windows;

namespace Peninsular.UserControls.Requirements
{
	/// <summary>
	/// Lógica de interacción para Lists.xaml
	/// </summary>
	public partial class Lists : UserControl
	{
		public delegate void EventHandler(Object sender, object e);
		public event EventHandler EhOpacity;

		private Agsw.Peninsular.Models.Requirements.List _list = null;
		private ListValueItem _listValue = null;
		private List<ListValueItem> _listValues = null;

		private bool _isListNew = false;
		private bool _isListChanged = false;
		private bool _isListValueNew = false;

		private readonly RoutedEventHandler ehListOk;
		private readonly RoutedEventHandler ehListCancel;
		private readonly RoutedEventHandler ehListApply;

		private readonly RoutedEventHandler ehListValueOk;
		private readonly RoutedEventHandler ehListValueCancel;
		private readonly RoutedEventHandler ehListValueApply;

		public Lists()
		{
			InitializeComponent();

			ehListOk = new RoutedEventHandler(BtListOk_Click);
			ehListCancel = new RoutedEventHandler(BtListCancel_Click);
			ehListApply = new RoutedEventHandler(BtListApply_Click);

			ehListValueOk = new RoutedEventHandler(BtListValueOk_Click);
			ehListValueCancel = new RoutedEventHandler(BtListValueCancel_Click);
			ehListValueApply = new RoutedEventHandler(BtListValueApply_Click);

			ListDisplayPanel(1);
		}

		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			LvListsRefresh();
		}

		protected virtual void MainOpacity(object e)
		{
			if (e != null)
			{
				if (e is double environment)
					EhOpacity(this, e);
			}
		}

		#region Lists
		private void LvListsRefresh()
		{
			LvListsRefresh(Guid.Empty);
		}
		private void LvListsRefresh(Guid listId)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var listGetAllApi = new ListGetAllApi();
			var listGetAllRQ = new ListGetAllRQ { };
			var listGetAllRS = listGetAllApi.Post(listGetAllRQ);
			if (listGetAllRS.Status == "Ok" && listGetAllRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<ListItem>();
				foreach (var item in listGetAllRS.Response.Lists)
				{
					items.Add(new ListItem
					{
						ListId = item.ListId,
						Description = item.Description
					});
				}
				LvLists.ItemsSource = items;
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			if (listId != Guid.Empty)
			{
				foreach (var item in LvLists.Items)
				{
					if (((ListItem)item).ListId == listId)
					{
						LvLists.SelectedItem = item;
						break;
					}
				}
			}
			LvLists_SelectionChanged(LvLists, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvLists_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (LvLists.SelectedItems.Count > 0)
			{
				BtListEdit.IsEnabled = true;
				BtListDelete.IsEnabled = true;
			}
			else
			{
				BtListEdit.IsEnabled = false;
				BtListDelete.IsEnabled = false;
			}
		}
		private void LvLists_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtListEdit_Click(BtListEdit, new RoutedEventArgs());
		}

		private void BtListAdd_Click(object sender, RoutedEventArgs e)
		{
			_isListNew = true;
			_isListChanged = false;
			TbValues.Visibility = Visibility.Collapsed;
			_list = new Agsw.Peninsular.Models.Requirements.List
			{
				ListId = Guid.NewGuid(),
				Description = string.Empty
			};
			ListLoad();
			ListDisplayPanel(2);
		}
		private void BtListEdit_Click(object sender, RoutedEventArgs e)
		{
			_isListNew = false;
			_isListChanged = false;
			TbValues.Visibility = Visibility.Visible;
			if (LvLists.SelectedItems.Count > 0)
			{
				this.Cursor = Cursors.Wait;
				var settings = Settings.GetInstance();
				var listGetByIdApi = new ListGetByIdApi();
				var listGetByIdRQ = new ListGetByIdRQ { ListId = ((ListItem)LvLists.SelectedItem).ListId };
				var listGetByIdRS = listGetByIdApi.Post(listGetByIdRQ);
				if (listGetByIdRS.Status == "Ok" && listGetByIdRS.Response.Status == ResponseStatus.Success)
				{
					_list = listGetByIdRS.Response.List;
					ListLoad();
					ListDisplayPanel(2);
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
		private void BtListDelete_Click(object sender, RoutedEventArgs e)
		{
			MainOpacity(0.5d);
			var list = (ListItem)LvLists.SelectedItem;
			if (Message.ShowWindow($"¿Desea eliminar la lista {list.Description}?", Message.MessageType.YesNo) == Message.MessageReturn.Yes)
			{
				var settings = Settings.GetInstance();
				var listDelApi = new ListDelApi();
				var listDelRQ = new ListDelRQ { ListId = list.ListId };
				var listDelRS = listDelApi.Post(listDelRQ);
				if (listDelRS.Status == "Ok" && listDelRS.Response.Status == ResponseStatus.Success)
					LvListsRefresh();
				else
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
			}
			MainOpacity(1d);
		}
		private void BtListRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvLists.SelectedItems.Count > 0)
				LvListsRefresh(((ListItem)LvLists.SelectedItem).ListId);
			else
				LvListsRefresh();
		}

		private void BtListOk_Click(object sender, RoutedEventArgs e)
		{
			if (ListCheck())
			{
				ListSave();
				ListDisplayPanel(1);
			}
		}
		private void BtListCancel_Click(object sender, RoutedEventArgs e)
		{
			ListDisplayPanel(1);
		}
		private void BtListApply_Click(object sender, RoutedEventArgs e)
		{
			if (ListCheck())
			{
				ListSave();
				Buttons.ApplyEnabled.SetValue(ListPanel1, false);
			}
		}

		private bool ListCheck()
		{
			if (string.IsNullOrEmpty(TbListDescription.Text))
			{
				TbList.IsSelected = true;
				MainOpacity(0.5d);
				Message.ShowWindow("El campo descripción es obligatorio.", Message.MessageType.Ok);
				MainOpacity(1d);
				TbListDescription.Focus();
				return false;
			}

			return true;
		}

		private void ListLoad()
		{
			var settings = Settings.GetInstance();
			TbListDescription.Text = _list.Description;

			//if (_list.CreatedDate != DateTime.MinValue)
			//	TbListCreated.Content = $"{_list.CreatedUser} - {_list.CreatedDate.ToString("dd/MM/yyyy HH:mm:ss")}";
			//else
			//	TbListCreated.Content = string.Empty;

			//if (_list.UpdatedDate.HasValue)
			//	TbListUpdated.Content = $"{_list.UpdatedUser} - {_list.UpdatedDate.Value.ToString("dd/MM/yyyy HH:mm:ss")}";
			//else
			//	TbListUpdated.Content = string.Empty;

			LvListValuesRefresh();
		}
		private void ListRestore()
		{
			_list.Description = TbListDescription.Text;
		}
		private void ListSave()
		{
			this.Cursor = Cursors.Wait;

			ListRestore();

			var settings = Settings.GetInstance();
			if (_isListNew)
			{
				var listAddApi = new ListAddApi();
				var listAddRQ = new ListAddRQ
				{
					Description = _list.Description
				};
				var listAddRS = listAddApi.Post(listAddRQ);
				if (listAddRS.Status == "Ok" || listAddRS.Response.Status == ResponseStatus.Success)
					_list.ListId = listAddRS.Response.ListId;
				else
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}
			else
			{
				var listUpdApi = new ListUpdApi();
				var listUpdRQ = new ListUpdRQ
				{
					ListId = _list.ListId,
					Description = _list.Description
				};
				var listUpdRS = listUpdApi.Post(listUpdRQ);
				if (listUpdRS.Status != "Ok" || listUpdRS.Response.Status != ResponseStatus.Success)
				{
					MainOpacity(0.5d);
					Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
					MainOpacity(1d);
				}
			}

			_isListNew = false;
			TbValues.Visibility = Visibility.Visible;
			_isListChanged = true;
			this.Cursor = Cursors.Arrow;
		}

		private void ListDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					Buttons.OkClick.DeRegisterHandler(ehListOk);
					Buttons.CancelClick.DeRegisterHandler(ehListCancel);
					Buttons.ApplyClick.DeRegisterHandler(ehListApply);
					Buttons.ApplyEnabled.DeRegisterObject(ListPanel1);
					if (_isListChanged)
						LvListsRefresh(_list.ListId);
					ListPanel1.Visibility = Visibility.Visible;
					ListPanel2.Visibility = Visibility.Collapsed;
					TbList.IsSelected = true;
					break;
				case 2:
					Buttons.OkClick.RegisterHandler(ehListOk);
					Buttons.CancelClick.RegisterHandler(ehListCancel);
					Buttons.ApplyClick.RegisterHandler(ehListApply);
					Buttons.ApplyEnabled.RegisterObject(ListPanel1);
					Buttons.ApplyEnabled.SetValue(ListPanel1, false);
					ListPanel1.Visibility = Visibility.Collapsed;
					ListPanel2.Visibility = Visibility.Visible;
					ListValueDisplayPanel(1);
					break;
			}
		}

		private void ListPanel2_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtListOk_Click(Buttons, null);
					break;
				case Key.Escape:
					BtListCancel_Click(Buttons, null);
					break;
			}
		}
		private void ListPanel2_TextChanged(object sender, TextChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(ListPanel1, true);
		}
		private void ListPanel2_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(ListPanel1, true);
		}

		protected class ListItem
		{
			public Guid ListId { get; set; }
			public string Description { get; set; }
		}

		#endregion

		#region List Values
		private void LvListValuesRefresh()
		{
			LvListValuesRefresh(-1);
		}
		private void LvListValuesRefresh(int sequence)
		{
			this.Cursor = Cursors.Wait;
			var settings = Settings.GetInstance();
			var listValueGetByIdApi = new ListValueGetByIdApi();
			var listValueGetByIdRQ = new ListValueGetByIdRQ { ListId = _list.ListId };
			var ListValueGetByIdRS = listValueGetByIdApi.Post(listValueGetByIdRQ);
			if (ListValueGetByIdRS.Status == "Ok" && ListValueGetByIdRS.Response.Status == ResponseStatus.Success)
			{
				var items = new List<ListValueItem>();
				if (ListValueGetByIdRS.Response.Values != null)
				{
					foreach (var item in ListValueGetByIdRS.Response.Values)
					{
						items.Add(new ListValueItem
						{
							Sequence = item.Sequence,
							Reference = item.Reference,
							Description = item.Description
						});
					}
				}
				LvListValues.ItemsSource = items;
			}

			if (sequence != -1)
			{
				foreach (var item in LvListValues.Items)
				{
					if (((ListValueItem)item).Sequence == sequence)
					{
						LvListValues.SelectedItem = item;
						break;
					}
				}
			}
			LvListValues_SelectionChanged(LvListValues, null);
			this.Cursor = Cursors.Arrow;
		}
		private void LvListValues_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			BtListValueUp.IsEnabled = false;
			BtListValueDown.IsEnabled = false;
			if (LvListValues.SelectedItems.Count > 0)
			{
				BtListValueEdit.IsEnabled = true;
				BtListValueDelete.IsEnabled = true;
				if (LvListValues.Items.Count > 1 && LvListValues.SelectedIndex != 0)
					BtListValueUp.IsEnabled = true;
				if (LvListValues.Items.Count > 1 && LvListValues.SelectedIndex != LvListValues.Items.Count - 1)
					BtListValueDown.IsEnabled = true;
			}
			else
			{
				BtListValueEdit.IsEnabled = false;
				BtListValueDelete.IsEnabled = false;
			}
		}
		private void LvListValues_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			BtListValueEdit_Click(BtListValueEdit, new RoutedEventArgs());
		}

		private void BtListValueAdd_Click(object sender, RoutedEventArgs e)
		{
			_isListValueNew = true;
			_listValue = new ListValueItem
			{
				Reference = string.Empty,
				Description = string.Empty
			};
			ListValueLoad();
			ListValueDisplayPanel(2);
		}
		private void BtListValueEdit_Click(object sender, RoutedEventArgs e)
		{
			_isListValueNew = false;
			if (LvListValues.SelectedItems.Count > 0)
			{
				_listValue = (ListValueItem)LvListValues.SelectedItem;
				ListValueLoad();
				ListValueDisplayPanel(2);
			}

		}
		private void BtListValueDelete_Click(object sender, RoutedEventArgs e)
		{
			if (LvListValues.SelectedItems.Count > 0)
			{
				_listValues = new List<ListValueItem>();
				_listValue = (ListValueItem)LvListValues.SelectedItem;
				var sequence = -1;
				var located = false;
				foreach (var item in LvListValues.Items)
				{
					var value = (ListValueItem)item;
					if (value.Sequence != _listValue.Sequence)
						_listValues.Add(value);
					else
						located = true;

					if (!located)
						sequence = value.Sequence;
				}
				_isListValueNew = false;
				ListValueSave();
				LvListValuesRefresh(sequence);
			}
		}
		private void BtListValueUp_Click(object sender, RoutedEventArgs e)
		{
			if (LvListValues.SelectedItems.Count > 0)
			{
				_listValues = new List<ListValueItem>();
				_listValue = (ListValueItem)LvListValues.SelectedItem;
				foreach (var item in LvListValues.Items)
				{
					var value = (ListValueItem)item;
					if (value.Sequence == _listValue.Sequence)
					{
						_listValues[_listValues.Count - 1].Sequence++;
						value.Sequence--;
					}
					_listValues.Add(value);
				}
				_listValues = _listValues.OrderBy(i => i.Sequence).ToList();
				_isListValueNew = false;
				ListValueSave();
				LvListValuesRefresh(_listValue.Sequence);
			}
		}
		private void BtListValueDown_Click(object sender, RoutedEventArgs e)
		{
			if (LvListValues.SelectedItems.Count > 0)
			{
				_listValues = new List<ListValueItem>();
				_listValue = (ListValueItem)LvListValues.SelectedItem;
				var located = false;
				foreach (var item in LvListValues.Items)
				{
					var value = (ListValueItem)item;
					if (located)
					{
						located = false;
						value.Sequence--;

					}
					if (value.Sequence == _listValue.Sequence)
					{
						located = true;
						value.Sequence++;
					}
					_listValues.Add(value);
				}
				_listValues = _listValues.OrderBy(i => i.Sequence).ToList();
				_isListValueNew = false;
				ListValueSave();
				LvListValuesRefresh(_listValue.Sequence);
			}
		}
		private void BtListValueRefresh_Click(object sender, RoutedEventArgs e)
		{
			if (LvListValues.SelectedItems.Count > 0)
				LvListValuesRefresh(((ListValueItem)LvListValues.SelectedItem).Sequence);
			else
				LvListValuesRefresh();
		}

		private void BtListValueOk_Click(object sender, RoutedEventArgs e)
		{
			if (ListValueCheck())
			{
				_listValues = new List<ListValueItem>();
				foreach (var item in LvListValues.Items)
					_listValues.Add((ListValueItem)item);

				ListValueRestore();
				ListValueSave();
				ListValueDisplayPanel(1);
			}
		}
		private void BtListValueCancel_Click(object sender, RoutedEventArgs e)
		{
			ListValueDisplayPanel(1);
		}
		private void BtListValueApply_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				ListValueSave();
				//if (CompanyFieldCheck())
				//	if (CompanyFieldSave(_company))
				Buttons.ApplyEnabled.SetValue(PanelListValue1, false);
			}
			catch (Exception ex)
			{
				//MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

		}

		private bool ListValueCheck()
		{
			if (string.IsNullOrEmpty(TbListValueReference.Text))
			{
				MainOpacity(0.5d);
				Message.ShowWindow("El campo referencia es obligatorio.", Message.MessageType.Ok);
				MainOpacity(1d);
				TbListValueReference.Focus();
				return false;
			}

			if (string.IsNullOrEmpty(TbListValueDescription.Text))
			{
				MainOpacity(0.5d);
				Message.ShowWindow("El campo valor es obligatorio.", Message.MessageType.Ok);
				MainOpacity(1d);
				TbListValueDescription.Focus();
				return false;
			}

			return true;
		}
		private void ListValueLoad()
		{
			TbListValueReference.Text = _listValue.Reference;
			TbListValueDescription.Text = _listValue.Description;
		}
		private void ListValueRestore()
		{
			_listValue.Reference = TbListValueReference.Text;
			_listValue.Description = TbListValueDescription.Text;
		}
		private void ListValueSave()
		{
			this.Cursor = Cursors.Wait;

			var settings = Settings.GetInstance();
			var listValueUpdApi = new ListValueUpdApi();
			var listValueUpdRQ = new ListValueUpdRQ
			{
				ListId = _list.ListId,
				Values = new List<ListValue>()
			};
			var sequence = 0;
			foreach (var value in _listValues)
			{
				listValueUpdRQ.Values.Add(new ListValue
				{
					Sequence = sequence++,
					Reference = value.Reference,
					Description = value.Description
				});
			}
			if (_isListValueNew)
			{
				listValueUpdRQ.Values.Add(new  ListValue
				{
					Sequence = sequence,
					Reference = _listValue.Reference,
					Description = _listValue.Description
				});
			}

			var listValueUpdRS = listValueUpdApi.Post(listValueUpdRQ);
			if (listValueUpdRS.Status == "Ok" && listValueUpdRS.Response.Status == ResponseStatus.Success)
			{
				if (_isListValueNew)
					LvListValuesRefresh(sequence);
				else
					BtListValueRefresh_Click(BtListValueRefresh, new RoutedEventArgs());
			}
			else
			{
				MainOpacity(0.5d);
				Message.ShowWindow("Ha ocurrido un error en la transacción.", Message.MessageType.Ok);
				MainOpacity(1d);
			}

			this.Cursor = Cursors.Arrow;
		}

		private void ListValueDisplayPanel(int panel)
		{
			switch (panel)
			{
				case 1:
					Buttons.OkClick.DeRegisterHandler(ehListValueOk);
					Buttons.CancelClick.DeRegisterHandler(ehListValueCancel);
					Buttons.ApplyClick.DeRegisterHandler(ehListValueApply);
					Buttons.ApplyEnabled.DeRegisterObject(PanelListValue1);
					TbList.IsEnabled = true;
					PanelListValue1.Visibility = Visibility.Visible;
					PanelListValue2.Visibility = Visibility.Collapsed;
					break;
				case 2:
					Buttons.OkClick.RegisterHandler(ehListValueOk);
					Buttons.CancelClick.RegisterHandler(ehListValueCancel);
					Buttons.ApplyClick.RegisterHandler(ehListValueApply);
					Buttons.ApplyEnabled.RegisterObject(PanelListValue1);
					Buttons.ApplyEnabled.SetValue(PanelListValue1, false);
					TbList.IsEnabled = false;
					PanelListValue1.Visibility = Visibility.Collapsed;
					PanelListValue2.Visibility = Visibility.Visible;
					break;
			}
		}

		private void PanelListValue2_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.Key)
			{
				case Key.Enter:
					BtListValueOk_Click(Buttons, null);
					break;
				case Key.Escape:
					BtListValueCancel_Click(Buttons, null);
					break;
			}
		}
		private void PanelListValue2_TextChanged(object sender, TextChangedEventArgs e)
		{
			Buttons.ApplyEnabled.SetValue(PanelListValue1, true);
		}

		protected class ListValueItem
		{
			public int Sequence { get; set; }
			public string Reference { get; set; }
			public string Description { get; set; }
		}

		#endregion
	}
}
