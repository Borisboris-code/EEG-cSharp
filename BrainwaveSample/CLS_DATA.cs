using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;


namespace FirstChart
{
    class CLS_DATA
    {
        public static double dDeltaPercent;
        public static double dThetaPercent;
        public static double dLowAlphaPercent;
        public static double dHighAlphaPercent;
        public static double dLowBetaPercent;
        public static double dHighBetaPercent;
        public static double dLowGammaPercent;
        public static double dHighGammaPercent;

        public static float fMed = 0;
        public static float fAtt = 0;

        public static List<CLS_RAW_DATA> listRaw = new List<CLS_RAW_DATA>();
        public static bool bRecording = false;
        public static double dAttAvg = 0;
        public static double dMedAvg = 0;

        //-----------------------------------------------
        public CLS_DATA() {}
        //-----------------------------------------------
        public void Add(CLS_RAW_DATA _clsRawData)
        {
            fAtt = _clsRawData.fAttention;
            fMed = _clsRawData.fMeditation;

            dDeltaPercent = _clsRawData.fDelta / 2500000;
            dThetaPercent = _clsRawData.fTheta / 450000;
            dLowAlphaPercent =  _clsRawData.fLowAlpha / 150000;
            dHighAlphaPercent = _clsRawData.fHighAlpha / 150000;
            dLowBetaPercent = _clsRawData.fLowBeta / 150000;
            dHighBetaPercent = _clsRawData.fHighBeta / 150000;
            dLowGammaPercent = _clsRawData.fLowGamma / 150000;
            dHighGammaPercent = _clsRawData.fHighGamma / 150000;

            if (dDeltaPercent > 100) dDeltaPercent = 100;
            if (dThetaPercent > 100) dThetaPercent = 100;
            if (dLowAlphaPercent > 100) dLowAlphaPercent = 100;
            if (dHighAlphaPercent > 100) dHighAlphaPercent = 100;
            if (dLowBetaPercent > 100) dLowBetaPercent = 100;
            if (dHighBetaPercent > 100) dHighBetaPercent = 100;
            if (dLowGammaPercent > 100) dLowGammaPercent = 100;
            if (dHighGammaPercent > 100) dHighGammaPercent = 100;

            if(bRecording)
            {
                listRaw.Add(_clsRawData);
            }
        }
        //-----------------------------------------------
        public void GetAverage()
        {
            if (listRaw.Count == 0)
            {
                dAttAvg = 0;
                dMedAvg = 0;
                return;
            }

            double dAttSum = 0, dMedSum = 0;
            for(int aa=0; aa<listRaw.Count; aa++)
            {
                dAttSum += listRaw[aa].fAttention;
                dMedSum += listRaw[aa].fMeditation;
            }
            dAttAvg = dAttSum / (double)listRaw.Count;
            dMedAvg = dMedSum / (double)listRaw.Count;
        }
        //-----------------------------------------------
        public void WriteFile(string _strFile)
        {
            string strVal = "Good Signal(0~100),Attention,Meditation,Delta,Theta,Low Alpha,High Alpha,Low Beta,High Beta,Low Gamma,High Gamma\n";
            for (int ii = 0; ii < listRaw.Count; ii++)
            {
                strVal = strVal
                    + (int)listRaw[ii].fGoodSignal + ","
                    + (int)listRaw[ii].fAttention + ","
                    + (int)listRaw[ii].fMeditation + ","
                    + (int)listRaw[ii].fDelta + ","
                    + (int)listRaw[ii].fTheta + ","
                    + (int)listRaw[ii].fLowAlpha + ","
                    + (int)listRaw[ii].fHighAlpha + ","
                    + (int)listRaw[ii].fLowBeta + ","
                    + (int)listRaw[ii].fHighBeta + ","
                    + (int)listRaw[ii].fLowGamma + ","
                    + (int)listRaw[ii].fHighGamma
                    + "\n";
            }
            StreamWriter streamWriter = new StreamWriter(_strFile);
            streamWriter.Write(strVal);
            streamWriter.Close();
        }
        //-----------------------------------------------
    }
}
