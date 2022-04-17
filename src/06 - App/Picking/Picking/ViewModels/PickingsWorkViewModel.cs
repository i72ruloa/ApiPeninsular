using Picking.Models;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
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
				}
			}
			catch (Exception)
			{
				Debug.WriteLine("Failed to Load Item");
			}
		}
	}
}
