using System;

using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.OS;
using Symbol.XamarinEMDK;
using Symbol.XamarinEMDK.Barcode;
using System.Collections.Generic;
using Android.Widget;
using System.Threading;

namespace Picking.Droid
{
    [Activity(Label = "Picking", Icon = "@mipmap/icon", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity, EMDKManager.IEMDKListener
    {
        private EMDKManager emdkManager = null;
        private BarcodeManager barcodeManager = null;
        private Scanner scanner = null;
        private bool isContinuousMode = false;
        private bool isContinuousModeSaved = false;
        private IList<ScannerInfo> scannerList = null;
        private string statusString = String.Empty;
        private bool isScannerStatus = false;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);
            LoadApplication(new App());

            var zebra = Zebra.GetInstance();
            EMDKResults results = EMDKManager.GetEMDKManager(Application.Context, this);
            if (results.StatusCode != EMDKResults.STATUS_CODE.Success)
                zebra.Status = "Status: EMDKManager object creation failed.";
            else
                zebra.Status = "Status: EMDKManager object creation succeeded.";
			zebra.ExternalStorageDirectory = Android.OS.Environment.ExternalStorageDirectory.Path;

            Xamarin.Forms.Device.StartTimer(new TimeSpan(0, 0, 0, 0, 100), () =>
            {
                Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    if (zebra.Enabled && !isScannerStatus)
                    {
                        DeInitScanner();
                        InitScanner();
                        SetTrigger();
                        SetDecoders();
                        StartScan();
                    }
                    else if (!zebra.Enabled && isScannerStatus)
                        StopScan();
                });
                return true;
            });
        }
        protected override void OnDestroy()
        {
            base.OnDestroy();

            DeInitScanner();
            if (barcodeManager != null)
            {
                barcodeManager.Connection -= BarcodeManager_Connection;
                barcodeManager = null;
            }
            if (emdkManager != null)
            {
                emdkManager.Release();
                emdkManager = null;
            }
        }
        protected override void OnPause()
        {
            base.OnPause();

            isContinuousModeSaved = isContinuousMode;
            isContinuousMode = false;
            DeInitScanner();

            if (barcodeManager != null)
            {
                barcodeManager.Connection -= BarcodeManager_Connection;
                barcodeManager = null;
                scannerList = null;
            }
            if (emdkManager != null)
            {
                emdkManager.Release(EMDKManager.FEATURE_TYPE.Barcode);
            }
        }
        protected override void OnResume()
        {
            base.OnResume();

            isContinuousMode = isContinuousModeSaved;
            if (emdkManager != null)
            {
                try
                {
                    barcodeManager = (BarcodeManager)emdkManager.GetInstance(EMDKManager.FEATURE_TYPE.Barcode);

                    if (barcodeManager != null)
                        barcodeManager.Connection += BarcodeManager_Connection;

                    EnumerateScanners();

                    var zebra = Zebra.GetInstance();
                    if (zebra.Enabled)
                    {
                        DeInitScanner();
                        InitScanner();
                        SetTrigger();
                        SetDecoders();
                        StartScan();
                    }
                }
                catch (Exception e)
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = "Status: BarcodeManager object creation failed.";
                    Console.WriteLine("Exception: " + e.StackTrace);
                }
            }
        }

        #region Zebra Scanner
        #region IEMDKListener Members

        public void OnClosed()
        {
            if (emdkManager != null)
            {
                if (barcodeManager != null)
                {
                    barcodeManager.Connection -= BarcodeManager_Connection;
                    barcodeManager = null;
                }
                emdkManager.Release();
                emdkManager = null;
            }

            var zebra = Zebra.GetInstance();
            zebra.Status = "Status: EMDK closed unexpectedly! Please close and restart the application.";
        }
        public void OnOpened(EMDKManager emdkManagerInstance)
        {
            this.emdkManager = emdkManagerInstance;

            try
            {
                barcodeManager = (BarcodeManager)emdkManager.GetInstance(EMDKManager.FEATURE_TYPE.Barcode);

                if (barcodeManager != null)
                    barcodeManager.Connection += BarcodeManager_Connection;

                EnumerateScanners();
            }
            catch (Exception e)
            {
                var zebra = Zebra.GetInstance();
                zebra.Status = "Status: BarcodeManager object creation failed.";
                Console.WriteLine("Exception:" + e.StackTrace);
            }
        }

        void BarcodeManager_Connection(object sender, BarcodeManager.ScannerConnectionEventArgs e)
        {
            string status;
            string scannerName = "";

            ScannerInfo scannerInfo = e.P0;
            BarcodeManager.ConnectionState connectionState = e.P1;

            string statusBT = connectionState.ToString();
            string scannerNameBT = scannerInfo.FriendlyName;

            if (scannerName.ToLower().Equals(scannerNameBT.ToLower()))
            {
                status = "Status: " + scannerNameBT + ":" + statusBT;
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = status;

                });

                if (connectionState == BarcodeManager.ConnectionState.Connected)
                {
                    isContinuousMode = isContinuousModeSaved;
                    DeInitScanner();
                    InitScanner();
                    SetTrigger();
                    SetDecoders();
                }

                if (connectionState == BarcodeManager.ConnectionState.Disconnected)
                {
                    isContinuousModeSaved = isContinuousMode;
                    isContinuousMode = false;
                    DeInitScanner();
                }
                status = "Status: " + scannerNameBT + ":" + statusBT;
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = status;

                });
            }
            else
            {
                status = "Status: " + statusString + " " + scannerNameBT + ":" + statusBT;
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = status;

                });
            }
        }

        #endregion

        private void InitScanner()
        {
            if (scanner == null)
            {
                if ((scannerList != null) && (scannerList.Count > 0))
                    scanner = barcodeManager.GetDevice(scannerList[1]);
                else
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = "Status: Failed to get the specified scanner device! Please close and restart the application.";
                    return;
                }

                if (scanner != null)
                {
                    scanner.Data += Scanner_Data;
                    scanner.Status += Scanner_Status;

                    try
                    {
                        scanner.Enable();
                    }
                    catch (ScannerException e)
                    {
                        var zebra = Zebra.GetInstance();
                        zebra.Status = "Status: " + e.Message;
                        Console.WriteLine(e.StackTrace);
                    }
                }
                else
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = "Status: Failed to initialize the scanner device.";
                }
            }
        }
        private void DeInitScanner()
        {
            if (scanner != null)
            {
                try
                {
                    scanner.CancelRead();
                    scanner.Disable();
                }
                catch (ScannerException e)
                {
                    Console.WriteLine(e.StackTrace);
                }

                scanner.Data -= Scanner_Data;
                scanner.Status -= Scanner_Status;

                try
                {
                    scanner.Release();
                }
                catch (ScannerException e)
                {
                    Console.WriteLine(e.StackTrace);
                }

                scanner = null;
            }
        }
        private void SetTrigger()
        {
            if (scanner == null)
            {
                InitScanner();
            }

            if (scanner != null)
            {
                scanner.TriggerType = Scanner.TriggerTypes.Hard;
                //    switch (triggerIndex)
                //{
                //    case 0: // Selected "HARD"
                //        scanner.TriggerType = Scanner.TriggerTypes.Hard;
                //        break;
                //    case 1: // Selected "SOFT"
                //        scanner.TriggerType = Scanner.TriggerTypes.SoftAlways;
                //        break;
                //    default:
                //        break;
                //}
            }
        }
        private void SetDecoders()
        {
            //if (scanner == null)
            //{
            //    InitScanner();
            //}

            //if ((scanner != null) && (scanner.IsEnabled))
            //{
            //    try
            //    {
            //        // Config object should be taken out before changing.
            //        ScannerConfig config = scanner.GetConfig();

            //        // Set EAN8
            //        config.DecoderParams.Ean8.Enabled = checkBoxEAN8.Checked;

            //        // Set EAN13
            //        config.DecoderParams.Ean13.Enabled = checkBoxEAN13.Checked;

            //        // Set Code39
            //        config.DecoderParams.Code39.Enabled = checkBoxCode39.Checked;

            //        // Set Code128
            //        config.DecoderParams.Code128.Enabled = checkBoxCode128.Checked;

            //        // Should be assigned back to the property to get the changes to the lower layers.
            //        scanner.SetConfig(config);
            //    }
            //    catch (ScannerException e)
            //    {
            //        textViewStatus.Text = "Status: " + e.Message;
            //        Console.WriteLine(e.StackTrace);
            //    }
            //}
        }

        private void Scanner_Status(object sender, Scanner.StatusEventArgs e)
        {
            StatusData statusData = e.P0;
            StatusData.ScannerStates state = e.P0.State;

            if (state == StatusData.ScannerStates.Idle)
            {
                statusString = "Status: " + statusData.FriendlyName + " is enabled and idle...";
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = statusString;

                });

                if (isContinuousMode)
                {
                    try
                    {
                        // An attempt to use the scanner continuously and rapidly (with a delay < 100 ms between scans) 
                        // may cause the scanner to pause momentarily before resuming the scanning. 
                        // Hence add some delay (>= 100ms) before submitting the next read.
                        try
                        {
                            Thread.Sleep(100);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.StackTrace);
                        }

                        scanner.Read();
                    }
                    catch (ScannerException ex)
                    {
                        statusString = "Status: " + ex.Message;
                        RunOnUiThread(() =>
                        {
                            var zebra = Zebra.GetInstance();
                            zebra.Status = statusString;

                        });
                        Console.WriteLine(ex.StackTrace);
                    }
                    catch (NullReferenceException ex)
                    {
                        statusString = "Status: An error has occurred.";
                        RunOnUiThread(() =>
                        {
                            var zebra = Zebra.GetInstance();
                            zebra.Status = statusString;

                        });
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }

            if (state == StatusData.ScannerStates.Waiting)
            {
                statusString = "Status: Scanner is waiting for trigger press...";
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = statusString;
                });
            }

            if (state == StatusData.ScannerStates.Scanning)
            {
                statusString = "Status: Scanning...";
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = statusString;
                });
            }

            if (state == StatusData.ScannerStates.Disabled)
            {
                statusString = "Status: " + statusData.FriendlyName + " is disabled.";
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = statusString;
                });
            }

            if (state == StatusData.ScannerStates.Error)
            {
                statusString = "Status: An error has occurred.";
                RunOnUiThread(() =>
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = statusString;
                });
            }
        }
        private void Scanner_Data(object sender, Scanner.DataEventArgs e)
        {
            ScanDataCollection scanDataCollection = e.P0;

            if ((scanDataCollection != null) && (scanDataCollection.Result == ScannerResults.Success))
            {
                IList<ScanDataCollection.ScanData> scanData = scanDataCollection.GetScanData();

                foreach (ScanDataCollection.ScanData data in scanData)
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Data = data.Data;
                }
            }
        }

        private void EnumerateScanners()
        {
            if (barcodeManager != null)
            {
                int spinnerIndex = 0;
                List<string> friendlyNameList = new List<string>();

                scannerList = barcodeManager.SupportedDevicesInfo;

                if ((scannerList != null) && (scannerList.Count > 0))
                {
                    foreach (ScannerInfo scnInfo in scannerList)
                    {
                        friendlyNameList.Add(scnInfo.FriendlyName);
                        ++spinnerIndex;
                    }
                    var zebra = Zebra.GetInstance();
                    zebra.Status = "Status: " + "Scanner not there .";
                }
                else
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = "Status: Failed to get the list of supported scanner devices! Please close and restart the application.";
                }

                ArrayAdapter<string> spinnerAdapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleSpinnerItem, friendlyNameList);
                spinnerAdapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);
            }
        }
        
        private void StartScan()
        {
            isScannerStatus = true;
            if (scanner == null)
            {
                InitScanner();
            }

            if (scanner != null)
            {
                try
                {
                    if (scanner.IsEnabled)
                    {
                        var zebra = Zebra.GetInstance();
                        isContinuousMode = zebra.IsContinuousMode;
                        scanner.Read();
                        //RunOnUiThread(() => EnableUIControls(false));
                    }
                    else
                    {
                        var zebra = Zebra.GetInstance();
                        zebra.Status = "Status: Scanner is not enabled";
                    }
                }
                catch (ScannerException ex)
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = "Status: " + ex.Message;
                    Console.WriteLine(ex.StackTrace);
                }
            }
        }
        private void StopScan()
        {
            isScannerStatus = false;

            if (scanner != null)
            {
                try
                {
                    isContinuousMode = false;
                    scanner.CancelRead();
                    //RunOnUiThread(() => EnableUIControls(true));
                }
                catch (ScannerException ex)
                {
                    var zebra = Zebra.GetInstance();
                    zebra.Status = "Status: " + ex.Message;
                    Console.WriteLine(ex.StackTrace);
                }
            }
        }
        #endregion

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}
