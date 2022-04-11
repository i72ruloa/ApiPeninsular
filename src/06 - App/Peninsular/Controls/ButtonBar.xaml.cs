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

namespace Peninsular.Controls
{
	/// <summary>
	/// Lógica de interacción para ButtonBar.xaml
	/// </summary>
	public partial class ButtonBar : UserControl
	{
		public EventHandlerStack OkClick { get; private set; }
		public EventHandlerStack CancelClick { get; private set; }
		public EventHandlerStack ApplyClick { get; private set; }

		public ObjectValueStack<bool> ApplyEnabled { get; private set; }

		public ButtonBar()
		{
			InitializeComponent();

			// Event Stack
			OkClick = new EventHandlerStack();
			CancelClick = new EventHandlerStack();
			ApplyClick = new EventHandlerStack();

			BtOk.Click += OkClick.EventHandlerDelegate;
			BtCancel.Click += CancelClick.EventHandlerDelegate;
			BtApply.Click += ApplyClick.EventHandlerDelegate;

			//Object Value Stack

			ApplyEnabled = new ObjectValueStack<bool>((sender, value) =>
			{
				BtApply.IsEnabled = value;
			}, false);
		}

	}
}
