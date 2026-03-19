using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
// UI 更新
namespace ZFO01_UI
{
    public enum LampState
    {
        Yellow = 0,
        Green = 1,
        Red = 2
    }

    public sealed class LampPalette
    {
        public Image Yellow { get; }
        public Image Green { get; }
        public Image Red { get; }

        public LampPalette(Image yellow, Image green, Image red)
        {
            Yellow = yellow ?? throw new ArgumentNullException(nameof(yellow));
            Green = green ?? throw new ArgumentNullException(nameof(green));
            Red = red ?? throw new ArgumentNullException(nameof(red));
        }

        public Image Get(LampState state)
        {
            switch (state)
            {
                case LampState.Green: return Green;
                case LampState.Red: return Red;
                default: return Yellow;
            }
        }
    }

    public sealed class UiUpdater
    {
        private readonly Control _invoker;
        private readonly Label _labRealTime;
        private readonly RichTextBox _log;

        private readonly Button _btnIPCConnect;
        private readonly Button _btnIPCDisconnect;
        private readonly Button _btnPCSConnect;
        private readonly Button _btnPCSDisconnect;

        private readonly PictureBox _pbIpcHeart;
        private readonly PictureBox _pbSbmsHeart;

        private readonly TextBox _txtFBStatus;
        private readonly TextBox _txtActiveI;
        private readonly TextBox _txtTotalI;
        private readonly TextBox _txtPCSMode;
        private readonly TextBox _txtPCSPower;
        private readonly TextBox _txtPCSFreqRef;
        private readonly TextBox _txtPCSFreqSupply;
        private readonly TextBox _txtPCSTemp;
        private readonly TextBox _txtPCSDCLineV;
        private readonly TextBox _txtPCSFault;
        private readonly TextBox _txtPCSLineV;

        private readonly TextBox _txtIPCIP;
        private readonly TextBox _txtIPCPort;
        private readonly TextBox _txtPCSIP;
        private readonly TextBox _txtPCSPort;

        private readonly TextBox _txtUPSOutput_V;
        private readonly TextBox _txtUPSOutput_I;
        private readonly TextBox _txtUPSOutput_P;
        private readonly TextBox _txtUPSInput_V;
        private readonly TextBox _txtUPSBat_V;
        private readonly TextBox _txtUPSsoc;
        private readonly TextBox _txtUPSOutput_Load;
        private readonly TextBox _txtUPSRemainTime;

        private readonly Dictionary<string, LampPalette> _palettes =
            new Dictionary<string, LampPalette>(StringComparer.OrdinalIgnoreCase);

        private sealed class RackTargets
        {
            public TextBox Soc;
            public TextBox Soh;
            public TextBox VMax;
            public TextBox VMin;
            public TextBox TMax;
            public TextBox TMin;
        }

        private readonly Dictionary<int, RackTargets> _rackTargets =
            new Dictionary<int, RackTargets>();

