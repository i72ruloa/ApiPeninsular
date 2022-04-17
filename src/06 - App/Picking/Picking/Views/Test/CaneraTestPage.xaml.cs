using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Plugin.Media;
using Plugin.Media.Abstractions;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Picking.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CaneraTestPage : ContentPage
    {
        public CaneraTestPage()
        {
            InitializeComponent();
        }

        private async void BtnPhoto_Clicked(object sender, EventArgs e)
        {
            try
            {
                var opciones_almacenamiento = new StoreCameraMediaOptions
                {
                    SaveToAlbum = false,
                    Name = "Mifoto.jpg"
                };

                var foto = await CrossMedia.Current.TakePhotoAsync(opciones_almacenamiento);
                Image.Source = ImageSource.FromStream(() =>
                {
                    var stream = foto.GetStream();
                    foto.Dispose();
                    return stream;

                });
            }
            catch (Exception ex)
            {
                var test = string.Empty;
            }
        }
        private async void BtnGalery_Clicked(object sender, EventArgs e)
        {
            if (CrossMedia.Current.IsTakeVideoSupported)
            {
                var imagen = await CrossMedia.Current.PickPhotoAsync();
                if (imagen != null)
                {
                    Image.Source = ImageSource.FromStream(() =>
                    {
                        var stream = imagen.GetStream();
                        imagen.Dispose();
                        return stream;
                    });
                }
            }
        }
    }
}
