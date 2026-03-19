namespace ZFO01_UI
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.labRealTime = new System.Windows.Forms.Label();
            this.gpConnectStatus = new System.Windows.Forms.GroupBox();
            this.btnPCSConnect = new System.Windows.Forms.Button();
            this.btnPCSDisconnect = new System.Windows.Forms.Button();
            this.txtPCSPort = new System.Windows.Forms.TextBox();
            this.txtPCSIP = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnIPCConnect = new System.Windows.Forms.Button();
            this.btnIPCDisconnect = new System.Windows.Forms.Button();
            this.txtIPCPort = new System.Windows.Forms.TextBox();
            this.txtIPCIP = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pbSBMSheart = new System.Windows.Forms.PictureBox();
            this.pbIPCheart = new System.Windows.Forms.PictureBox();
            this.HeartbeatSBMS = new System.Windows.Forms.Label();
            this.HeartbeatIPC = new System.Windows.Forms.Label();
            this.gpUPSStatus = new System.Windows.Forms.GroupBox();
            this.txtUPSRemainTime = new System.Windows.Forms.TextBox();
            this.txtUPSOutput_Load = new System.Windows.Forms.TextBox();
            this.txtUPSsoc = new System.Windows.Forms.TextBox();
            this.txtUPSBat_V = new System.Windows.Forms.TextBox();
            this.txtUPSInput_V = new System.Windows.Forms.TextBox();
            this.txtUPSOutput_P = new System.Windows.Forms.TextBox();
            this.txtUPSOutput_I = new System.Windows.Forms.TextBox();
            this.txtUPSOutput_V = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pbHVStatus = new System.Windows.Forms.PictureBox();
            this.btnHVClose = new System.Windows.Forms.Button();
            this.btnHVOpen = new System.Windows.Forms.Button();
            this.btnHVAlarmReset = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnFreqAccept = new System.Windows.Forms.Button();
            this.FreqUpDown = new System.Windows.Forms.NumericUpDown();
            this.label71 = new System.Windows.Forms.Label();
            this.btPcsAcbSwClose = new System.Windows.Forms.Button();
            this.btPcsAcbSwOpen = new System.Windows.Forms.Button();
            this.pbPCSStatus = new System.Windows.Forms.PictureBox();
            this.btnPCSRunMicGrid = new System.Windows.Forms.Button();
            this.btnPCSStopMicGrid = new System.Windows.Forms.Button();
            this.btnPCSAlarmReset = new System.Windows.Forms.Button();
            this.richtxtLog = new System.Windows.Forms.RichTextBox();
            this.btnAskRackData = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.pbDCSwStatus = new System.Windows.Forms.PictureBox();
            this.btnDCSWClose = new System.Windows.Forms.Button();
            this.btnDCSWOpen = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.pbPreChgStatus = new System.Windows.Forms.PictureBox();
            this.btnPrechgSWClose = new System.Windows.Forms.Button();
            this.btnPrechgSWOpen = new System.Windows.Forms.Button();
            this.gpWarning = new System.Windows.Forms.GroupBox();
            this.pbWFlooding = new System.Windows.Forms.PictureBox();
            this.label70 = new System.Windows.Forms.Label();
            this.pbIPC_commun = new System.Windows.Forms.PictureBox();
            this.pbAir_A = new System.Windows.Forms.PictureBox();
            this.pbGenerator_commun = new System.Windows.Forms.PictureBox();
            this.pbSBMS_commun = new System.Windows.Forms.PictureBox();
            this.pbGenerator = new System.Windows.Forms.PictureBox();
            this.pbAir_commun = new System.Windows.Forms.PictureBox();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.pbBcuUps_commun = new System.Windows.Forms.PictureBox();
            this.pbACMeter_commun = new System.Windows.Forms.PictureBox();
            this.pbAPU = new System.Windows.Forms.PictureBox();
            this.pbBcuUpsLowCap = new System.Windows.Forms.PictureBox();
            this.pbHiH2Level = new System.Windows.Forms.PictureBox();
            this.pbUpsAcPower = new System.Windows.Forms.PictureBox();
            this.pbBcuApuStop = new System.Windows.Forms.PictureBox();
            this.pbSensorB_commun = new System.Windows.Forms.PictureBox();
            this.pbBcuApuV = new System.Windows.Forms.PictureBox();
            this.pbSensorA_commun = new System.Windows.Forms.PictureBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.pbSensorB_RH = new System.Windows.Forms.PictureBox();
            this.pbSensorB_UT = new System.Windows.Forms.PictureBox();
            this.label28 = new System.Windows.Forms.Label();
            this.pbSensorB_OT = new System.Windows.Forms.PictureBox();
            this.pbSensorA_RH = new System.Windows.Forms.PictureBox();
            this.pbSensorA_UT = new System.Windows.Forms.PictureBox();
            this.pbSensorA_OT = new System.Windows.Forms.PictureBox();
            this.pbGENBreakTrip = new System.Windows.Forms.PictureBox();
            this.pbESSBreakTrip = new System.Windows.Forms.PictureBox();
            this.pb1stFireAlarm = new System.Windows.Forms.PictureBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.gpProtect = new System.Windows.Forms.GroupBox();
            this.pbUPS_commun = new System.Windows.Forms.PictureBox();
            this.label47 = new System.Windows.Forms.Label();
            this.pbUPSLowCap = new System.Windows.Forms.PictureBox();
            this.label48 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.pbUPS = new System.Windows.Forms.PictureBox();
            this.label44 = new System.Windows.Forms.Label();
            this.pbH2Sensor = new System.Windows.Forms.PictureBox();
            this.label43 = new System.Windows.Forms.Label();
            this.pbHiH2 = new System.Windows.Forms.PictureBox();
            this.label42 = new System.Windows.Forms.Label();
            this.pbHiMethane = new System.Windows.Forms.PictureBox();
            this.label41 = new System.Windows.Forms.Label();
            this.pbDoor = new System.Windows.Forms.PictureBox();
            this.label40 = new System.Windows.Forms.Label();
            this.pbPFlooding = new System.Windows.Forms.PictureBox();
            this.pb2stFireAlarm = new System.Windows.Forms.PictureBox();
            this.pbEmergency = new System.Windows.Forms.PictureBox();
            this.pbFireSys = new System.Windows.Forms.PictureBox();
            this.gpRackInfo = new System.Windows.Forms.GroupBox();
            this.Rack4Temp_min = new System.Windows.Forms.TextBox();
            this.Rack4Temp_max = new System.Windows.Forms.TextBox();
            this.Rack4V_min = new System.Windows.Forms.TextBox();
            this.Rack4V_max = new System.Windows.Forms.TextBox();
            this.Rack4Soh = new System.Windows.Forms.TextBox();
            this.Rack4Soc = new System.Windows.Forms.TextBox();
            this.Rack3Temp_min = new System.Windows.Forms.TextBox();
            this.Rack3Temp_max = new System.Windows.Forms.TextBox();
            this.Rack3V_min = new System.Windows.Forms.TextBox();
            this.Rack3V_max = new System.Windows.Forms.TextBox();
            this.Rack3Soh = new System.Windows.Forms.TextBox();
            this.Rack3Soc = new System.Windows.Forms.TextBox();
            this.Rack2Temp_min = new System.Windows.Forms.TextBox();
            this.Rack2Temp_max = new System.Windows.Forms.TextBox();
            this.Rack2V_min = new System.Windows.Forms.TextBox();
            this.Rack2V_max = new System.Windows.Forms.TextBox();
            this.Rack2Soh = new System.Windows.Forms.TextBox();
            this.Rack2Soc = new System.Windows.Forms.TextBox();
            this.Rack1Temp_min = new System.Windows.Forms.TextBox();
            this.Rack1Temp_max = new System.Windows.Forms.TextBox();
            this.Rack1V_min = new System.Windows.Forms.TextBox();
            this.Rack1V_max = new System.Windows.Forms.TextBox();
            this.Rack1Soh = new System.Windows.Forms.TextBox();
            this.Rack1Soc = new System.Windows.Forms.TextBox();
            this.label69 = new System.Windows.Forms.Label();
            this.label68 = new System.Windows.Forms.Label();
            this.label67 = new System.Windows.Forms.Label();
            this.label66 = new System.Windows.Forms.Label();
            this.label65 = new System.Windows.Forms.Label();
            this.label64 = new System.Windows.Forms.Label();
            this.label63 = new System.Windows.Forms.Label();
            this.label62 = new System.Windows.Forms.Label();
            this.label61 = new System.Windows.Forms.Label();
            this.label58 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.txtPCSLineV = new System.Windows.Forms.TextBox();
            this.txtPCSFault = new System.Windows.Forms.TextBox();
            this.txtPCSDCLineV = new System.Windows.Forms.TextBox();
            this.txtPCSTemp = new System.Windows.Forms.TextBox();
            this.txtPCSFreqSupply = new System.Windows.Forms.TextBox();
            this.txtPCSFreqRef = new System.Windows.Forms.TextBox();
            this.txtPCSPower = new System.Windows.Forms.TextBox();
            this.txtPCSMode = new System.Windows.Forms.TextBox();
            this.txtTotalI = new System.Windows.Forms.TextBox();
            this.txtActiveI = new System.Windows.Forms.TextBox();
            this.txtFBStatus = new System.Windows.Forms.TextBox();
            this.label57 = new System.Windows.Forms.Label();
            this.label59 = new System.Windows.Forms.Label();
            this.label60 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.label54 = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.cbAskRackPerSec = new System.Windows.Forms.CheckBox();
            this.cbHB = new System.Windows.Forms.CheckBox();
            this.btnSysShutdown = new System.Windows.Forms.Button();
            this.btnMGAutoRun = new System.Windows.Forms.Button();
            this.gpConnectStatus.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSBMSheart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIPCheart)).BeginInit();
            this.gpUPSStatus.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbHVStatus)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FreqUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPCSStatus)).BeginInit();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDCSwStatus)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreChgStatus)).BeginInit();
            this.gpWarning.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWFlooding)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIPC_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAir_A)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGenerator_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSBMS_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGenerator)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAir_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuUps_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbACMeter_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAPU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuUpsLowCap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHiH2Level)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUpsAcPower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuApuStop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuApuV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_RH)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_UT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_OT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_RH)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_UT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_OT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGENBreakTrip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbESSBreakTrip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb1stFireAlarm)).BeginInit();
            this.gpProtect.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUPS_commun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUPSLowCap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUPS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbH2Sensor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHiH2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHiMethane)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDoor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPFlooding)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2stFireAlarm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEmergency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFireSys)).BeginInit();
            this.gpRackInfo.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.SuspendLayout();
            // 
            // labRealTime
            // 
            this.labRealTime.AutoSize = true;
            this.labRealTime.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labRealTime.Location = new System.Drawing.Point(155, 383);
            this.labRealTime.Name = "labRealTime";
            this.labRealTime.Size = new System.Drawing.Size(193, 24);
            this.labRealTime.TabIndex = 0;
            this.labRealTime.Text = "2026/02/01 00:00:00";
            // 
            // gpConnectStatus
            // 
            this.gpConnectStatus.Controls.Add(this.btnPCSConnect);
            this.gpConnectStatus.Controls.Add(this.btnPCSDisconnect);
            this.gpConnectStatus.Controls.Add(this.txtPCSPort);
            this.gpConnectStatus.Controls.Add(this.txtPCSIP);
            this.gpConnectStatus.Controls.Add(this.label3);
            this.gpConnectStatus.Controls.Add(this.label4);
            this.gpConnectStatus.Controls.Add(this.btnIPCConnect);
            this.gpConnectStatus.Controls.Add(this.btnIPCDisconnect);
            this.gpConnectStatus.Controls.Add(this.txtIPCPort);
            this.gpConnectStatus.Controls.Add(this.txtIPCIP);
            this.gpConnectStatus.Controls.Add(this.label2);
            this.gpConnectStatus.Controls.Add(this.label1);
            this.gpConnectStatus.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.gpConnectStatus.Location = new System.Drawing.Point(15, 27);
            this.gpConnectStatus.Name = "gpConnectStatus";
            this.gpConnectStatus.Size = new System.Drawing.Size(190, 265);
            this.gpConnectStatus.TabIndex = 1;
            this.gpConnectStatus.TabStop = false;
            this.gpConnectStatus.Text = "Connection Sataus";
            // 
            // btnPCSConnect
            // 
            this.btnPCSConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPCSConnect.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnPCSConnect.ForeColor = System.Drawing.Color.White;
            this.btnPCSConnect.Location = new System.Drawing.Point(104, 220);
            this.btnPCSConnect.Name = "btnPCSConnect";
            this.btnPCSConnect.Size = new System.Drawing.Size(79, 23);
            this.btnPCSConnect.TabIndex = 11;
            this.btnPCSConnect.Text = "Connect";
            this.btnPCSConnect.UseVisualStyleBackColor = false;
            this.btnPCSConnect.Click += new System.EventHandler(this.btnPCSConnect_Click);
            // 
            // btnPCSDisconnect
            // 
            this.btnPCSDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPCSDisconnect.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnPCSDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnPCSDisconnect.Location = new System.Drawing.Point(9, 221);
            this.btnPCSDisconnect.Name = "btnPCSDisconnect";
            this.btnPCSDisconnect.Size = new System.Drawing.Size(79, 23);
            this.btnPCSDisconnect.TabIndex = 10;
            this.btnPCSDisconnect.Text = "Disconnect";
            this.btnPCSDisconnect.UseVisualStyleBackColor = false;
            this.btnPCSDisconnect.Click += new System.EventHandler(this.btnPCSDisconnect_Click);
            // 
            // txtPCSPort
            // 
            this.txtPCSPort.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSPort.Location = new System.Drawing.Point(62, 190);
            this.txtPCSPort.Name = "txtPCSPort";
            this.txtPCSPort.Size = new System.Drawing.Size(121, 24);
            this.txtPCSPort.TabIndex = 9;
            // 
            // txtPCSIP
            // 
            this.txtPCSIP.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSIP.Location = new System.Drawing.Point(62, 156);
            this.txtPCSIP.Name = "txtPCSIP";
            this.txtPCSIP.Size = new System.Drawing.Size(121, 24);
            this.txtPCSIP.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(6, 194);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 17);
            this.label3.TabIndex = 7;
            this.label3.Text = "Port :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(6, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "PCS IP :";
            // 
            // btnIPCConnect
            // 
            this.btnIPCConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIPCConnect.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnIPCConnect.ForeColor = System.Drawing.Color.White;
            this.btnIPCConnect.Location = new System.Drawing.Point(104, 91);
            this.btnIPCConnect.Name = "btnIPCConnect";
            this.btnIPCConnect.Size = new System.Drawing.Size(79, 23);
            this.btnIPCConnect.TabIndex = 5;
            this.btnIPCConnect.Text = "Connect";
            this.btnIPCConnect.UseVisualStyleBackColor = false;
            this.btnIPCConnect.Click += new System.EventHandler(this.btnIPCConnect_Click);
            // 
            // btnIPCDisconnect
            // 
            this.btnIPCDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIPCDisconnect.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnIPCDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnIPCDisconnect.Location = new System.Drawing.Point(9, 92);
            this.btnIPCDisconnect.Name = "btnIPCDisconnect";
            this.btnIPCDisconnect.Size = new System.Drawing.Size(79, 23);
            this.btnIPCDisconnect.TabIndex = 4;
            this.btnIPCDisconnect.Text = "Disconnect";
            this.btnIPCDisconnect.UseVisualStyleBackColor = false;
            this.btnIPCDisconnect.Click += new System.EventHandler(this.btnIPCDisconnect_Click);
            // 
            // txtIPCPort
            // 
            this.txtIPCPort.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtIPCPort.Location = new System.Drawing.Point(62, 61);
            this.txtIPCPort.Name = "txtIPCPort";
            this.txtIPCPort.Size = new System.Drawing.Size(121, 24);
            this.txtIPCPort.TabIndex = 3;
            // 
            // txtIPCIP
            // 
            this.txtIPCIP.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtIPCIP.Location = new System.Drawing.Point(62, 25);
            this.txtIPCIP.Name = "txtIPCIP";
            this.txtIPCIP.Size = new System.Drawing.Size(122, 24);
            this.txtIPCIP.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(6, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Port :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(6, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "IPC IP :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pbSBMSheart);
            this.groupBox1.Controls.Add(this.pbIPCheart);
            this.groupBox1.Controls.Add(this.HeartbeatSBMS);
            this.groupBox1.Controls.Add(this.HeartbeatIPC);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox1.Location = new System.Drawing.Point(16, 304);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(190, 70);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "HeartBeat";
            // 
            // pbSBMSheart
            // 
            this.pbSBMSheart.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSBMSheart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSBMSheart.Location = new System.Drawing.Point(114, 34);
            this.pbSBMSheart.Name = "pbSBMSheart";
            this.pbSBMSheart.Size = new System.Drawing.Size(19, 20);
            this.pbSBMSheart.TabIndex = 21;
            this.pbSBMSheart.TabStop = false;
            // 
            // pbIPCheart
            // 
            this.pbIPCheart.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbIPCheart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbIPCheart.Location = new System.Drawing.Point(16, 34);
            this.pbIPCheart.Name = "pbIPCheart";
            this.pbIPCheart.Size = new System.Drawing.Size(19, 20);
            this.pbIPCheart.TabIndex = 20;
            this.pbIPCheart.TabStop = false;
            // 
            // HeartbeatSBMS
            // 
            this.HeartbeatSBMS.AutoSize = true;
            this.HeartbeatSBMS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HeartbeatSBMS.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HeartbeatSBMS.Location = new System.Drawing.Point(130, 34);
            this.HeartbeatSBMS.Name = "HeartbeatSBMS";
            this.HeartbeatSBMS.Size = new System.Drawing.Size(53, 20);
            this.HeartbeatSBMS.TabIndex = 1;
            this.HeartbeatSBMS.Text = "SBMS";
            // 
            // HeartbeatIPC
            // 
            this.HeartbeatIPC.AutoSize = true;
            this.HeartbeatIPC.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.HeartbeatIPC.Location = new System.Drawing.Point(33, 34);
            this.HeartbeatIPC.Name = "HeartbeatIPC";
            this.HeartbeatIPC.Size = new System.Drawing.Size(35, 20);
            this.HeartbeatIPC.TabIndex = 0;
            this.HeartbeatIPC.Text = "IPC";
            // 
            // gpUPSStatus
            // 
            this.gpUPSStatus.Controls.Add(this.txtUPSRemainTime);
            this.gpUPSStatus.Controls.Add(this.txtUPSOutput_Load);
            this.gpUPSStatus.Controls.Add(this.txtUPSsoc);
            this.gpUPSStatus.Controls.Add(this.txtUPSBat_V);
            this.gpUPSStatus.Controls.Add(this.txtUPSInput_V);
            this.gpUPSStatus.Controls.Add(this.txtUPSOutput_P);
            this.gpUPSStatus.Controls.Add(this.txtUPSOutput_I);
            this.gpUPSStatus.Controls.Add(this.txtUPSOutput_V);
            this.gpUPSStatus.Controls.Add(this.label9);
            this.gpUPSStatus.Controls.Add(this.label10);
            this.gpUPSStatus.Controls.Add(this.label11);
            this.gpUPSStatus.Controls.Add(this.label12);
            this.gpUPSStatus.Controls.Add(this.label8);
            this.gpUPSStatus.Controls.Add(this.label7);
            this.gpUPSStatus.Controls.Add(this.label6);
            this.gpUPSStatus.Controls.Add(this.label5);
            this.gpUPSStatus.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.gpUPSStatus.Location = new System.Drawing.Point(783, 402);
            this.gpUPSStatus.Name = "gpUPSStatus";
            this.gpUPSStatus.Size = new System.Drawing.Size(190, 284);
            this.gpUPSStatus.TabIndex = 3;
            this.gpUPSStatus.TabStop = false;
            this.gpUPSStatus.Text = "UPS Status";
            // 
            // txtUPSRemainTime
            // 
            this.txtUPSRemainTime.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSRemainTime.Location = new System.Drawing.Point(98, 248);
            this.txtUPSRemainTime.Name = "txtUPSRemainTime";
            this.txtUPSRemainTime.ReadOnly = true;
            this.txtUPSRemainTime.Size = new System.Drawing.Size(86, 23);
            this.txtUPSRemainTime.TabIndex = 27;
            // 
            // txtUPSOutput_Load
            // 
            this.txtUPSOutput_Load.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSOutput_Load.Location = new System.Drawing.Point(98, 216);
            this.txtUPSOutput_Load.Name = "txtUPSOutput_Load";
            this.txtUPSOutput_Load.ReadOnly = true;
            this.txtUPSOutput_Load.Size = new System.Drawing.Size(86, 23);
            this.txtUPSOutput_Load.TabIndex = 26;
            // 
            // txtUPSsoc
            // 
            this.txtUPSsoc.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSsoc.Location = new System.Drawing.Point(98, 184);
            this.txtUPSsoc.Name = "txtUPSsoc";
            this.txtUPSsoc.ReadOnly = true;
            this.txtUPSsoc.Size = new System.Drawing.Size(86, 23);
            this.txtUPSsoc.TabIndex = 25;
            // 
            // txtUPSBat_V
            // 
            this.txtUPSBat_V.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSBat_V.Location = new System.Drawing.Point(98, 152);
            this.txtUPSBat_V.Name = "txtUPSBat_V";
            this.txtUPSBat_V.ReadOnly = true;
            this.txtUPSBat_V.Size = new System.Drawing.Size(86, 23);
            this.txtUPSBat_V.TabIndex = 24;
            // 
            // txtUPSInput_V
            // 
            this.txtUPSInput_V.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSInput_V.Location = new System.Drawing.Point(98, 120);
            this.txtUPSInput_V.Name = "txtUPSInput_V";
            this.txtUPSInput_V.ReadOnly = true;
            this.txtUPSInput_V.Size = new System.Drawing.Size(86, 23);
            this.txtUPSInput_V.TabIndex = 23;
            // 
            // txtUPSOutput_P
            // 
            this.txtUPSOutput_P.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSOutput_P.Location = new System.Drawing.Point(98, 88);
            this.txtUPSOutput_P.Name = "txtUPSOutput_P";
            this.txtUPSOutput_P.ReadOnly = true;
            this.txtUPSOutput_P.Size = new System.Drawing.Size(86, 23);
            this.txtUPSOutput_P.TabIndex = 22;
            // 
            // txtUPSOutput_I
            // 
            this.txtUPSOutput_I.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSOutput_I.Location = new System.Drawing.Point(98, 56);
            this.txtUPSOutput_I.Name = "txtUPSOutput_I";
            this.txtUPSOutput_I.ReadOnly = true;
            this.txtUPSOutput_I.Size = new System.Drawing.Size(86, 23);
            this.txtUPSOutput_I.TabIndex = 21;
            // 
            // txtUPSOutput_V
            // 
            this.txtUPSOutput_V.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtUPSOutput_V.Location = new System.Drawing.Point(98, 24);
            this.txtUPSOutput_V.Name = "txtUPSOutput_V";
            this.txtUPSOutput_V.ReadOnly = true;
            this.txtUPSOutput_V.Size = new System.Drawing.Size(86, 23);
            this.txtUPSOutput_V.TabIndex = 20;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.Location = new System.Drawing.Point(6, 251);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 17);
            this.label9.TabIndex = 19;
            this.label9.Text = "RemainTime :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(6, 219);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(95, 17);
            this.label10.TabIndex = 18;
            this.label10.Text = "Output_Load :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.Location = new System.Drawing.Point(6, 187);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 17);
            this.label11.TabIndex = 17;
            this.label11.Text = "S.O.C :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.Location = new System.Drawing.Point(6, 155);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(49, 17);
            this.label12.TabIndex = 16;
            this.label12.Text = "Bat_V :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.Location = new System.Drawing.Point(6, 123);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 17);
            this.label8.TabIndex = 15;
            this.label8.Text = "Input_V :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.Location = new System.Drawing.Point(6, 91);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 17);
            this.label7.TabIndex = 14;
            this.label7.Text = "Output_P :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.Location = new System.Drawing.Point(6, 59);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 17);
            this.label6.TabIndex = 13;
            this.label6.Text = "Output_I :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(6, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 17);
            this.label5.TabIndex = 12;
            this.label5.Text = "Output_V :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.pbHVStatus);
            this.groupBox2.Controls.Add(this.btnHVClose);
            this.groupBox2.Controls.Add(this.btnHVOpen);
            this.groupBox2.Controls.Add(this.btnHVAlarmReset);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox2.Location = new System.Drawing.Point(223, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(150, 130);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "HV Control";
            // 
            // pbHVStatus
            // 
            this.pbHVStatus.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbHVStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbHVStatus.Location = new System.Drawing.Point(101, 21);
            this.pbHVStatus.Name = "pbHVStatus";
            this.pbHVStatus.Size = new System.Drawing.Size(43, 30);
            this.pbHVStatus.TabIndex = 3;
            this.pbHVStatus.TabStop = false;
            // 
            // btnHVClose
            // 
            this.btnHVClose.ForeColor = System.Drawing.Color.Red;
            this.btnHVClose.Location = new System.Drawing.Point(81, 61);
            this.btnHVClose.Name = "btnHVClose";
            this.btnHVClose.Size = new System.Drawing.Size(63, 58);
            this.btnHVClose.TabIndex = 2;
            this.btnHVClose.Text = "Relay Close";
            this.btnHVClose.UseVisualStyleBackColor = true;
            this.btnHVClose.Click += new System.EventHandler(this.btnHVClose_Click);
            // 
            // btnHVOpen
            // 
            this.btnHVOpen.ForeColor = System.Drawing.Color.Green;
            this.btnHVOpen.Location = new System.Drawing.Point(7, 62);
            this.btnHVOpen.Name = "btnHVOpen";
            this.btnHVOpen.Size = new System.Drawing.Size(63, 58);
            this.btnHVOpen.TabIndex = 1;
            this.btnHVOpen.Text = "Relay Open";
            this.btnHVOpen.UseVisualStyleBackColor = true;
            this.btnHVOpen.Click += new System.EventHandler(this.btnHVOpen_Click);
            // 
            // btnHVAlarmReset
            // 
            this.btnHVAlarmReset.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnHVAlarmReset.Location = new System.Drawing.Point(7, 25);
            this.btnHVAlarmReset.Name = "btnHVAlarmReset";
            this.btnHVAlarmReset.Size = new System.Drawing.Size(88, 29);
            this.btnHVAlarmReset.TabIndex = 0;
            this.btnHVAlarmReset.Text = "Alarm Reset";
            this.btnHVAlarmReset.UseVisualStyleBackColor = true;
            this.btnHVAlarmReset.Click += new System.EventHandler(this.btnHVAlarmReset_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnFreqAccept);
            this.groupBox3.Controls.Add(this.FreqUpDown);
            this.groupBox3.Controls.Add(this.label71);
            this.groupBox3.Controls.Add(this.btPcsAcbSwClose);
            this.groupBox3.Controls.Add(this.btPcsAcbSwOpen);
            this.groupBox3.Controls.Add(this.pbPCSStatus);
            this.groupBox3.Controls.Add(this.btnPCSRunMicGrid);
            this.groupBox3.Controls.Add(this.btnPCSStopMicGrid);
            this.groupBox3.Controls.Add(this.btnPCSAlarmReset);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox3.Location = new System.Drawing.Point(559, 27);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(205, 265);
            this.groupBox3.TabIndex = 13;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "PCS Control";
            // 
            // btnFreqAccept
            // 
            this.btnFreqAccept.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnFreqAccept.ForeColor = System.Drawing.Color.Black;
            this.btnFreqAccept.Location = new System.Drawing.Point(106, 156);
            this.btnFreqAccept.Name = "btnFreqAccept";
            this.btnFreqAccept.Size = new System.Drawing.Size(91, 30);
            this.btnFreqAccept.TabIndex = 25;
            this.btnFreqAccept.Text = "Accept";
            this.btnFreqAccept.UseVisualStyleBackColor = true;
            // 
            // FreqUpDown
            // 
            this.FreqUpDown.DecimalPlaces = 2;
            this.FreqUpDown.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.FreqUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.FreqUpDown.Location = new System.Drawing.Point(12, 157);
            this.FreqUpDown.Maximum = new decimal(new int[] {
            624,
            0,
            0,
            65536});
            this.FreqUpDown.Minimum = new decimal(new int[] {
            576,
            0,
            0,
            65536});
            this.FreqUpDown.Name = "FreqUpDown";
            this.FreqUpDown.Size = new System.Drawing.Size(88, 28);
            this.FreqUpDown.TabIndex = 24;
            this.FreqUpDown.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.Location = new System.Drawing.Point(8, 136);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(143, 20);
            this.label71.TabIndex = 9;
            this.label71.Text = "Freq Ref. Settings";
            // 
            // btPcsAcbSwClose
            // 
            this.btPcsAcbSwClose.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btPcsAcbSwClose.ForeColor = System.Drawing.Color.Red;
            this.btPcsAcbSwClose.Location = new System.Drawing.Point(106, 216);
            this.btPcsAcbSwClose.Name = "btPcsAcbSwClose";
            this.btPcsAcbSwClose.Size = new System.Drawing.Size(91, 30);
            this.btPcsAcbSwClose.TabIndex = 8;
            this.btPcsAcbSwClose.Text = "SW Close";
            this.btPcsAcbSwClose.UseVisualStyleBackColor = true;
            this.btPcsAcbSwClose.Click += new System.EventHandler(this.btPcsAcbSwClose_Click);
            // 
            // btPcsAcbSwOpen
            // 
            this.btPcsAcbSwOpen.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btPcsAcbSwOpen.ForeColor = System.Drawing.Color.Green;
            this.btPcsAcbSwOpen.Location = new System.Drawing.Point(9, 216);
            this.btPcsAcbSwOpen.Name = "btPcsAcbSwOpen";
            this.btPcsAcbSwOpen.Size = new System.Drawing.Size(91, 30);
            this.btPcsAcbSwOpen.TabIndex = 7;
            this.btPcsAcbSwOpen.Text = "SW Open";
            this.btPcsAcbSwOpen.UseVisualStyleBackColor = true;
            this.btPcsAcbSwOpen.Click += new System.EventHandler(this.btPcsAcbSwOpen_Click);
            // 
            // pbPCSStatus
            // 
            this.pbPCSStatus.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbPCSStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbPCSStatus.Location = new System.Drawing.Point(154, 24);
            this.pbPCSStatus.Name = "pbPCSStatus";
            this.pbPCSStatus.Size = new System.Drawing.Size(43, 30);
            this.pbPCSStatus.TabIndex = 6;
            this.pbPCSStatus.TabStop = false;
            // 
            // btnPCSRunMicGrid
            // 
            this.btnPCSRunMicGrid.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnPCSRunMicGrid.ForeColor = System.Drawing.Color.Red;
            this.btnPCSRunMicGrid.Location = new System.Drawing.Point(106, 64);
            this.btnPCSRunMicGrid.Name = "btnPCSRunMicGrid";
            this.btnPCSRunMicGrid.Size = new System.Drawing.Size(91, 56);
            this.btnPCSRunMicGrid.TabIndex = 6;
            this.btnPCSRunMicGrid.Text = "Run Microgrid";
            this.btnPCSRunMicGrid.UseVisualStyleBackColor = true;
            this.btnPCSRunMicGrid.Click += new System.EventHandler(this.btnPCSRunMicGrid_Click);
            // 
            // btnPCSStopMicGrid
            // 
            this.btnPCSStopMicGrid.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnPCSStopMicGrid.ForeColor = System.Drawing.Color.Green;
            this.btnPCSStopMicGrid.Location = new System.Drawing.Point(9, 64);
            this.btnPCSStopMicGrid.Name = "btnPCSStopMicGrid";
            this.btnPCSStopMicGrid.Size = new System.Drawing.Size(91, 56);
            this.btnPCSStopMicGrid.TabIndex = 5;
            this.btnPCSStopMicGrid.Text = "Stop Microgrid";
            this.btnPCSStopMicGrid.UseVisualStyleBackColor = true;
            this.btnPCSStopMicGrid.Click += new System.EventHandler(this.btnPCSStopMicGrid_Click);
            // 
            // btnPCSAlarmReset
            // 
            this.btnPCSAlarmReset.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnPCSAlarmReset.Location = new System.Drawing.Point(12, 27);
            this.btnPCSAlarmReset.Name = "btnPCSAlarmReset";
            this.btnPCSAlarmReset.Size = new System.Drawing.Size(88, 29);
            this.btnPCSAlarmReset.TabIndex = 3;
            this.btnPCSAlarmReset.Text = "Alarm Reset";
            this.btnPCSAlarmReset.UseVisualStyleBackColor = true;
            this.btnPCSAlarmReset.Click += new System.EventHandler(this.btnPCSAlarmReset_Click);
            // 
            // richtxtLog
            // 
            this.richtxtLog.Location = new System.Drawing.Point(16, 413);
            this.richtxtLog.Name = "richtxtLog";
            this.richtxtLog.Size = new System.Drawing.Size(332, 371);
            this.richtxtLog.TabIndex = 14;
            this.richtxtLog.Text = "";
            // 
            // btnAskRackData
            // 
            this.btnAskRackData.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnAskRackData.Location = new System.Drawing.Point(455, 388);
            this.btnAskRackData.Name = "btnAskRackData";
            this.btnAskRackData.Size = new System.Drawing.Size(196, 32);
            this.btnAskRackData.TabIndex = 15;
            this.btnAskRackData.Text = "Ask Racks Data";
            this.btnAskRackData.UseVisualStyleBackColor = true;
            // 
            // btnClearLog
            // 
            this.btnClearLog.Location = new System.Drawing.Point(16, 384);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(75, 23);
            this.btnClearLog.TabIndex = 17;
            this.btnClearLog.Text = "Clear Log";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.pbDCSwStatus);
            this.groupBox4.Controls.Add(this.btnDCSWClose);
            this.groupBox4.Controls.Add(this.btnDCSWOpen);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox4.Location = new System.Drawing.Point(391, 27);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(150, 130);
            this.groupBox4.TabIndex = 13;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "DC Switch";
            // 
            // pbDCSwStatus
            // 
            this.pbDCSwStatus.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbDCSwStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbDCSwStatus.Location = new System.Drawing.Point(101, 21);
            this.pbDCSwStatus.Name = "pbDCSwStatus";
            this.pbDCSwStatus.Size = new System.Drawing.Size(43, 30);
            this.pbDCSwStatus.TabIndex = 5;
            this.pbDCSwStatus.TabStop = false;
            // 
            // btnDCSWClose
            // 
            this.btnDCSWClose.ForeColor = System.Drawing.Color.Red;
            this.btnDCSWClose.Location = new System.Drawing.Point(81, 64);
            this.btnDCSWClose.Name = "btnDCSWClose";
            this.btnDCSWClose.Size = new System.Drawing.Size(63, 58);
            this.btnDCSWClose.TabIndex = 4;
            this.btnDCSWClose.Text = "SW Close";
            this.btnDCSWClose.UseVisualStyleBackColor = true;
            this.btnDCSWClose.Click += new System.EventHandler(this.btnDCSWClose_Click);
            // 
            // btnDCSWOpen
            // 
            this.btnDCSWOpen.ForeColor = System.Drawing.Color.Green;
            this.btnDCSWOpen.Location = new System.Drawing.Point(6, 64);
            this.btnDCSWOpen.Name = "btnDCSWOpen";
            this.btnDCSWOpen.Size = new System.Drawing.Size(63, 58);
            this.btnDCSWOpen.TabIndex = 3;
            this.btnDCSWOpen.Text = "SW Open";
            this.btnDCSWOpen.UseVisualStyleBackColor = true;
            this.btnDCSWOpen.Click += new System.EventHandler(this.btnDCSWOpen_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.pbPreChgStatus);
            this.groupBox5.Controls.Add(this.btnPrechgSWClose);
            this.groupBox5.Controls.Add(this.btnPrechgSWOpen);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox5.Location = new System.Drawing.Point(223, 163);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(150, 130);
            this.groupBox5.TabIndex = 14;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "PreCharge";
            // 
            // pbPreChgStatus
            // 
            this.pbPreChgStatus.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbPreChgStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbPreChgStatus.Location = new System.Drawing.Point(102, 23);
            this.pbPreChgStatus.Name = "pbPreChgStatus";
            this.pbPreChgStatus.Size = new System.Drawing.Size(43, 30);
            this.pbPreChgStatus.TabIndex = 4;
            this.pbPreChgStatus.TabStop = false;
            // 
            // btnPrechgSWClose
            // 
            this.btnPrechgSWClose.ForeColor = System.Drawing.Color.Red;
            this.btnPrechgSWClose.Location = new System.Drawing.Point(82, 59);
            this.btnPrechgSWClose.Name = "btnPrechgSWClose";
            this.btnPrechgSWClose.Size = new System.Drawing.Size(63, 58);
            this.btnPrechgSWClose.TabIndex = 1;
            this.btnPrechgSWClose.Text = "Relay Close";
            this.btnPrechgSWClose.UseVisualStyleBackColor = true;
            this.btnPrechgSWClose.Click += new System.EventHandler(this.btnPrechgSWClose_Click);
            // 
            // btnPrechgSWOpen
            // 
            this.btnPrechgSWOpen.ForeColor = System.Drawing.Color.Green;
            this.btnPrechgSWOpen.Location = new System.Drawing.Point(8, 59);
            this.btnPrechgSWOpen.Name = "btnPrechgSWOpen";
            this.btnPrechgSWOpen.Size = new System.Drawing.Size(63, 58);
            this.btnPrechgSWOpen.TabIndex = 0;
            this.btnPrechgSWOpen.Text = "Relay Open";
            this.btnPrechgSWOpen.UseVisualStyleBackColor = true;
            this.btnPrechgSWOpen.Click += new System.EventHandler(this.btnPrechgSWOpen_Click);
            // 
            // gpWarning
            // 
            this.gpWarning.Controls.Add(this.pbWFlooding);
            this.gpWarning.Controls.Add(this.label70);
            this.gpWarning.Controls.Add(this.pbIPC_commun);
            this.gpWarning.Controls.Add(this.pbAir_A);
            this.gpWarning.Controls.Add(this.pbGenerator_commun);
            this.gpWarning.Controls.Add(this.pbSBMS_commun);
            this.gpWarning.Controls.Add(this.pbGenerator);
            this.gpWarning.Controls.Add(this.pbAir_commun);
            this.gpWarning.Controls.Add(this.label33);
            this.gpWarning.Controls.Add(this.label34);
            this.gpWarning.Controls.Add(this.label35);
            this.gpWarning.Controls.Add(this.label36);
            this.gpWarning.Controls.Add(this.label37);
            this.gpWarning.Controls.Add(this.label38);
            this.gpWarning.Controls.Add(this.pbBcuUps_commun);
            this.gpWarning.Controls.Add(this.pbACMeter_commun);
            this.gpWarning.Controls.Add(this.pbAPU);
            this.gpWarning.Controls.Add(this.pbBcuUpsLowCap);
            this.gpWarning.Controls.Add(this.pbHiH2Level);
            this.gpWarning.Controls.Add(this.pbUpsAcPower);
            this.gpWarning.Controls.Add(this.pbBcuApuStop);
            this.gpWarning.Controls.Add(this.pbSensorB_commun);
            this.gpWarning.Controls.Add(this.pbBcuApuV);
            this.gpWarning.Controls.Add(this.pbSensorA_commun);
            this.gpWarning.Controls.Add(this.label27);
            this.gpWarning.Controls.Add(this.label26);
            this.gpWarning.Controls.Add(this.label31);
            this.gpWarning.Controls.Add(this.label25);
            this.gpWarning.Controls.Add(this.label32);
            this.gpWarning.Controls.Add(this.label30);
            this.gpWarning.Controls.Add(this.label24);
            this.gpWarning.Controls.Add(this.label23);
            this.gpWarning.Controls.Add(this.label29);
            this.gpWarning.Controls.Add(this.pbSensorB_RH);
            this.gpWarning.Controls.Add(this.pbSensorB_UT);
            this.gpWarning.Controls.Add(this.label28);
            this.gpWarning.Controls.Add(this.pbSensorB_OT);
            this.gpWarning.Controls.Add(this.pbSensorA_RH);
            this.gpWarning.Controls.Add(this.pbSensorA_UT);
            this.gpWarning.Controls.Add(this.pbSensorA_OT);
            this.gpWarning.Controls.Add(this.pbGENBreakTrip);
            this.gpWarning.Controls.Add(this.pbESSBreakTrip);
            this.gpWarning.Controls.Add(this.pb1stFireAlarm);
            this.gpWarning.Controls.Add(this.label22);
            this.gpWarning.Controls.Add(this.label21);
            this.gpWarning.Controls.Add(this.label20);
            this.gpWarning.Controls.Add(this.label19);
            this.gpWarning.Controls.Add(this.label18);
            this.gpWarning.Controls.Add(this.label17);
            this.gpWarning.Controls.Add(this.label16);
            this.gpWarning.Controls.Add(this.label14);
            this.gpWarning.Controls.Add(this.label13);
            this.gpWarning.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.gpWarning.Location = new System.Drawing.Point(982, 27);
            this.gpWarning.Name = "gpWarning";
            this.gpWarning.Size = new System.Drawing.Size(181, 501);
            this.gpWarning.TabIndex = 19;
            this.gpWarning.TabStop = false;
            this.gpWarning.Text = "Warning";
            // 
            // pbWFlooding
            // 
            this.pbWFlooding.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbWFlooding.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWFlooding.Location = new System.Drawing.Point(8, 43);
            this.pbWFlooding.Name = "pbWFlooding";
            this.pbWFlooding.Size = new System.Drawing.Size(14, 15);
            this.pbWFlooding.TabIndex = 64;
            this.pbWFlooding.TabStop = false;
            // 
            // label70
            // 
            this.label70.AutoSize = true;
            this.label70.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label70.Location = new System.Drawing.Point(21, 43);
            this.label70.Name = "label70";
            this.label70.Size = new System.Drawing.Size(66, 15);
            this.label70.TabIndex = 63;
            this.label70.Text = "- Flooding";
            // 
            // pbIPC_commun
            // 
            this.pbIPC_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbIPC_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbIPC_commun.Location = new System.Drawing.Point(8, 457);
            this.pbIPC_commun.Name = "pbIPC_commun";
            this.pbIPC_commun.Size = new System.Drawing.Size(14, 15);
            this.pbIPC_commun.TabIndex = 62;
            this.pbIPC_commun.TabStop = false;
            // 
            // pbAir_A
            // 
            this.pbAir_A.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbAir_A.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbAir_A.Location = new System.Drawing.Point(8, 385);
            this.pbAir_A.Name = "pbAir_A";
            this.pbAir_A.Size = new System.Drawing.Size(14, 15);
            this.pbAir_A.TabIndex = 54;
            this.pbAir_A.TabStop = false;
            // 
            // pbGenerator_commun
            // 
            this.pbGenerator_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbGenerator_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbGenerator_commun.Location = new System.Drawing.Point(8, 439);
            this.pbGenerator_commun.Name = "pbGenerator_commun";
            this.pbGenerator_commun.Size = new System.Drawing.Size(14, 15);
            this.pbGenerator_commun.TabIndex = 61;
            this.pbGenerator_commun.TabStop = false;
            // 
            // pbSBMS_commun
            // 
            this.pbSBMS_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSBMS_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSBMS_commun.Location = new System.Drawing.Point(8, 475);
            this.pbSBMS_commun.Name = "pbSBMS_commun";
            this.pbSBMS_commun.Size = new System.Drawing.Size(14, 15);
            this.pbSBMS_commun.TabIndex = 53;
            this.pbSBMS_commun.TabStop = false;
            // 
            // pbGenerator
            // 
            this.pbGenerator.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbGenerator.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbGenerator.Location = new System.Drawing.Point(8, 421);
            this.pbGenerator.Name = "pbGenerator";
            this.pbGenerator.Size = new System.Drawing.Size(14, 15);
            this.pbGenerator.TabIndex = 60;
            this.pbGenerator.TabStop = false;
            // 
            // pbAir_commun
            // 
            this.pbAir_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbAir_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbAir_commun.Location = new System.Drawing.Point(8, 403);
            this.pbAir_commun.Name = "pbAir_commun";
            this.pbAir_commun.Size = new System.Drawing.Size(14, 15);
            this.pbAir_commun.TabIndex = 59;
            this.pbAir_commun.TabStop = false;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label33.Location = new System.Drawing.Point(21, 385);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(77, 15);
            this.label33.TabIndex = 52;
            this.label33.Text = "- A/C A Error";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label34.Location = new System.Drawing.Point(21, 457);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(91, 15);
            this.label34.TabIndex = 58;
            this.label34.Text = "- IPC Commun.";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label35.Location = new System.Drawing.Point(22, 475);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(104, 15);
            this.label35.TabIndex = 51;
            this.label35.Text = "- SBMS commun.";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label36.Location = new System.Drawing.Point(21, 439);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(130, 15);
            this.label36.TabIndex = 57;
            this.label36.Text = "- Generator Commun.";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label37.Location = new System.Drawing.Point(21, 421);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(102, 15);
            this.label37.TabIndex = 56;
            this.label37.Text = "- Generator Error";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label38.Location = new System.Drawing.Point(21, 403);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(105, 15);
            this.label38.TabIndex = 55;
            this.label38.Text = "- A/C A Commun.";
            // 
            // pbBcuUps_commun
            // 
            this.pbBcuUps_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbBcuUps_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbBcuUps_commun.Location = new System.Drawing.Point(8, 349);
            this.pbBcuUps_commun.Name = "pbBcuUps_commun";
            this.pbBcuUps_commun.Size = new System.Drawing.Size(14, 15);
            this.pbBcuUps_commun.TabIndex = 50;
            this.pbBcuUps_commun.TabStop = false;
            // 
            // pbACMeter_commun
            // 
            this.pbACMeter_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbACMeter_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbACMeter_commun.Location = new System.Drawing.Point(8, 277);
            this.pbACMeter_commun.Name = "pbACMeter_commun";
            this.pbACMeter_commun.Size = new System.Drawing.Size(14, 15);
            this.pbACMeter_commun.TabIndex = 42;
            this.pbACMeter_commun.TabStop = false;
            // 
            // pbAPU
            // 
            this.pbAPU.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbAPU.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbAPU.Location = new System.Drawing.Point(8, 259);
            this.pbAPU.Name = "pbAPU";
            this.pbAPU.Size = new System.Drawing.Size(14, 15);
            this.pbAPU.TabIndex = 41;
            this.pbAPU.TabStop = false;
            // 
            // pbBcuUpsLowCap
            // 
            this.pbBcuUpsLowCap.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbBcuUpsLowCap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbBcuUpsLowCap.Location = new System.Drawing.Point(8, 331);
            this.pbBcuUpsLowCap.Name = "pbBcuUpsLowCap";
            this.pbBcuUpsLowCap.Size = new System.Drawing.Size(14, 15);
            this.pbBcuUpsLowCap.TabIndex = 49;
            this.pbBcuUpsLowCap.TabStop = false;
            // 
            // pbHiH2Level
            // 
            this.pbHiH2Level.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbHiH2Level.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbHiH2Level.Location = new System.Drawing.Point(8, 241);
            this.pbHiH2Level.Name = "pbHiH2Level";
            this.pbHiH2Level.Size = new System.Drawing.Size(14, 15);
            this.pbHiH2Level.TabIndex = 40;
            this.pbHiH2Level.TabStop = false;
            // 
            // pbUpsAcPower
            // 
            this.pbUpsAcPower.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbUpsAcPower.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbUpsAcPower.Location = new System.Drawing.Point(8, 367);
            this.pbUpsAcPower.Name = "pbUpsAcPower";
            this.pbUpsAcPower.Size = new System.Drawing.Size(14, 15);
            this.pbUpsAcPower.TabIndex = 39;
            this.pbUpsAcPower.TabStop = false;
            // 
            // pbBcuApuStop
            // 
            this.pbBcuApuStop.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbBcuApuStop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbBcuApuStop.Location = new System.Drawing.Point(8, 313);
            this.pbBcuApuStop.Name = "pbBcuApuStop";
            this.pbBcuApuStop.Size = new System.Drawing.Size(14, 15);
            this.pbBcuApuStop.TabIndex = 48;
            this.pbBcuApuStop.TabStop = false;
            // 
            // pbSensorB_commun
            // 
            this.pbSensorB_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorB_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorB_commun.Location = new System.Drawing.Point(8, 223);
            this.pbSensorB_commun.Name = "pbSensorB_commun";
            this.pbSensorB_commun.Size = new System.Drawing.Size(14, 15);
            this.pbSensorB_commun.TabIndex = 38;
            this.pbSensorB_commun.TabStop = false;
            // 
            // pbBcuApuV
            // 
            this.pbBcuApuV.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbBcuApuV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbBcuApuV.Location = new System.Drawing.Point(8, 295);
            this.pbBcuApuV.Name = "pbBcuApuV";
            this.pbBcuApuV.Size = new System.Drawing.Size(14, 15);
            this.pbBcuApuV.TabIndex = 47;
            this.pbBcuApuV.TabStop = false;
            // 
            // pbSensorA_commun
            // 
            this.pbSensorA_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorA_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorA_commun.Location = new System.Drawing.Point(8, 205);
            this.pbSensorA_commun.Name = "pbSensorA_commun";
            this.pbSensorA_commun.Size = new System.Drawing.Size(14, 15);
            this.pbSensorA_commun.TabIndex = 37;
            this.pbSensorA_commun.TabStop = false;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label27.Location = new System.Drawing.Point(21, 277);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(126, 15);
            this.label27.TabIndex = 36;
            this.label27.Text = "- AC Meter Commun.";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label26.Location = new System.Drawing.Point(21, 259);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(126, 15);
            this.label26.TabIndex = 35;
            this.label26.Text = "- Auxiliary Power Unit";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label31.Location = new System.Drawing.Point(21, 349);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(147, 15);
            this.label31.TabIndex = 46;
            this.label31.Text = "- BCU ON (UPS Commu.)";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label25.Location = new System.Drawing.Point(21, 241);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(95, 15);
            this.label25.TabIndex = 34;
            this.label25.Text = "- High H₂ Levels";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label32.Location = new System.Drawing.Point(21, 367);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(96, 15);
            this.label32.TabIndex = 33;
            this.label32.Text = "- UPS AC power";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label30.Location = new System.Drawing.Point(21, 331);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(146, 15);
            this.label30.TabIndex = 45;
            this.label30.Text = "- BCU ON (UPS low cap.)";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label24.Location = new System.Drawing.Point(21, 223);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(123, 15);
            this.label24.TabIndex = 32;
            this.label24.Text = "- Sensor B_Commun.";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label23.Location = new System.Drawing.Point(21, 205);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(124, 15);
            this.label23.TabIndex = 31;
            this.label23.Text = "- Sensor A_Commun.";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label29.Location = new System.Drawing.Point(21, 313);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(131, 15);
            this.label29.TabIndex = 44;
            this.label29.Text = "- BCU ON (APU STOP)";
            // 
            // pbSensorB_RH
            // 
            this.pbSensorB_RH.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorB_RH.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorB_RH.Location = new System.Drawing.Point(8, 187);
            this.pbSensorB_RH.Name = "pbSensorB_RH";
            this.pbSensorB_RH.Size = new System.Drawing.Size(14, 15);
            this.pbSensorB_RH.TabIndex = 30;
            this.pbSensorB_RH.TabStop = false;
            // 
            // pbSensorB_UT
            // 
            this.pbSensorB_UT.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorB_UT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorB_UT.Location = new System.Drawing.Point(8, 169);
            this.pbSensorB_UT.Name = "pbSensorB_UT";
            this.pbSensorB_UT.Size = new System.Drawing.Size(14, 15);
            this.pbSensorB_UT.TabIndex = 29;
            this.pbSensorB_UT.TabStop = false;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label28.Location = new System.Drawing.Point(21, 295);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(110, 15);
            this.label28.TabIndex = 43;
            this.label28.Text = "- BCU ON (APU_V)";
            // 
            // pbSensorB_OT
            // 
            this.pbSensorB_OT.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorB_OT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorB_OT.Location = new System.Drawing.Point(8, 151);
            this.pbSensorB_OT.Name = "pbSensorB_OT";
            this.pbSensorB_OT.Size = new System.Drawing.Size(14, 15);
            this.pbSensorB_OT.TabIndex = 28;
            this.pbSensorB_OT.TabStop = false;
            // 
            // pbSensorA_RH
            // 
            this.pbSensorA_RH.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorA_RH.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorA_RH.Location = new System.Drawing.Point(8, 133);
            this.pbSensorA_RH.Name = "pbSensorA_RH";
            this.pbSensorA_RH.Size = new System.Drawing.Size(14, 15);
            this.pbSensorA_RH.TabIndex = 27;
            this.pbSensorA_RH.TabStop = false;
            // 
            // pbSensorA_UT
            // 
            this.pbSensorA_UT.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorA_UT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorA_UT.Location = new System.Drawing.Point(8, 115);
            this.pbSensorA_UT.Name = "pbSensorA_UT";
            this.pbSensorA_UT.Size = new System.Drawing.Size(14, 15);
            this.pbSensorA_UT.TabIndex = 26;
            this.pbSensorA_UT.TabStop = false;
            // 
            // pbSensorA_OT
            // 
            this.pbSensorA_OT.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbSensorA_OT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbSensorA_OT.Location = new System.Drawing.Point(8, 97);
            this.pbSensorA_OT.Name = "pbSensorA_OT";
            this.pbSensorA_OT.Size = new System.Drawing.Size(14, 15);
            this.pbSensorA_OT.TabIndex = 25;
            this.pbSensorA_OT.TabStop = false;
            // 
            // pbGENBreakTrip
            // 
            this.pbGENBreakTrip.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbGENBreakTrip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbGENBreakTrip.Location = new System.Drawing.Point(8, 79);
            this.pbGENBreakTrip.Name = "pbGENBreakTrip";
            this.pbGENBreakTrip.Size = new System.Drawing.Size(14, 15);
            this.pbGENBreakTrip.TabIndex = 24;
            this.pbGENBreakTrip.TabStop = false;
            // 
            // pbESSBreakTrip
            // 
            this.pbESSBreakTrip.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbESSBreakTrip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbESSBreakTrip.Location = new System.Drawing.Point(8, 61);
            this.pbESSBreakTrip.Name = "pbESSBreakTrip";
            this.pbESSBreakTrip.Size = new System.Drawing.Size(14, 15);
            this.pbESSBreakTrip.TabIndex = 23;
            this.pbESSBreakTrip.TabStop = false;
            // 
            // pb1stFireAlarm
            // 
            this.pb1stFireAlarm.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pb1stFireAlarm.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pb1stFireAlarm.Location = new System.Drawing.Point(8, 25);
            this.pb1stFireAlarm.Name = "pb1stFireAlarm";
            this.pb1stFireAlarm.Size = new System.Drawing.Size(14, 15);
            this.pb1stFireAlarm.TabIndex = 22;
            this.pb1stFireAlarm.TabStop = false;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label22.Location = new System.Drawing.Point(21, 187);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(85, 15);
            this.label22.TabIndex = 8;
            this.label22.Text = "- Sensor B_RH";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label21.Location = new System.Drawing.Point(21, 169);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(84, 15);
            this.label21.TabIndex = 7;
            this.label21.Text = "- Sensor B_UT";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label20.Location = new System.Drawing.Point(21, 151);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(85, 15);
            this.label20.TabIndex = 6;
            this.label20.Text = "- Sensor B_OT";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label19.Location = new System.Drawing.Point(21, 133);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(86, 15);
            this.label19.TabIndex = 5;
            this.label19.Text = "- Sensor A_RH";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label18.Location = new System.Drawing.Point(21, 115);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(85, 15);
            this.label18.TabIndex = 4;
            this.label18.Text = "- Sensor A_UT";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label17.Location = new System.Drawing.Point(21, 97);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(86, 15);
            this.label17.TabIndex = 3;
            this.label17.Text = "- Sensor A_OT";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label16.Location = new System.Drawing.Point(21, 79);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(150, 15);
            this.label16.TabIndex = 2;
            this.label16.Text = "- GEN AC Breaker tripped";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label14.Location = new System.Drawing.Point(21, 61);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(145, 15);
            this.label14.TabIndex = 1;
            this.label14.Text = "- ESS AC Breaker tripped";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label13.Location = new System.Drawing.Point(21, 25);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(93, 15);
            this.label13.TabIndex = 0;
            this.label13.Text = "- 1st  Fire Alarm";
            // 
            // gpProtect
            // 
            this.gpProtect.Controls.Add(this.pbUPS_commun);
            this.gpProtect.Controls.Add(this.label47);
            this.gpProtect.Controls.Add(this.pbUPSLowCap);
            this.gpProtect.Controls.Add(this.label48);
            this.gpProtect.Controls.Add(this.label15);
            this.gpProtect.Controls.Add(this.label46);
            this.gpProtect.Controls.Add(this.label39);
            this.gpProtect.Controls.Add(this.label45);
            this.gpProtect.Controls.Add(this.pbUPS);
            this.gpProtect.Controls.Add(this.label44);
            this.gpProtect.Controls.Add(this.pbH2Sensor);
            this.gpProtect.Controls.Add(this.label43);
            this.gpProtect.Controls.Add(this.pbHiH2);
            this.gpProtect.Controls.Add(this.label42);
            this.gpProtect.Controls.Add(this.pbHiMethane);
            this.gpProtect.Controls.Add(this.label41);
            this.gpProtect.Controls.Add(this.pbDoor);
            this.gpProtect.Controls.Add(this.label40);
            this.gpProtect.Controls.Add(this.pbPFlooding);
            this.gpProtect.Controls.Add(this.pb2stFireAlarm);
            this.gpProtect.Controls.Add(this.pbEmergency);
            this.gpProtect.Controls.Add(this.pbFireSys);
            this.gpProtect.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.gpProtect.Location = new System.Drawing.Point(982, 550);
            this.gpProtect.Name = "gpProtect";
            this.gpProtect.Size = new System.Drawing.Size(181, 234);
            this.gpProtect.TabIndex = 20;
            this.gpProtect.TabStop = false;
            this.gpProtect.Text = "Protection";
            // 
            // pbUPS_commun
            // 
            this.pbUPS_commun.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbUPS_commun.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbUPS_commun.Location = new System.Drawing.Point(8, 215);
            this.pbUPS_commun.Name = "pbUPS_commun";
            this.pbUPS_commun.Size = new System.Drawing.Size(14, 15);
            this.pbUPS_commun.TabIndex = 84;
            this.pbUPS_commun.TabStop = false;
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label47.Location = new System.Drawing.Point(21, 44);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(78, 15);
            this.label47.TabIndex = 64;
            this.label47.Text = "- Fire System";
            // 
            // pbUPSLowCap
            // 
            this.pbUPSLowCap.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbUPSLowCap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbUPSLowCap.Location = new System.Drawing.Point(8, 196);
            this.pbUPSLowCap.Name = "pbUPSLowCap";
            this.pbUPSLowCap.Size = new System.Drawing.Size(14, 15);
            this.pbUPSLowCap.TabIndex = 83;
            this.pbUPSLowCap.TabStop = false;
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label48.Location = new System.Drawing.Point(21, 25);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(93, 15);
            this.label48.TabIndex = 63;
            this.label48.Text = "- 2st  Fire Alarm";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label15.Location = new System.Drawing.Point(21, 215);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(96, 15);
            this.label15.TabIndex = 82;
            this.label15.Text = "- UPS Commun.";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label46.Location = new System.Drawing.Point(21, 63);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(78, 15);
            this.label46.TabIndex = 65;
            this.label46.Text = "- Emergency";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label39.Location = new System.Drawing.Point(21, 196);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(88, 15);
            this.label39.TabIndex = 81;
            this.label39.Text = "- UPS low cap.";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label45.Location = new System.Drawing.Point(21, 82);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(66, 15);
            this.label45.TabIndex = 66;
            this.label45.Text = "- Flooding";
            // 
            // pbUPS
            // 
            this.pbUPS.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbUPS.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbUPS.Location = new System.Drawing.Point(8, 177);
            this.pbUPS.Name = "pbUPS";
            this.pbUPS.Size = new System.Drawing.Size(14, 15);
            this.pbUPS.TabIndex = 80;
            this.pbUPS.TabStop = false;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label44.Location = new System.Drawing.Point(21, 101);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(44, 15);
            this.label44.TabIndex = 67;
            this.label44.Text = "- Door";
            // 
            // pbH2Sensor
            // 
            this.pbH2Sensor.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbH2Sensor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbH2Sensor.Location = new System.Drawing.Point(8, 158);
            this.pbH2Sensor.Name = "pbH2Sensor";
            this.pbH2Sensor.Size = new System.Drawing.Size(14, 15);
            this.pbH2Sensor.TabIndex = 79;
            this.pbH2Sensor.TabStop = false;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label43.Location = new System.Drawing.Point(21, 120);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(133, 15);
            this.label43.TabIndex = 68;
            this.label43.Text = "- High Methane Levels";
            // 
            // pbHiH2
            // 
            this.pbHiH2.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbHiH2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbHiH2.Location = new System.Drawing.Point(8, 139);
            this.pbHiH2.Name = "pbHiH2";
            this.pbHiH2.Size = new System.Drawing.Size(14, 15);
            this.pbHiH2.TabIndex = 78;
            this.pbHiH2.TabStop = false;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label42.Location = new System.Drawing.Point(21, 139);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(95, 15);
            this.label42.TabIndex = 69;
            this.label42.Text = "- High H₂ Levels";
            // 
            // pbHiMethane
            // 
            this.pbHiMethane.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbHiMethane.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbHiMethane.Location = new System.Drawing.Point(8, 120);
            this.pbHiMethane.Name = "pbHiMethane";
            this.pbHiMethane.Size = new System.Drawing.Size(14, 15);
            this.pbHiMethane.TabIndex = 77;
            this.pbHiMethane.TabStop = false;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label41.Location = new System.Drawing.Point(21, 158);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(130, 15);
            this.label41.TabIndex = 70;
            this.label41.Text = "- H₂ Sensor  Commun.";
            // 
            // pbDoor
            // 
            this.pbDoor.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbDoor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbDoor.Location = new System.Drawing.Point(8, 101);
            this.pbDoor.Name = "pbDoor";
            this.pbDoor.Size = new System.Drawing.Size(14, 15);
            this.pbDoor.TabIndex = 76;
            this.pbDoor.TabStop = false;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label40.Location = new System.Drawing.Point(21, 177);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(38, 15);
            this.label40.TabIndex = 71;
            this.label40.Text = "- UPS";
            // 
            // pbPFlooding
            // 
            this.pbPFlooding.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbPFlooding.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbPFlooding.Location = new System.Drawing.Point(8, 82);
            this.pbPFlooding.Name = "pbPFlooding";
            this.pbPFlooding.Size = new System.Drawing.Size(14, 15);
            this.pbPFlooding.TabIndex = 75;
            this.pbPFlooding.TabStop = false;
            // 
            // pb2stFireAlarm
            // 
            this.pb2stFireAlarm.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pb2stFireAlarm.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pb2stFireAlarm.Location = new System.Drawing.Point(8, 25);
            this.pb2stFireAlarm.Name = "pb2stFireAlarm";
            this.pb2stFireAlarm.Size = new System.Drawing.Size(14, 15);
            this.pb2stFireAlarm.TabIndex = 72;
            this.pb2stFireAlarm.TabStop = false;
            // 
            // pbEmergency
            // 
            this.pbEmergency.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbEmergency.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbEmergency.Location = new System.Drawing.Point(8, 63);
            this.pbEmergency.Name = "pbEmergency";
            this.pbEmergency.Size = new System.Drawing.Size(14, 15);
            this.pbEmergency.TabIndex = 74;
            this.pbEmergency.TabStop = false;
            // 
            // pbFireSys
            // 
            this.pbFireSys.BackgroundImage = global::ZFO01_UI.Properties.Resources.yellow_light_filled_128x128;
            this.pbFireSys.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbFireSys.Location = new System.Drawing.Point(8, 44);
            this.pbFireSys.Name = "pbFireSys";
            this.pbFireSys.Size = new System.Drawing.Size(14, 15);
            this.pbFireSys.TabIndex = 73;
            this.pbFireSys.TabStop = false;
            // 
            // gpRackInfo
            // 
            this.gpRackInfo.Controls.Add(this.Rack4Temp_min);
            this.gpRackInfo.Controls.Add(this.Rack4Temp_max);
            this.gpRackInfo.Controls.Add(this.Rack4V_min);
            this.gpRackInfo.Controls.Add(this.Rack4V_max);
            this.gpRackInfo.Controls.Add(this.Rack4Soh);
            this.gpRackInfo.Controls.Add(this.Rack4Soc);
            this.gpRackInfo.Controls.Add(this.Rack3Temp_min);
            this.gpRackInfo.Controls.Add(this.Rack3Temp_max);
            this.gpRackInfo.Controls.Add(this.Rack3V_min);
            this.gpRackInfo.Controls.Add(this.Rack3V_max);
            this.gpRackInfo.Controls.Add(this.Rack3Soh);
            this.gpRackInfo.Controls.Add(this.Rack3Soc);
            this.gpRackInfo.Controls.Add(this.Rack2Temp_min);
            this.gpRackInfo.Controls.Add(this.Rack2Temp_max);
            this.gpRackInfo.Controls.Add(this.Rack2V_min);
            this.gpRackInfo.Controls.Add(this.Rack2V_max);
            this.gpRackInfo.Controls.Add(this.Rack2Soh);
            this.gpRackInfo.Controls.Add(this.Rack2Soc);
            this.gpRackInfo.Controls.Add(this.Rack1Temp_min);
            this.gpRackInfo.Controls.Add(this.Rack1Temp_max);
            this.gpRackInfo.Controls.Add(this.Rack1V_min);
            this.gpRackInfo.Controls.Add(this.Rack1V_max);
            this.gpRackInfo.Controls.Add(this.Rack1Soh);
            this.gpRackInfo.Controls.Add(this.Rack1Soc);
            this.gpRackInfo.Controls.Add(this.label69);
            this.gpRackInfo.Controls.Add(this.label68);
            this.gpRackInfo.Controls.Add(this.label67);
            this.gpRackInfo.Controls.Add(this.label66);
            this.gpRackInfo.Controls.Add(this.label65);
            this.gpRackInfo.Controls.Add(this.label64);
            this.gpRackInfo.Controls.Add(this.label63);
            this.gpRackInfo.Controls.Add(this.label62);
            this.gpRackInfo.Controls.Add(this.label61);
            this.gpRackInfo.Controls.Add(this.label58);
            this.gpRackInfo.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.gpRackInfo.Location = new System.Drawing.Point(363, 418);
            this.gpRackInfo.Name = "gpRackInfo";
            this.gpRackInfo.Size = new System.Drawing.Size(399, 268);
            this.gpRackInfo.TabIndex = 13;
            this.gpRackInfo.TabStop = false;
            this.gpRackInfo.Text = "Rack info.";
            // 
            // Rack4Temp_min
            // 
            this.Rack4Temp_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack4Temp_min.Location = new System.Drawing.Point(323, 233);
            this.Rack4Temp_min.Name = "Rack4Temp_min";
            this.Rack4Temp_min.ReadOnly = true;
            this.Rack4Temp_min.Size = new System.Drawing.Size(60, 23);
            this.Rack4Temp_min.TabIndex = 47;
            // 
            // Rack4Temp_max
            // 
            this.Rack4Temp_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack4Temp_max.Location = new System.Drawing.Point(323, 198);
            this.Rack4Temp_max.Name = "Rack4Temp_max";
            this.Rack4Temp_max.ReadOnly = true;
            this.Rack4Temp_max.Size = new System.Drawing.Size(60, 23);
            this.Rack4Temp_max.TabIndex = 46;
            // 
            // Rack4V_min
            // 
            this.Rack4V_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack4V_min.Location = new System.Drawing.Point(323, 163);
            this.Rack4V_min.Name = "Rack4V_min";
            this.Rack4V_min.ReadOnly = true;
            this.Rack4V_min.Size = new System.Drawing.Size(60, 23);
            this.Rack4V_min.TabIndex = 45;
            // 
            // Rack4V_max
            // 
            this.Rack4V_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack4V_max.Location = new System.Drawing.Point(323, 128);
            this.Rack4V_max.Name = "Rack4V_max";
            this.Rack4V_max.ReadOnly = true;
            this.Rack4V_max.Size = new System.Drawing.Size(60, 23);
            this.Rack4V_max.TabIndex = 44;
            // 
            // Rack4Soh
            // 
            this.Rack4Soh.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack4Soh.Location = new System.Drawing.Point(323, 93);
            this.Rack4Soh.Name = "Rack4Soh";
            this.Rack4Soh.ReadOnly = true;
            this.Rack4Soh.Size = new System.Drawing.Size(60, 23);
            this.Rack4Soh.TabIndex = 43;
            // 
            // Rack4Soc
            // 
            this.Rack4Soc.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack4Soc.Location = new System.Drawing.Point(323, 58);
            this.Rack4Soc.Name = "Rack4Soc";
            this.Rack4Soc.ReadOnly = true;
            this.Rack4Soc.Size = new System.Drawing.Size(60, 23);
            this.Rack4Soc.TabIndex = 42;
            // 
            // Rack3Temp_min
            // 
            this.Rack3Temp_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack3Temp_min.Location = new System.Drawing.Point(246, 233);
            this.Rack3Temp_min.Name = "Rack3Temp_min";
            this.Rack3Temp_min.ReadOnly = true;
            this.Rack3Temp_min.Size = new System.Drawing.Size(60, 23);
            this.Rack3Temp_min.TabIndex = 41;
            // 
            // Rack3Temp_max
            // 
            this.Rack3Temp_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack3Temp_max.Location = new System.Drawing.Point(246, 197);
            this.Rack3Temp_max.Name = "Rack3Temp_max";
            this.Rack3Temp_max.ReadOnly = true;
            this.Rack3Temp_max.Size = new System.Drawing.Size(60, 23);
            this.Rack3Temp_max.TabIndex = 40;
            // 
            // Rack3V_min
            // 
            this.Rack3V_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack3V_min.Location = new System.Drawing.Point(246, 162);
            this.Rack3V_min.Name = "Rack3V_min";
            this.Rack3V_min.ReadOnly = true;
            this.Rack3V_min.Size = new System.Drawing.Size(60, 23);
            this.Rack3V_min.TabIndex = 39;
            // 
            // Rack3V_max
            // 
            this.Rack3V_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack3V_max.Location = new System.Drawing.Point(246, 127);
            this.Rack3V_max.Name = "Rack3V_max";
            this.Rack3V_max.ReadOnly = true;
            this.Rack3V_max.Size = new System.Drawing.Size(60, 23);
            this.Rack3V_max.TabIndex = 38;
            // 
            // Rack3Soh
            // 
            this.Rack3Soh.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack3Soh.Location = new System.Drawing.Point(246, 92);
            this.Rack3Soh.Name = "Rack3Soh";
            this.Rack3Soh.ReadOnly = true;
            this.Rack3Soh.Size = new System.Drawing.Size(60, 23);
            this.Rack3Soh.TabIndex = 37;
            // 
            // Rack3Soc
            // 
            this.Rack3Soc.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack3Soc.Location = new System.Drawing.Point(246, 57);
            this.Rack3Soc.Name = "Rack3Soc";
            this.Rack3Soc.ReadOnly = true;
            this.Rack3Soc.Size = new System.Drawing.Size(60, 23);
            this.Rack3Soc.TabIndex = 36;
            // 
            // Rack2Temp_min
            // 
            this.Rack2Temp_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack2Temp_min.Location = new System.Drawing.Point(169, 233);
            this.Rack2Temp_min.Name = "Rack2Temp_min";
            this.Rack2Temp_min.ReadOnly = true;
            this.Rack2Temp_min.Size = new System.Drawing.Size(60, 23);
            this.Rack2Temp_min.TabIndex = 35;
            // 
            // Rack2Temp_max
            // 
            this.Rack2Temp_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack2Temp_max.Location = new System.Drawing.Point(169, 198);
            this.Rack2Temp_max.Name = "Rack2Temp_max";
            this.Rack2Temp_max.ReadOnly = true;
            this.Rack2Temp_max.Size = new System.Drawing.Size(60, 23);
            this.Rack2Temp_max.TabIndex = 34;
            // 
            // Rack2V_min
            // 
            this.Rack2V_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack2V_min.Location = new System.Drawing.Point(169, 163);
            this.Rack2V_min.Name = "Rack2V_min";
            this.Rack2V_min.ReadOnly = true;
            this.Rack2V_min.Size = new System.Drawing.Size(60, 23);
            this.Rack2V_min.TabIndex = 33;
            // 
            // Rack2V_max
            // 
            this.Rack2V_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack2V_max.Location = new System.Drawing.Point(169, 128);
            this.Rack2V_max.Name = "Rack2V_max";
            this.Rack2V_max.ReadOnly = true;
            this.Rack2V_max.Size = new System.Drawing.Size(60, 23);
            this.Rack2V_max.TabIndex = 32;
            // 
            // Rack2Soh
            // 
            this.Rack2Soh.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack2Soh.Location = new System.Drawing.Point(169, 93);
            this.Rack2Soh.Name = "Rack2Soh";
            this.Rack2Soh.ReadOnly = true;
            this.Rack2Soh.Size = new System.Drawing.Size(60, 23);
            this.Rack2Soh.TabIndex = 31;
            // 
            // Rack2Soc
            // 
            this.Rack2Soc.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack2Soc.Location = new System.Drawing.Point(169, 58);
            this.Rack2Soc.Name = "Rack2Soc";
            this.Rack2Soc.ReadOnly = true;
            this.Rack2Soc.Size = new System.Drawing.Size(60, 23);
            this.Rack2Soc.TabIndex = 30;
            // 
            // Rack1Temp_min
            // 
            this.Rack1Temp_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack1Temp_min.Location = new System.Drawing.Point(92, 233);
            this.Rack1Temp_min.Name = "Rack1Temp_min";
            this.Rack1Temp_min.ReadOnly = true;
            this.Rack1Temp_min.Size = new System.Drawing.Size(60, 23);
            this.Rack1Temp_min.TabIndex = 29;
            // 
            // Rack1Temp_max
            // 
            this.Rack1Temp_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack1Temp_max.Location = new System.Drawing.Point(92, 198);
            this.Rack1Temp_max.Name = "Rack1Temp_max";
            this.Rack1Temp_max.ReadOnly = true;
            this.Rack1Temp_max.Size = new System.Drawing.Size(60, 23);
            this.Rack1Temp_max.TabIndex = 28;
            // 
            // Rack1V_min
            // 
            this.Rack1V_min.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack1V_min.Location = new System.Drawing.Point(92, 163);
            this.Rack1V_min.Name = "Rack1V_min";
            this.Rack1V_min.ReadOnly = true;
            this.Rack1V_min.Size = new System.Drawing.Size(60, 23);
            this.Rack1V_min.TabIndex = 27;
            // 
            // Rack1V_max
            // 
            this.Rack1V_max.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack1V_max.Location = new System.Drawing.Point(92, 128);
            this.Rack1V_max.Name = "Rack1V_max";
            this.Rack1V_max.ReadOnly = true;
            this.Rack1V_max.Size = new System.Drawing.Size(60, 23);
            this.Rack1V_max.TabIndex = 26;
            // 
            // Rack1Soh
            // 
            this.Rack1Soh.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack1Soh.Location = new System.Drawing.Point(92, 93);
            this.Rack1Soh.Name = "Rack1Soh";
            this.Rack1Soh.ReadOnly = true;
            this.Rack1Soh.Size = new System.Drawing.Size(60, 23);
            this.Rack1Soh.TabIndex = 25;
            // 
            // Rack1Soc
            // 
            this.Rack1Soc.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Rack1Soc.Location = new System.Drawing.Point(92, 58);
            this.Rack1Soc.Name = "Rack1Soc";
            this.Rack1Soc.ReadOnly = true;
            this.Rack1Soc.Size = new System.Drawing.Size(60, 23);
            this.Rack1Soc.TabIndex = 24;
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.Location = new System.Drawing.Point(6, 238);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(72, 20);
            this.label69.TabIndex = 9;
            this.label69.Text = "Temp.↓";
            // 
            // label68
            // 
            this.label68.AutoSize = true;
            this.label68.Location = new System.Drawing.Point(6, 202);
            this.label68.Name = "label68";
            this.label68.Size = new System.Drawing.Size(72, 20);
            this.label68.TabIndex = 8;
            this.label68.Text = "Temp.↑";
            // 
            // label67
            // 
            this.label67.AutoSize = true;
            this.label67.Location = new System.Drawing.Point(6, 166);
            this.label67.Name = "label67";
            this.label67.Size = new System.Drawing.Size(64, 20);
            this.label67.TabIndex = 7;
            this.label67.Text = "Volt. ↓";
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.Location = new System.Drawing.Point(6, 130);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(64, 20);
            this.label66.TabIndex = 6;
            this.label66.Text = "Volt. ↑";
            // 
            // label65
            // 
            this.label65.AutoSize = true;
            this.label65.Location = new System.Drawing.Point(6, 94);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(70, 20);
            this.label65.TabIndex = 5;
            this.label65.Text = "S.O.H %";
            // 
            // label64
            // 
            this.label64.AutoSize = true;
            this.label64.Location = new System.Drawing.Point(6, 58);
            this.label64.Name = "label64";
            this.label64.Size = new System.Drawing.Size(68, 20);
            this.label64.TabIndex = 4;
            this.label64.Text = "S.O.C %";
            // 
            // label63
            // 
            this.label63.AutoSize = true;
            this.label63.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label63.Location = new System.Drawing.Point(322, 24);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(71, 24);
            this.label63.TabIndex = 3;
            this.label63.Text = "Rack 4";
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label62.Location = new System.Drawing.Point(242, 24);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(71, 24);
            this.label62.TabIndex = 2;
            this.label62.Text = "Rack 3";
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label61.Location = new System.Drawing.Point(165, 24);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(71, 24);
            this.label61.TabIndex = 1;
            this.label61.Text = "Rack 2";
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label58.Location = new System.Drawing.Point(88, 24);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(71, 24);
            this.label58.TabIndex = 0;
            this.label58.Text = "Rack 1";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.textBox7);
            this.groupBox7.Controls.Add(this.txtPCSLineV);
            this.groupBox7.Controls.Add(this.txtPCSFault);
            this.groupBox7.Controls.Add(this.txtPCSDCLineV);
            this.groupBox7.Controls.Add(this.txtPCSTemp);
            this.groupBox7.Controls.Add(this.txtPCSFreqSupply);
            this.groupBox7.Controls.Add(this.txtPCSFreqRef);
            this.groupBox7.Controls.Add(this.txtPCSPower);
            this.groupBox7.Controls.Add(this.txtPCSMode);
            this.groupBox7.Controls.Add(this.txtTotalI);
            this.groupBox7.Controls.Add(this.txtActiveI);
            this.groupBox7.Controls.Add(this.txtFBStatus);
            this.groupBox7.Controls.Add(this.label57);
            this.groupBox7.Controls.Add(this.label59);
            this.groupBox7.Controls.Add(this.label60);
            this.groupBox7.Controls.Add(this.label53);
            this.groupBox7.Controls.Add(this.label54);
            this.groupBox7.Controls.Add(this.label55);
            this.groupBox7.Controls.Add(this.label56);
            this.groupBox7.Controls.Add(this.label51);
            this.groupBox7.Controls.Add(this.label52);
            this.groupBox7.Controls.Add(this.label50);
            this.groupBox7.Controls.Add(this.label49);
            this.groupBox7.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox7.Location = new System.Drawing.Point(782, 27);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(190, 327);
            this.groupBox7.TabIndex = 14;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "PCS Status";
            // 
            // textBox7
            // 
            this.textBox7.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.textBox7.Location = new System.Drawing.Point(112, 334);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(56, 23);
            this.textBox7.TabIndex = 23;
            // 
            // txtPCSLineV
            // 
            this.txtPCSLineV.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSLineV.Location = new System.Drawing.Point(121, 291);
            this.txtPCSLineV.Name = "txtPCSLineV";
            this.txtPCSLineV.ReadOnly = true;
            this.txtPCSLineV.Size = new System.Drawing.Size(56, 23);
            this.txtPCSLineV.TabIndex = 22;
            // 
            // txtPCSFault
            // 
            this.txtPCSFault.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSFault.Location = new System.Drawing.Point(121, 264);
            this.txtPCSFault.Name = "txtPCSFault";
            this.txtPCSFault.ReadOnly = true;
            this.txtPCSFault.Size = new System.Drawing.Size(56, 23);
            this.txtPCSFault.TabIndex = 21;
            // 
            // txtPCSDCLineV
            // 
            this.txtPCSDCLineV.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSDCLineV.Location = new System.Drawing.Point(121, 237);
            this.txtPCSDCLineV.Name = "txtPCSDCLineV";
            this.txtPCSDCLineV.ReadOnly = true;
            this.txtPCSDCLineV.Size = new System.Drawing.Size(56, 23);
            this.txtPCSDCLineV.TabIndex = 20;
            // 
            // txtPCSTemp
            // 
            this.txtPCSTemp.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSTemp.Location = new System.Drawing.Point(121, 210);
            this.txtPCSTemp.Name = "txtPCSTemp";
            this.txtPCSTemp.ReadOnly = true;
            this.txtPCSTemp.Size = new System.Drawing.Size(56, 23);
            this.txtPCSTemp.TabIndex = 19;
            // 
            // txtPCSFreqSupply
            // 
            this.txtPCSFreqSupply.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSFreqSupply.Location = new System.Drawing.Point(121, 183);
            this.txtPCSFreqSupply.Name = "txtPCSFreqSupply";
            this.txtPCSFreqSupply.ReadOnly = true;
            this.txtPCSFreqSupply.Size = new System.Drawing.Size(56, 23);
            this.txtPCSFreqSupply.TabIndex = 18;
            // 
            // txtPCSFreqRef
            // 
            this.txtPCSFreqRef.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSFreqRef.Location = new System.Drawing.Point(121, 156);
            this.txtPCSFreqRef.Name = "txtPCSFreqRef";
            this.txtPCSFreqRef.ReadOnly = true;
            this.txtPCSFreqRef.Size = new System.Drawing.Size(56, 23);
            this.txtPCSFreqRef.TabIndex = 17;
            // 
            // txtPCSPower
            // 
            this.txtPCSPower.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSPower.Location = new System.Drawing.Point(121, 129);
            this.txtPCSPower.Name = "txtPCSPower";
            this.txtPCSPower.ReadOnly = true;
            this.txtPCSPower.Size = new System.Drawing.Size(56, 23);
            this.txtPCSPower.TabIndex = 16;
            // 
            // txtPCSMode
            // 
            this.txtPCSMode.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPCSMode.Location = new System.Drawing.Point(121, 102);
            this.txtPCSMode.Name = "txtPCSMode";
            this.txtPCSMode.ReadOnly = true;
            this.txtPCSMode.Size = new System.Drawing.Size(56, 23);
            this.txtPCSMode.TabIndex = 15;
            // 
            // txtTotalI
            // 
            this.txtTotalI.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtTotalI.Location = new System.Drawing.Point(121, 75);
            this.txtTotalI.Name = "txtTotalI";
            this.txtTotalI.ReadOnly = true;
            this.txtTotalI.Size = new System.Drawing.Size(56, 23);
            this.txtTotalI.TabIndex = 14;
            // 
            // txtActiveI
            // 
            this.txtActiveI.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtActiveI.Location = new System.Drawing.Point(121, 48);
            this.txtActiveI.Name = "txtActiveI";
            this.txtActiveI.ReadOnly = true;
            this.txtActiveI.Size = new System.Drawing.Size(56, 23);
            this.txtActiveI.TabIndex = 13;
            // 
            // txtFBStatus
            // 
            this.txtFBStatus.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtFBStatus.Location = new System.Drawing.Point(121, 21);
            this.txtFBStatus.Name = "txtFBStatus";
            this.txtFBStatus.ReadOnly = true;
            this.txtFBStatus.Size = new System.Drawing.Size(56, 23);
            this.txtFBStatus.TabIndex = 12;
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label57.Location = new System.Drawing.Point(11, 294);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(77, 17);
            this.label57.TabIndex = 11;
            this.label57.Text = "Line Volt.：";
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label59.Location = new System.Drawing.Point(10, 267);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(51, 17);
            this.label59.TabIndex = 9;
            this.label59.Text = "Fault：";
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label60.Location = new System.Drawing.Point(10, 240);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(99, 17);
            this.label60.TabIndex = 8;
            this.label60.Text = "DC-Line Volt：";
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label53.Location = new System.Drawing.Point(10, 132);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(87, 17);
            this.label53.TabIndex = 7;
            this.label53.Text = "Power (kw)：";
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label54.Location = new System.Drawing.Point(10, 159);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(103, 17);
            this.label54.TabIndex = 6;
            this.label54.Text = "Freq. Ref. (Hz)：";
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label55.Location = new System.Drawing.Point(10, 186);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(119, 17);
            this.label55.TabIndex = 5;
            this.label55.Text = "Freq. Supply(Hz)：";
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label56.Location = new System.Drawing.Point(10, 213);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(111, 17);
            this.label56.TabIndex = 4;
            this.label56.Text = "Unit Temp. (℃)：";
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label51.Location = new System.Drawing.Point(10, 78);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(78, 17);
            this.label51.TabIndex = 3;
            this.label51.Text = "Total I (A)：";
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label52.Location = new System.Drawing.Point(10, 105);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(85, 17);
            this.label52.TabIndex = 2;
            this.label52.Text = "Op. Mode ：";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label50.Location = new System.Drawing.Point(10, 51);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(87, 17);
            this.label50.TabIndex = 1;
            this.label50.Text = "Active I (%)：";
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label49.Location = new System.Drawing.Point(10, 24);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(90, 17);
            this.label49.TabIndex = 0;
            this.label49.Text = "FB_GStatus：";
            // 
            // cbAskRackPerSec
            // 
            this.cbAskRackPerSec.AutoSize = true;
            this.cbAskRackPerSec.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cbAskRackPerSec.Location = new System.Drawing.Point(659, 399);
            this.cbAskRackPerSec.Name = "cbAskRackPerSec";
            this.cbAskRackPerSec.Size = new System.Drawing.Size(97, 21);
            this.cbAskRackPerSec.TabIndex = 22;
            this.cbAskRackPerSec.Text = "Ask per sec.";
            this.cbAskRackPerSec.UseVisualStyleBackColor = true;
            this.cbAskRackPerSec.CheckedChanged += new System.EventHandler(this.cbAskRackPerSec_CheckedChanged);
            // 
            // cbHB
            // 
            this.cbHB.AutoSize = true;
            this.cbHB.Location = new System.Drawing.Point(212, 355);
            this.cbHB.Name = "cbHB";
            this.cbHB.Size = new System.Drawing.Size(119, 19);
            this.cbHB.TabIndex = 23;
            this.cbHB.Text = "Show Heart Beat";
            this.cbHB.UseVisualStyleBackColor = true;
            this.cbHB.CheckedChanged += new System.EventHandler(this.cbHB_CheckedChanged);
            // 
            // btnSysShutdown
            // 
            this.btnSysShutdown.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnSysShutdown.Location = new System.Drawing.Point(395, 237);
            this.btnSysShutdown.Name = "btnSysShutdown";
            this.btnSysShutdown.Size = new System.Drawing.Size(150, 56);
            this.btnSysShutdown.TabIndex = 21;
            this.btnSysShutdown.Text = "System Shutdown";
            this.btnSysShutdown.UseVisualStyleBackColor = true;
            // 
            // btnMGAutoRun
            // 
            this.btnMGAutoRun.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnMGAutoRun.Location = new System.Drawing.Point(395, 174);
            this.btnMGAutoRun.Name = "btnMGAutoRun";
            this.btnMGAutoRun.Size = new System.Drawing.Size(150, 56);
            this.btnMGAutoRun.TabIndex = 18;
            this.btnMGAutoRun.Text = "MicroGrid Auto Run";
            this.btnMGAutoRun.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1176, 796);
            this.Controls.Add(this.cbHB);
            this.Controls.Add(this.cbAskRackPerSec);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.gpRackInfo);
            this.Controls.Add(this.btnSysShutdown);
            this.Controls.Add(this.gpProtect);
            this.Controls.Add(this.gpWarning);
            this.Controls.Add(this.btnMGAutoRun);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.btnClearLog);
            this.Controls.Add(this.btnAskRackData);
            this.Controls.Add(this.richtxtLog);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gpUPSStatus);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gpConnectStatus);
            this.Controls.Add(this.labRealTime);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "ZFO01 ControlPanel V1.0";
            this.gpConnectStatus.ResumeLayout(false);
            this.gpConnectStatus.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSBMSheart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIPCheart)).EndInit();
            this.gpUPSStatus.ResumeLayout(false);
            this.gpUPSStatus.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbHVStatus)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FreqUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPCSStatus)).EndInit();
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbDCSwStatus)).EndInit();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreChgStatus)).EndInit();
            this.gpWarning.ResumeLayout(false);
            this.gpWarning.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWFlooding)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIPC_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAir_A)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGenerator_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSBMS_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGenerator)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAir_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuUps_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbACMeter_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAPU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuUpsLowCap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHiH2Level)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUpsAcPower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuApuStop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBcuApuV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_RH)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_UT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorB_OT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_RH)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_UT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSensorA_OT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGENBreakTrip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbESSBreakTrip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb1stFireAlarm)).EndInit();
            this.gpProtect.ResumeLayout(false);
            this.gpProtect.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUPS_commun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUPSLowCap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbUPS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbH2Sensor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHiH2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHiMethane)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDoor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPFlooding)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2stFireAlarm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEmergency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFireSys)).EndInit();
            this.gpRackInfo.ResumeLayout(false);
            this.gpRackInfo.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label labRealTime;
        private System.Windows.Forms.GroupBox gpConnectStatus;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIPCPort;
        private System.Windows.Forms.TextBox txtIPCIP;
        private System.Windows.Forms.Button btnIPCDisconnect;
        private System.Windows.Forms.Button btnIPCConnect;
        private System.Windows.Forms.Button btnPCSConnect;
        private System.Windows.Forms.Button btnPCSDisconnect;
        private System.Windows.Forms.TextBox txtPCSPort;
        private System.Windows.Forms.TextBox txtPCSIP;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label HeartbeatSBMS;
        private System.Windows.Forms.Label HeartbeatIPC;
        private System.Windows.Forms.GroupBox gpUPSStatus;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUPSOutput_V;
        private System.Windows.Forms.TextBox txtUPSRemainTime;
        private System.Windows.Forms.TextBox txtUPSOutput_Load;
        private System.Windows.Forms.TextBox txtUPSsoc;
        private System.Windows.Forms.TextBox txtUPSBat_V;
        private System.Windows.Forms.TextBox txtUPSInput_V;
        private System.Windows.Forms.TextBox txtUPSOutput_P;
        private System.Windows.Forms.TextBox txtUPSOutput_I;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RichTextBox richtxtLog;
        private System.Windows.Forms.Button btnAskRackData;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnHVAlarmReset;
        private System.Windows.Forms.Button btnHVOpen;
        private System.Windows.Forms.Button btnHVClose;
        private System.Windows.Forms.Button btnPCSAlarmReset;
        private System.Windows.Forms.Button btnPCSRunMicGrid;
        private System.Windows.Forms.Button btnPCSStopMicGrid;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnPrechgSWClose;
        private System.Windows.Forms.Button btnPrechgSWOpen;
        private System.Windows.Forms.Button btnDCSWClose;
        private System.Windows.Forms.Button btnDCSWOpen;
        private System.Windows.Forms.PictureBox pbHVStatus;
        private System.Windows.Forms.PictureBox pbSBMSheart;
        private System.Windows.Forms.PictureBox pbIPCheart;
        private System.Windows.Forms.GroupBox gpWarning;
        private System.Windows.Forms.GroupBox gpProtect;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.PictureBox pbSensorB_RH;
        private System.Windows.Forms.PictureBox pbSensorB_UT;
        private System.Windows.Forms.PictureBox pbSensorB_OT;
        private System.Windows.Forms.PictureBox pbSensorA_RH;
        private System.Windows.Forms.PictureBox pbSensorA_UT;
        private System.Windows.Forms.PictureBox pbSensorA_OT;
        private System.Windows.Forms.PictureBox pbGENBreakTrip;
        private System.Windows.Forms.PictureBox pbESSBreakTrip;
        private System.Windows.Forms.PictureBox pb1stFireAlarm;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.PictureBox pbACMeter_commun;
        private System.Windows.Forms.PictureBox pbAPU;
        private System.Windows.Forms.PictureBox pbHiH2Level;
        private System.Windows.Forms.PictureBox pbUpsAcPower;
        private System.Windows.Forms.PictureBox pbSensorB_commun;
        private System.Windows.Forms.PictureBox pbSensorA_commun;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.PictureBox pbBcuUps_commun;
        private System.Windows.Forms.PictureBox pbBcuUpsLowCap;
        private System.Windows.Forms.PictureBox pbBcuApuStop;
        private System.Windows.Forms.PictureBox pbBcuApuV;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.PictureBox pbIPC_commun;
        private System.Windows.Forms.PictureBox pbAir_A;
        private System.Windows.Forms.PictureBox pbGenerator_commun;
        private System.Windows.Forms.PictureBox pbSBMS_commun;
        private System.Windows.Forms.PictureBox pbGenerator;
        private System.Windows.Forms.PictureBox pbAir_commun;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.PictureBox pbUPS_commun;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.PictureBox pbUPSLowCap;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.PictureBox pbUPS;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.PictureBox pbH2Sensor;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.PictureBox pbHiH2;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.PictureBox pbHiMethane;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.PictureBox pbDoor;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.PictureBox pbPFlooding;
        private System.Windows.Forms.PictureBox pb2stFireAlarm;
        private System.Windows.Forms.PictureBox pbEmergency;
        private System.Windows.Forms.PictureBox pbFireSys;
        private System.Windows.Forms.GroupBox gpRackInfo;
        private System.Windows.Forms.PictureBox pbPreChgStatus;
        private System.Windows.Forms.PictureBox pbDCSwStatus;
        private System.Windows.Forms.PictureBox pbPCSStatus;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.Label label56;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.TextBox txtPCSPower;
        private System.Windows.Forms.TextBox txtPCSMode;
        private System.Windows.Forms.TextBox txtTotalI;
        private System.Windows.Forms.TextBox txtActiveI;
        private System.Windows.Forms.TextBox txtFBStatus;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.TextBox txtPCSLineV;
        private System.Windows.Forms.TextBox txtPCSFault;
        private System.Windows.Forms.TextBox txtPCSDCLineV;
        private System.Windows.Forms.TextBox txtPCSTemp;
        private System.Windows.Forms.TextBox txtPCSFreqSupply;
        private System.Windows.Forms.TextBox txtPCSFreqRef;
        private System.Windows.Forms.TextBox Rack1Temp_min;
        private System.Windows.Forms.TextBox Rack1Temp_max;
        private System.Windows.Forms.TextBox Rack1V_min;
        private System.Windows.Forms.TextBox Rack1V_max;
        private System.Windows.Forms.TextBox Rack1Soh;
        private System.Windows.Forms.TextBox Rack1Soc;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.Label label68;
        private System.Windows.Forms.Label label67;
        private System.Windows.Forms.Label label66;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.Label label64;
        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.TextBox Rack4Temp_min;
        private System.Windows.Forms.TextBox Rack4Temp_max;
        private System.Windows.Forms.TextBox Rack4V_min;
        private System.Windows.Forms.TextBox Rack4V_max;
        private System.Windows.Forms.TextBox Rack4Soh;
        private System.Windows.Forms.TextBox Rack4Soc;
        private System.Windows.Forms.TextBox Rack3Temp_min;
        private System.Windows.Forms.TextBox Rack3Temp_max;
        private System.Windows.Forms.TextBox Rack3V_min;
        private System.Windows.Forms.TextBox Rack3V_max;
        private System.Windows.Forms.TextBox Rack3Soh;
        private System.Windows.Forms.TextBox Rack3Soc;
        private System.Windows.Forms.TextBox Rack2Temp_min;
        private System.Windows.Forms.TextBox Rack2Temp_max;
        private System.Windows.Forms.TextBox Rack2V_min;
        private System.Windows.Forms.TextBox Rack2V_max;
        private System.Windows.Forms.TextBox Rack2Soh;
        private System.Windows.Forms.TextBox Rack2Soc;
        private System.Windows.Forms.CheckBox cbAskRackPerSec;
        private System.Windows.Forms.PictureBox pbWFlooding;
        private System.Windows.Forms.Label label70;
        private System.Windows.Forms.Button btPcsAcbSwClose;
        private System.Windows.Forms.Button btPcsAcbSwOpen;
        private System.Windows.Forms.CheckBox cbHB;
        private System.Windows.Forms.NumericUpDown FreqUpDown;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Button btnFreqAccept;
        private System.Windows.Forms.Button btnSysShutdown;
        private System.Windows.Forms.Button btnMGAutoRun;
    }
}

