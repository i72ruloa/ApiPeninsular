using Agsw.Peninsular.Models.Pickings;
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
	/// Lógica de interacción para Requirements.xaml
	/// </summary>
	public partial class Requirements : Window
	{
		public Requirements(List<Requirement> requirements)
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;
			LvRequirements.ItemsSource = requirements;
		}

		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		public static void ShowWindow(List<Requirement> requirements)
		{
			var window = new Requirements(requirements);
			window.ShowDialog();
		}
	}
}
