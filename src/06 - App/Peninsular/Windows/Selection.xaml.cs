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
	/// Lógica de interacción para Selection.xaml
	/// </summary>
	public partial class Selection : Window
	{
		public enum Response { Ok, Cancel }
		public Response Return = Response.Cancel;

		public Selection()
		{
			InitializeComponent();
			this.Owner = App.Current.MainWindow;
		}

		private void BtOk_Click(object sender, RoutedEventArgs e)
		{
			Return = Response.Ok;
			this.Close();
		}

		private void BtCancel_Click(object sender, RoutedEventArgs e)
		{
			Return = Response.Cancel;
			this.Close();
		}
	}
}