        public UiUpdater(
            Control invoker,
            Label labRealTime,
            RichTextBox log,
            Button btnIPCConnect,
            Button btnIPCDisconnect,
            Button btnPCSConnect,
            Button btnPCSDisconnect,
            PictureBox pbIpcHeart,
            PictureBox pbSbmsHeart,
            TextBox txtIPCIP,
            TextBox txtIPCPort,
            TextBox txtPCSIP,
            TextBox txtPCSPort,
            TextBox txtFBStatus,
            TextBox txtActiveI,
            TextBox txtTotalI,
            TextBox txtPCSMode,
            TextBox txtPCSPower,
            TextBox txtPCSFreqRef,
            TextBox txtPCSFreqSupply,
            TextBox txtPCSTemp,
            TextBox txtPCSDCLineV,
            TextBox txtPCSFault,
            TextBox txtPCSLineV,

            TextBox txtUPSOutput_V,
            TextBox txtUPSOutput_I,
            TextBox txtUPSOutput_P,
            TextBox txtUPSInput_V,
            TextBox txtUPSBat_V,
            TextBox txtUPSsoc,
            TextBox txtUPSOutput_Load,
            TextBox txtUPSRemainTime
                        )
        {
            _invoker = invoker ?? throw new ArgumentNullException(nameof(invoker));
            _labRealTime = labRealTime ?? throw new ArgumentNullException(nameof(labRealTime));
            _log = log ?? throw new ArgumentNullException(nameof(log));

            _btnIPCConnect = btnIPCConnect ?? throw new ArgumentNullException(nameof(btnIPCConnect));
            _btnIPCDisconnect = btnIPCDisconnect ?? throw new ArgumentNullException(nameof(btnIPCDisconnect));
            _btnPCSConnect = btnPCSConnect ?? throw new ArgumentNullException(nameof(btnPCSConnect));
            _btnPCSDisconnect = btnPCSDisconnect ?? throw new ArgumentNullException(nameof(btnPCSDisconnect));

            _pbIpcHeart = pbIpcHeart ?? throw new ArgumentNullException(nameof(pbIpcHeart));
            _pbSbmsHeart = pbSbmsHeart ?? throw new ArgumentNullException(nameof(pbSbmsHeart));

            _txtIPCIP = txtIPCIP ?? throw new ArgumentNullException(nameof(txtIPCIP));
            _txtIPCPort = txtIPCPort ?? throw new ArgumentNullException(nameof(txtIPCPort));
            _txtPCSIP = txtPCSIP ?? throw new ArgumentNullException(nameof(txtPCSIP));
            _txtPCSPort = txtPCSPort ?? throw new ArgumentNullException(nameof(txtPCSPort));

            _txtFBStatus = txtFBStatus ?? throw new ArgumentNullException(nameof(txtFBStatus));
            _txtActiveI = txtActiveI ?? throw new ArgumentNullException(nameof(txtActiveI));
            _txtTotalI = txtTotalI ?? throw new ArgumentNullException(nameof(txtTotalI));
            _txtPCSMode = txtPCSMode ?? throw new ArgumentNullException(nameof(txtPCSMode));
            _txtPCSPower = txtPCSPower ?? throw new ArgumentNullException(nameof(txtPCSPower));
            _txtPCSFreqRef = txtPCSFreqRef ?? throw new ArgumentNullException(nameof(txtPCSFreqRef));
            _txtPCSFreqSupply = txtPCSFreqSupply ?? throw new ArgumentNullException(nameof(txtPCSFreqSupply));
            _txtPCSTemp = txtPCSTemp ?? throw new ArgumentNullException(nameof(txtPCSTemp));
            _txtPCSDCLineV = txtPCSDCLineV ?? throw new ArgumentNullException(nameof(txtPCSDCLineV));
            _txtPCSFault = txtPCSFault ?? throw new ArgumentNullException(nameof(txtPCSFault));
            _txtPCSLineV = txtPCSLineV ?? throw new ArgumentNullException(nameof(txtPCSLineV));

            _txtUPSOutput_V = txtUPSOutput_V;
            _txtUPSOutput_I = txtUPSOutput_I;
            _txtUPSOutput_P = txtUPSOutput_P;
            _txtUPSInput_V = txtUPSInput_V;
            _txtUPSBat_V = txtUPSBat_V;
            _txtUPSsoc = txtUPSsoc;
            _txtUPSOutput_Load = txtUPSOutput_Load;
            _txtUPSRemainTime = txtUPSRemainTime;

            RegisterLampPalette(
                "default",
                new LampPalette(
                    Properties.Resources.yellow_light_filled_128x128,
                    Properties.Resources.green_light_filled_128x128,
                    Properties.Resources.red_light_filled_128x128
                )
            );

            // 預設黃燈
            SetHeartbeatLamp(LampState.Yellow, LampState.Yellow);
        }

        private void OnUi(Action action)
        {
            if (_invoker.IsDisposed) return;

            if (_invoker.InvokeRequired)
            {
                try { _invoker.BeginInvoke(action); } catch { }
            }
            else
            {
                action();
            }
        }

        public void RegisterLampPalette(string name, LampPalette palette)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
            if (palette == null) throw new ArgumentNullException(nameof(palette));
            _palettes[name] = palette;
        }

        private LampPalette GetPaletteOrDefault(string name)
        {
            if (!string.IsNullOrWhiteSpace(name) && _palettes.TryGetValue(name, out var p))
                return p;

            return _palettes["default"];
        }

        public void SetLamp(PictureBox pb, LampState state, string paletteName = "default")
        {
            if (pb == null) return;
            var palette = GetPaletteOrDefault(paletteName);

            OnUi(() =>
            {
                pb.BackgroundImage = palette.Get(state);
                pb.BackgroundImageLayout = ImageLayout.Zoom;
            });
        }
        public LampState GetLampState(PictureBox pb, string paletteName = "default")
        {
            if (pb == null) return LampState.Yellow;

            var palette = GetPaletteOrDefault(paletteName);
            var img = pb.BackgroundImage;

            if (object.ReferenceEquals(img, palette.Green)) return LampState.Green;
            if (object.ReferenceEquals(img, palette.Red)) return LampState.Red;
            if (object.ReferenceEquals(img, palette.Yellow)) return LampState.Yellow;

            return LampState.Yellow;
        }

        public void SetHeartbeatLamp(LampState ipc, LampState sbms, string paletteName = "default")
        {
            SetLamp(_pbIpcHeart, ipc, paletteName);
            SetLamp(_pbSbmsHeart, sbms, paletteName);
        }

        public void SetEndpointDefaults(DeviceEndpoint ipc, DeviceEndpoint pcs)
        {
            if (ipc == null) throw new ArgumentNullException(nameof(ipc));
            if (pcs == null) throw new ArgumentNullException(nameof(pcs));

            OnUi(() =>
            {
                _txtIPCIP.Text = ipc.Host;
                _txtIPCPort.Text = ipc.Port.ToString();
                _txtPCSIP.Text = pcs.Host;
                _txtPCSPort.Text = pcs.Port.ToString();
            });
        }

