using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Picking.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SignatureTestPage : ContentPage
    {
        public SignatureTestPage()
        {
            InitializeComponent();

            signature.CaptionText = "Firme en el recuadro";
            signature.ClearLabel.Text = "Limpiar";
        }

        private async void BtnSubmit_Clicked(object sender, EventArgs e)
        {
            try
            {
                var image = await signature.GetImageStreamAsync(SignaturePad.Forms.SignatureImageFormat.Png);
                var mStream = (MemoryStream)image;
                byte[] data = mStream.ToArray();
                string base64Val = Convert.ToBase64String(data);
                lblBase64Value.Text = base64Val;
                imgSignature.Source = ImageSource.FromStream(() => mStream);

            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message.ToString(), "Ok");
            }
        }
    }
}