using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class TicketsViewModel : BaseViewModel
	{
		private string itemId;
		private Models.Ticket _selectedItem;
		private Models.Picking _picking;
		private List<Models.Ticket> _tickets;
		private string _showStatus;
		private bool _isLive = false;

		private string packages;

		public ObservableCollection<Models.Ticket> Items { get; }
		public Command LoadItemsCommand { get; }
		public Command<Models.Ticket> ItemTapped { get; }

		public string ItemId
		{
			get
			{
				return itemId;
			}
			set
			{
				itemId = value;
				LoadItemId(value);
			}
		}
		public Models.Ticket SelectedItem
		{
			get => _selectedItem;
			set
			{
				SetProperty(ref _selectedItem, value);
				OnItemSelected(value);
			}
		}
		public string Packages
		{
			get => packages;
			set => SetProperty(ref packages, value);
		}

		public TicketsViewModel()
		{
			Title = "Comprobación";
			Items = new ObservableCollection<Models.Ticket>();
			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			ItemTapped = new Command<Models.Ticket>(OnItemSelected);

			_isLive = true;
			var zebra = Zebra.GetInstance();
			zebra.Data = string.Empty;

			Device.StartTimer(new TimeSpan(0, 0, 0, 0, 100), () =>
			{
				Device.BeginInvokeOnMainThread(async () =>
				{
					zebra = Zebra.GetInstance();
					if (zebra.Enabled)
					{
						if (!string.IsNullOrEmpty(zebra.Data))
						{
							var result = RetrieveScan(zebra.Data.Split((char)0x1d).ToList());

							if (result.Item3 == false)
							{

								if (string.IsNullOrEmpty(result.Item1))
									result = RetrieveScan(zebra.Data.Split('|').ToList());

								if (CheckTicket(result.Item1, result.Item2))
									await ExecuteLoadItemsCommand();
								else
								{
									zebra.Enabled = false;
									await Shell.Current.DisplayAlert("Aviso", $"El ticket {result.Item1} no pertenece a este picking.", "Ok");
									zebra.Enabled = true;
								}
							}
							else
							{
								zebra.Enabled = false;
								var response = await Shell.Current.DisplayAlert("Aviso", $"El ticket {result.Item1} no cumple el formato del QR. ¡CONTACTE CON CALIDAD!", "Entendido", "No entendido");
								zebra.Enabled = true;
							}
							zebra.Data = string.Empty;
						}
					}
				});
				return _isLive;
			});
		}

		private Tuple<string, int , bool> RetrieveScan(List<string> scanTexts)
		{
			var ticket = string.Empty;
			var _bano = string.Empty;
			var quantity = 0;
			var reference = string.Empty;
			var provider = string.Empty;
			var colada = string.Empty;
			var errorQr = false;

			foreach (var scanText in scanTexts)
			{
				if (!string.IsNullOrEmpty(scanText))
				{
					if (scanText.Substring(0, 1) == "S")
					{
						ticket = scanText.Substring(1);
						_bano = scanText.Substring(1,6);
					}
					if (scanText.Substring(0, 1) == "P")
						reference = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "T")
						colada = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "V")
						provider = scanText.Substring(1);
					if (scanText.Substring(0, 1) == "Q")
						int.TryParse(scanText.Substring(1), out quantity);

					//if (!string.IsNullOrEmpty(ticket) && quantity != 0)
					//	break;
				}
			}

			// Conrola que los ticket tienen una codigo QR correcto.
			if (ticket == string.Empty || colada == string.Empty || provider == string.Empty || quantity == 0)
				errorQr = true;
			//Controlo referencia si cliente es Orkli
			var result  = _tickets.Find(x => x.Bano == _bano);
			if (result != null && result.Cuno == 2000074 && reference == string.Empty)
			{
				errorQr = true;
			}

			//return Tuple.Create("981349", 1021);
			return Tuple.Create(ticket, quantity, errorQr);
		}
		private bool CheckTicket(string ticket, int weight)
		{
			var ret = false;
			foreach (var item in _tickets)
			{
				if (item.Bano.Trim() == ticket.Trim())
				{
					item.Scanned = true;
					item.Reported = weight;
					item.Timestamp = DateTime.Now;
					
					ret = true;
					_picking.Status = Status.Changed;
					break;
				}
			}

			var settings = Settings.GetInstance();
			if (settings.Autosave == 0)
				Settings.SaveInstance();

			return ret;
		}

		async Task ExecuteLoadItemsCommand()
		{
			IsBusy = true;

			try
			{
				Items.Clear();

				var readed = 0;
				var total = 0;
				foreach (var ticket in _tickets)
				{
					if (ticket.Scanned) readed++;
					total++;

					if (_showStatus != "Pendientes" && ticket.Scanned) continue;

					Items.Add(new Models.Ticket
					{
						Bano = ticket.Bano,
						Bref = ticket.Bref,
						Trqt = ticket.Trqt,
						Rprt = ticket.Reported.ToString("###,###,##0"),
						Scanned = ticket.Scanned
					});
				}

				Packages = $"Bultos leidos {readed} de {total}";
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex);
			}
			finally
			{
				IsBusy = false;
			}
		}

		public void OnAppearing()
		{
			IsBusy = true;
			SelectedItem = null;
			var zebra = Zebra.GetInstance();
			zebra.Enabled = true;
		}
		public void OnDisappearing()
		{
			var zebra = Zebra.GetInstance();
			zebra.Enabled = false;
			_isLive = false;
		}

		public async void OnShow(string status)
		{
			_showStatus = status;
			await ExecuteLoadItemsCommand();
		}

		async void OnItemSelected(Models.Ticket item)
		{
			if (item == null)
				return;
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				_picking = Pickings.GetPicking(Guid.Parse(itemId));
				_tickets = (from d in _picking.Deliveries
							from l in d.Lines
							from t in l.Tickets
							select t).ToList();
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}

	}
}