        public void UpdateRealTime(DateTime now)
        {
            OnUi(() => { _labRealTime.Text = now.ToString("yyyy/MM/dd HH:mm:ss"); });
        }

        public void SetIpcUiConnected(bool connected)
        {
            OnUi(() => { ApplyConnectButtonStyle(_btnIPCConnect, _btnIPCDisconnect, connected); });

            if (!connected)
                SetHeartbeatLamp(LampState.Yellow, LampState.Yellow);
        }

        public void SetPcsUiConnected(bool connected)
        {
            OnUi(() => { ApplyConnectButtonStyle(_btnPCSConnect, _btnPCSDisconnect, connected); });
        }

        private static void ApplyConnectButtonStyle(Button btnConnect, Button btnDisconnect, bool connected)
        {
            if (connected)
            {
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;

                btnConnect.BackColor = Color.Green;
                btnDisconnect.BackColor = Color.Gray;
            }
            else
            {
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;

                btnConnect.BackColor = Color.Gray;
                btnDisconnect.BackColor = Color.Red;
            }
        }

        public void UpdatePcsSummaryToUi(ushort[] data)
        {
            if (data == null || data.Length < 11) return;

            OnUi(() =>
            {
                _txtFBStatus.Text = data[0].ToString();
                _txtActiveI.Text = data[1].ToString();
                _txtTotalI.Text = data[2].ToString();
                _txtPCSMode.Text = data[3].ToString();
                _txtPCSPower.Text = (data[4] / 100.0).ToString("0.00");
                _txtPCSFreqRef.Text = (data[5] / 100.0).ToString("0.00");
                _txtPCSFreqSupply.Text = (data[6] / 100.0).ToString("0.00");
                _txtPCSTemp.Text = data[7].ToString();
                _txtPCSDCLineV.Text = data[8].ToString();
                _txtPCSFault.Text = data[9].ToString();
                _txtPCSLineV.Text = data[10].ToString();
            });
        }

        public void UpdateUpsStatusToUi(UpsStatus s)
        {
            if (s == null) return;

            OnUi(() =>
            {
                _txtUPSOutput_I.Text = s.OutputI.ToString();
                _txtUPSOutput_P.Text = s.OutputP.ToString();
                _txtUPSOutput_V.Text = (s.OutputV / 10.0).ToString("0.0", CultureInfo.InvariantCulture);
                _txtUPSInput_V.Text = (s.InputV / 10.0).ToString("0.0", CultureInfo.InvariantCulture);
                _txtUPSBat_V.Text = (s.BatteryV / 10.0).ToString("0.0", CultureInfo.InvariantCulture);
                _txtUPSsoc.Text = s.Soc.ToString();
                _txtUPSOutput_Load.Text = s.OutputLoad.ToString();
                _txtUPSRemainTime.Text = s.RemainTime.ToString();
            });
        }

        public void RegisterRackTargets(int rackNo, TextBox soc, TextBox soh, TextBox vMax, TextBox vMin, TextBox tMax, TextBox tMin)
        {
            if (rackNo < 1) throw new ArgumentOutOfRangeException(nameof(rackNo));

            _rackTargets[rackNo] = new RackTargets
            {
                Soc = soc,
                Soh = soh,
                VMax = vMax,
                VMin = vMin,
                TMax = tMax,
                TMin = tMin
            };
        }

        public void UpdateRackStatusToUi(RackStatus s)
        {
            if (s == null) return;
            UpdateRackStatusToUi(s.RackNo, s);
        }

        public void UpdateRackStatusToUi(int rackNo, RackStatus s)
        {
            if (s == null) return;

            RackTargets targets;
            if (!_rackTargets.TryGetValue(rackNo, out targets) || targets == null)
                return;

            OnUi(() =>
            {
                if (targets.Soc != null) targets.Soc.Text = s.Soc.ToString(CultureInfo.InvariantCulture);
                if (targets.Soh != null) targets.Soh.Text = s.Soh.ToString(CultureInfo.InvariantCulture);
                if (targets.VMax != null) targets.VMax.Text = s.CellVmax.ToString("0.000", CultureInfo.InvariantCulture);
                if (targets.VMin != null) targets.VMin.Text = s.CellVmin.ToString("0.000", CultureInfo.InvariantCulture);
                if (targets.TMax != null) targets.TMax.Text = s.CellTmax.ToString(CultureInfo.InvariantCulture);
                if (targets.TMin != null) targets.TMin.Text = s.CellTmin.ToString(CultureInfo.InvariantCulture);
            });
        }

        public void AppendLog(string msg)
        {
            if (string.IsNullOrWhiteSpace(msg)) return;

            OnUi(() =>
            {
                var line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
                _log.Text = line + Environment.NewLine + _log.Text;
                _log.SelectionStart = 0;
                _log.SelectionLength = 0;
            });
        }

        public void ClearLog()
        {
            OnUi(() => _log.Clear());
        }
    }
}
