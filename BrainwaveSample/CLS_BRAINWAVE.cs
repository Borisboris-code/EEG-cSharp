using System;
using System.Management;
using NeuroSky.ThinkGear;

namespace FirstChart
{
    class CLS_BRAINWAVE
    {
        CLS_DATA clsData = new CLS_DATA();

        static NeuroSky.ThinkGear.Connector connector;
        public static bool bConnected = false;
        public static int iGoodSignal = 0;

        //-----------------------------------------------------------------------------------
        public CLS_BRAINWAVE() { }
        //-----------------------------------------------------------------------------------
        public void Connect()
        {
            connector = new Connector();
            connector.DeviceConnected += new EventHandler(OnDeviceConnected);
            connector.DeviceConnectFail += new EventHandler(OnDeviceConnectFail);
            connector.DeviceDisconnected += new EventHandler(OnDeviceDisconnected);
            connector.ConnectScan();
        }
        //-----------------------------------------------------------------------------------
        public void Disconnect()
        {
            if (connector != null)
                connector.Close();
        }
        //-----------------------------------------------------------------------------------
        void OnDeviceConnected(object sender, EventArgs e)
        {
            Connector.DeviceEventArgs de = (Connector.DeviceEventArgs)e;
            de.Device.DataReceived += new EventHandler(OnDataReceived);

            bConnected = true;
        }
        //-----------------------------------------------------------------------------------
        void OnDeviceConnectFail(object sender, EventArgs e)
        {
            bConnected = false;
        }
        //-----------------------------------------------------------------------------------
        void OnDeviceDisconnected(object sender, EventArgs e)
        {
            bConnected = false;
        }
        //-----------------------------------------------------------------------------------
        void OnDataReceived(object sender, EventArgs e)
        {
            Device.DataEventArgs de = (Device.DataEventArgs)e;
            DataRow[] tempDataRowArray = de.DataRowArray;

            TGParser tgParser = new TGParser();
            tgParser.Read(de.DataRowArray);

            float fPoorSignal = 0;

            CLS_RAW_DATA newData = new CLS_RAW_DATA();
            newData.fPoorSignal = 0;

            for (int ii = 0; ii < tgParser.ParsedData.Length; ii++)
            {
                if (tgParser.ParsedData[ii].ContainsKey("PoorSignal"))
                {
                    fPoorSignal = Convert.ToSingle(tgParser.ParsedData[ii]["PoorSignal"]);
                    newData.fPoorSignal = fPoorSignal;
                    newData.fGoodSignal = (200 - fPoorSignal) / 2;
                    iGoodSignal = Convert.ToInt32(newData.fGoodSignal);
                }
                if (tgParser.ParsedData[ii].ContainsKey("Attention"))
                {
                    newData.fAttention = Convert.ToSingle(tgParser.ParsedData[ii]["Attention"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("Meditation"))
                {
                    newData.fMeditation = Convert.ToSingle(tgParser.ParsedData[ii]["Meditation"]);

                    clsData.Add(newData);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerDelta"))
                {
                    newData.fDelta = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerDelta"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerTheta"))
                {
                    newData.fTheta = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerTheta"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerAlpha1"))
                {
                    newData.fLowAlpha = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerAlpha1"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerAlpha2"))
                {
                    newData.fHighAlpha = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerAlpha2"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerBeta1"))
                {
                    newData.fLowBeta = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerBeta1"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerBeta2"))
                {
                    newData.fHighBeta = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerBeta2"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerGamma1"))
                {
                    newData.fLowGamma = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerGamma1"]);
                }
                if (tgParser.ParsedData[ii].ContainsKey("EegPowerGamma2"))
                {
                    newData.fHighGamma = Convert.ToSingle(tgParser.ParsedData[ii]["EegPowerGamma2"]);
                }
            }
        }
        //-----------------------------------------------------------------------------------
    }
}
