using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Peninsular.UserControls
{
	/// <summary>
	/// Lógica de interacción para Home.xaml
	/// </summary>
	public partial class Home : UserControl
	{
		public Home()
		{
			InitializeComponent();

			var file = Path.Combine(Environment.CurrentDirectory + "\\Assets\\Icons", "Logo2.png");
			var biImg = new BitmapImage();
			var ms = new MemoryStream(File.ReadAllBytes(file));
			biImg.BeginInit();
			biImg.StreamSource = ms;
			biImg.EndInit();
			var imgSrc = biImg as ImageSource;
			ImLogo.Source = imgSrc;
		}
	}
}
