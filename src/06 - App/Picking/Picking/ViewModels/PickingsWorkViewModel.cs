using Picking.Models;
using System;
using System.Diagnostics;
using System.Linq;
using Xamarin.Forms;

namespace Picking.ViewModels
{
	[QueryProperty(nameof(ItemId), nameof(ItemId))]
	public class PickingsWorkViewModel : BaseViewModel
	{
		private string itemId;
		private string transporter;
		private string plate;
		private string nif;
		private string quantity;
		private string reported;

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

		public async void LoadItemId(string itemId)
		{
			try
			{
				var picking = Pickings.GetPicking(Guid.Parse(itemId));
				if (picking != null)
				{
					Transporter = picking.Transporter;
					Plate = picking.Plate;
					Nif = picking.Nif;
					var quantity = (from d in picking.Deliveries
									from l in d.Lines
									from t in l.Tickets
									select t).Sum(i => i.Trqt);
					Quantity = $"Total: {quantity.ToString("###,###,##0")} Kg";
					Reported = $"0 Kg";
				}
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
