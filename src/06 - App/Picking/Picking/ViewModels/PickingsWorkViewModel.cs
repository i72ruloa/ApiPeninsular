using Peninsular.Api.Client.Api;
using Peninsular.Api.Client.Models;
using Peninsular.Api.Client.Models.Zebra;
using Picking.Models;
using Picking.Views;
using Plugin.Media;
using Plugin.Media.Abstractions;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class PickingsWorkViewModel : BaseViewModel
	{
		public Command Report { get; }
		public Command Check { get; }
		public Command Pictures { get; }
		public Command Close { get; }
		public Command Delete { get; }

		private string itemId;
		private string transporter;
		private string plate;
		private string nif;
		private string quantity;
		private string reported;

		private Models.Picking _picking;

		public string Transporter
		{
			get => transporter;
			set => SetProperty(ref transporter, value);
		}
		public string Plate
		{
			get => plate;
			set => SetProperty(ref plate, value);
		}
		public string Nif
		{
			get => nif;
			set => SetProperty(ref nif, value);
		}
		public string Quantity
		{
			get => quantity;
			set => SetProperty(ref quantity, value);
		}
		public string Reported
		{
			get => reported;
			set => SetProperty(ref reported, value);
		}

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

		public PickingsWorkViewModel()
		{
			Report = new Command(OnReportClicked);
			Check = new Command(OnChecktClicked);
			Pictures = new Command(OnPicturesClicked);
			Close = new Command(OnCloseClicked);
			Delete = new Command(OnDeleteClicked);
		}

		private async void OnReportClicked(object obj)
		{
			_picking.Logs.Add(new PickingLog
			{
				Timestamp = DateTime.Now,
				Category = Peninsular.Api.Client.Models.Zebra.MessageCategory.Information,
				Text = "Abriendo reporte de picking."
			});
			await Shell.Current.GoToAsync($"{nameof(PickingsDeliveriesPage)}?{nameof(PickingsDeliveriesViewModel.ItemId)}={ItemId}");
		}
		private async void OnChecktClicked(object obj)
		{
			_picking.Logs.Add(new PickingLog
			{
				Timestamp = DateTime.Now,
				Category = Peninsular.Api.Client.Models.Zebra.MessageCategory.Information,
				Text = "Abriendo comprobación de camión."
			});

			await Shell.Current.GoToAsync($"{nameof(TicketsPage)}?{nameof(TicketsViewModel.ItemId)}={ItemId}");
		}
		private async void OnPicturesClicked(object obj)
		{
			try
			{
				_picking.Logs.Add(new PickingLog
				{
					Timestamp = DateTime.Now,
					Category = Peninsular.Api.Client.Models.Zebra.MessageCategory.Information,
					Text = "Abriendo cámara de fotos."
				});

				var opciones_almacenamiento = new StoreCameraMediaOptions
				{
					SaveToAlbum = false,
					Name = "MyPicture.jpg"
				};

				var foto = await CrossMedia.Current.TakePhotoAsync(opciones_almacenamiento);
				if (foto != null)
				{
					var stream = foto.GetStream();
					var ms = new MemoryStream();
					stream.CopyTo(ms);
					var bytes = ms.ToArray();
					if (_picking.Pictures == null)
						_picking.Pictures = new System.Collections.Generic.List<byte[]>();
					_picking.Pictures.Add(bytes);
					_picking.Status = Status.Changed;
				}
			}
			catch (Exception ex)
			{
			}
		}
		private async void OnCloseClicked(object obj)
		{
			var checkReported = true;
			var checkWeight = true;
			var picking = Pickings.GetPicking(Guid.Parse(itemId));
			var tickets = (from d in picking.Deliveries
						   from l in d.Lines
						   from t in l.Tickets
						   select t).ToList();
			foreach (var ticket in tickets)
			{
				if (!ticket.Scanned)
				{
					checkReported = false;
					break;
				}
				if (ticket.Trqt != ticket.Reported)
				{
					checkWeight = false;
					break;
				}
			}
			if (!checkReported)
			{
				await Shell.Current.DisplayAlert("Aviso", "El picking no puede cerrarse. No están reportados todos los tickets.", "Aceptar");
				return;
			}
			if (!checkWeight)
			{
				await Shell.Current.DisplayAlert("Aviso", "El picking no puede cerrarse. Los pesos reportados no coinciden con los de los tickets.", "Aceptar");
				return;
			}

			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea cerrar el picking?", "Si", "No");
			if (response)
			{
				_picking.Logs.Add(new PickingLog
				{
					Timestamp = DateTime.Now,
					Category = Peninsular.Api.Client.Models.Zebra.MessageCategory.Information,
					Text = "Picking cerrado."
				});

				var pickingCloseApi = new PickingCloseApi();
				var pickingCloseRQ = new PickingCloseRQ
				{
					Id_Picking = picking.Id,
					Reports = new System.Collections.Generic.List<Report>(),
					Pictures = new System.Collections.Generic.List<byte[]>(),
					Logs = new System.Collections.Generic.List<PickingLog>()
				};

				foreach (var ticket in tickets)
				{
					pickingCloseRQ.Reports.Add(new Report
					{
						Ticket = ticket.Bano,
						ReportTimestamp = ticket.Timestamp,
						ReportWeight = ticket.Reported
					});
				}

				//if (_picking.Pictures != null)
				//{ 
				//	foreach (var picture in _picking.Pictures)
				//		pickingCloseRQ.Pictures.Add(picture);
				//}

				if (_picking.Logs != null)
				{
					foreach (var log in _picking.Logs)
						pickingCloseRQ.Logs.Add(log);
				}

				var pickingCloseRs = pickingCloseApi.Post(pickingCloseRQ);
				if (pickingCloseRs.Status == "Ok" && pickingCloseRs.Response.Status == ResponseStatus.Success)
				{

					if (_picking.Pictures != null)
					{
						foreach (var picture in _picking.Pictures)
						{
							var pickingSetPictureApi = new PickingSetPictureApi();
							var pickingSetPictureRQ = new PickingSetPictureRQ { Id_Picking = picking.Id, Picture = picture };
							var pickingSetPictureRs = pickingSetPictureApi.Post(pickingSetPictureRQ);
							if (pickingSetPictureRs.Status != "Ok" || pickingSetPictureRs.Response.Status != ResponseStatus.Success)
							{
								await Shell.Current.DisplayAlert("Error", "Error en la transacción al subir la foto.", "Aceptar");
							}
						}
					}

					picking.Status = Status.Delete;
					Pickings.SaveInstance();
					await Shell.Current.Navigation.PopAsync();
				}
				else
				{
					await Shell.Current.DisplayAlert("Error", "Error en la transacción al cerrar el picking.", "Aceptar");
				}
			}

		}
		private async void OnDeleteClicked(object obj)
		{
			var response = await Shell.Current.DisplayAlert("Aviso", "¿Desea eliminar el picking?", "Si", "No");
			if (response)
			{
				var picking = Pickings.GetPicking(Guid.Parse(itemId));
				picking.Status = Status.Delete;
				Pickings.SaveInstance();
				await Shell.Current.Navigation.PopAsync();
			}
		}

		public async void LoadItemId(string itemId)
		{
			try
			{
				_picking = Pickings.GetPicking(Guid.Parse(itemId));
				if (_picking != null)
				{
					Transporter = _picking.Transporter;
					Plate = _picking.Plate;
					Nif = _picking.Nif;
					var t1ckets = (from d in _picking.Deliveries
								   from l in d.Lines
								   from t in l.Tickets
								   select t).ToList();
					Quantity = $"Total: {t1ckets.Sum(i => i.Trqt).ToString("###,###,##0")} Kg";
					Reported = $"Reportado: {t1ckets.Where(i => i.Scanned == true).Sum(i => i.Trqt).ToString("###,###,##0")} Kg";
				}
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
