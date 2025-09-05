namespace WKG.General
{
    public static class Extensions
    {
        #region Methods

        public static T DeepClone<T>(this T toClone)
        {
            T t = default(T);
            try
            {
                if (toClone != null)
                    t = System.Text.Json.JsonSerializer.Deserialize<T>(System.Text.Json.JsonSerializer.Serialize<T>(toClone));
            }
            catch { }
            return t;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name = "data" ></ param >
        /// < param name="largeData">please set large data true, when size is larger 4 MB</param>
        /// <returns></returns>
        public static string ToJsonText(this object data)
        {
            string json = "";
            try
            {
                json = data.ToJsonText(out _);
            }
            catch { }
            return json;
        }
        public static string ToJsonText(this object data, out string errorMsg)
        {
            string json = "";
            errorMsg = "";
            try
            {
                json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            }
            catch (Exception ex)
            {
                errorMsg = ex?.ToString();
            }
            return json;
        }
        public static T ToJsonObject<T>(this string json)
        {
            string ss = "";
            T t = default(T);
            try
            {
                t = json.ToJsonObject<T>(out ss);
            }
            catch (Exception ex)
            {
                ss = ex.ToString();
            }
            return t;
        }
        public static T ToJsonObject<T>(this string json, out string errorMsg)
        {
            errorMsg = "";
            T t = default(T);
            try
            {
                t = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
            }
            catch (Exception ex)
            {
                errorMsg = ex?.ToString();
            }
            return t;
        }
        public static object ToJsonObject(this string json, Type type)
        {
            object t = null;
            try
            {
                t = json.ToJsonObject(type, out _);
            }
            catch (Exception ex)
            {
            }
            return t;
        }
        public static object ToJsonObject(this string json, Type type, out string errorMsg)
        {
            errorMsg = "";
            object t = null;
            try
            {
                t = Newtonsoft.Json.JsonConvert.DeserializeObject(json, type);
            }
            catch (Exception ex)
            {
                errorMsg = ex?.ToString();
            }
            return t;
        }
        public static string GetStringValue(this bool value)
        {
            return value ? "true" : "false";
        }
        public static string FormatDate(string DateText, string InpFormat, string OutFormat)
        {
            string[] tmpDate;
            DateTime dt = new DateTime();
            switch (InpFormat)
            {
                case "DD-MMM-YYYY-1":
                    {
                        tmpDate = DateText.Split('-');
                        dt = new DateTime(int.Parse(tmpDate[2]), int.Parse(GetIntMonth(tmpDate[1])), int.Parse(tmpDate[0]));
                        dt = dt.AddDays(LfConvertToDouble("1.00"));
                        break;
                    }
                case "YYYY-MM-DD":
                    {
                        tmpDate = DateText.Split('-');
                        dt = new DateTime(int.Parse(tmpDate[0]), int.Parse(tmpDate[1]), int.Parse(tmpDate[2]));
                        break;
                    }
                case "DD/MM/YYYY":
                    {
                        tmpDate = DateText.Split('/');
                        dt = new DateTime(int.Parse(tmpDate[2]), int.Parse(tmpDate[1]), int.Parse(tmpDate[0]));
                        break;
                    }
                case "DD-MMM-YYYY":
                    {
                        tmpDate = DateText.Split('-');
                        dt = new DateTime(int.Parse(tmpDate[2]), int.Parse(GetIntMonth(tmpDate[1])), int.Parse(tmpDate[0]));
                        break;
                    }
            }
            return dt.ToString(OutFormat);
        }

        public static string GetIntMonth(string sShortMonth)
        {
            string sRtnVal = string.Empty;
            switch (sShortMonth.ToUpper())
            {
                case "JAN":
                    sRtnVal = "01";
                    break;
                case "FEB":
                    sRtnVal = "02";
                    break;
                case "MAR":
                    sRtnVal = "03";
                    break;
                case "APR":
                    sRtnVal = "04";
                    break;
                case "MAY":
                    sRtnVal = "05";
                    break;
                case "JUN":
                    sRtnVal = "06";
                    break;
                case "JUL":
                    sRtnVal = "07";
                    break;
                case "AUG":
                    sRtnVal = "08";
                    break;
                case "SEP":
                    sRtnVal = "09";
                    break;
                case "OCT":
                    sRtnVal = "10";
                    break;
                case "NOV":
                    sRtnVal = "11";
                    break;
                case "DEC":
                    sRtnVal = "12";
                    break;
            }
            return sRtnVal;
        }

        public static double LfConvertToDouble(string sValue)
        {
            double iRtnValu = 0;
            try
            {
                iRtnValu = double.Parse(sValue);
            }
            catch
            { }
            return iRtnValu;
        }
        public static int LfConvertToInt(string sValue)
        {
            int iRtnValu = 0;
            try
            {
                iRtnValu = int.Parse(sValue);
            }
            catch
            { }
            return iRtnValu;
        }
        public static string LfRoundAmount(string sValue)
        {
            string iRtnValu = "0";
            try
            {
                iRtnValu = double.Parse(sValue).ToString("#0.00");
            }
            catch
            { }
            return iRtnValu;
        }

        public static string FormatUserInput(string sValue)
        {
            string RtnValu = "";
            if (sValue != null)
            {
                RtnValu = sValue.Replace("'", "''");
            }
            return RtnValu;
        }

        public static string FormatApiInput(string sValue)
        {
            string RtnValu = "";
            if (sValue != null)
            {
                RtnValu = sValue.Replace("'", "''");
                RtnValu = sValue.Replace("\"", "\\\"");
            }
            return RtnValu;
        }

        public static string GetDateinFormat(string dt)
        {
            int DLocation = dt.IndexOf('D') > 0 ? dt.IndexOf('D') : 0;
            int TLocation = dt.IndexOf('T') > 0 ? dt.IndexOf('T') : 0;
            int HLocation = dt.IndexOf('H') > 0 ? dt.IndexOf('H') : 0;
            int MLocation = dt.IndexOf('M') > 0 ? dt.IndexOf('M') : 0;
            int SLocation = dt.IndexOf('S') > 0 ? dt.IndexOf('S') : 0;
            string result = "";
            if (DLocation > 0)
            {
                result = dt.Substring(1, (DLocation - 1)) + " Days";
            }
            if (TLocation > 0)
            {
                if (HLocation > 0)
                {
                    string val = dt.Substring(TLocation + 1, (HLocation - TLocation) - 1);
                    val = val == null ? "0" : val;
                    result += val + " Hours";
                }
                if (MLocation > 0)
                {
                    string val = dt.Substring(Convert.ToInt32(HLocation.ToString() ?? TLocation.ToString()) + 1, MLocation - Convert.ToInt32(HLocation.ToString() ?? TLocation.ToString()) - 1);
                    val = val == null ? "0" : val;
                    result += val + " Minutes";
                }
                if (SLocation > 0)
                {
                    string val = dt.Substring(Convert.ToInt32(MLocation.ToString() ?? TLocation.ToString()) + 1, SLocation - Convert.ToInt32(MLocation.ToString() ?? TLocation.ToString()) - 1);
                    val = val == null ? "0" : val;
                    result += val + " Seconds";
                }
            }
            return result;
        }

        public static string GetDays(string dt)
        {
            int DLocation = dt.IndexOf('D') > 0 ? dt.IndexOf('D') : 0;
            int TLocation = dt.IndexOf('T') > 0 ? dt.IndexOf('T') : 0;
            int HLocation = dt.IndexOf('H') > 0 ? dt.IndexOf('H') : 0;
            int MLocation = dt.IndexOf('M') > 0 ? dt.IndexOf('M') : 0;
            int SLocation = dt.IndexOf('S') > 0 ? dt.IndexOf('S') : 0;
            string result = "";
            if (DLocation > 0)
            {
                result = dt.Substring(1, (DLocation - 1));
            }
            return result;
        }

        public static string GetHours(string dt)
        {
            int DLocation = dt.IndexOf('D') > 0 ? dt.IndexOf('D') : 0;
            int TLocation = dt.IndexOf('T') > 0 ? dt.IndexOf('T') : 0;
            int HLocation = dt.IndexOf('H') > 0 ? dt.IndexOf('H') : 0;
            int MLocation = dt.IndexOf('M') > 0 ? dt.IndexOf('M') : 0;
            int SLocation = dt.IndexOf('S') > 0 ? dt.IndexOf('S') : 0;
            string result = "";
            if (TLocation > 0)
            {
                if (HLocation > 0)
                {
                    string val = dt.Substring(TLocation + 1, (HLocation - TLocation) - 1);
                    val = val == null ? "0" : val;
                    result += val;
                }
            }
            return result;
        }

        public static string GetMinutes(string dt)
        {
            int DLocation = dt.IndexOf('D') > 0 ? dt.IndexOf('D') : 0;
            int TLocation = dt.IndexOf('T') > 0 ? dt.IndexOf('T') : 0;
            int HLocation = dt.IndexOf('H') > 0 ? dt.IndexOf('H') : 0;
            int MLocation = dt.IndexOf('M') > 0 ? dt.IndexOf('M') : 0;
            int SLocation = dt.IndexOf('S') > 0 ? dt.IndexOf('S') : 0;
            string result = "";
            if (TLocation > 0)
            {
                if (MLocation > 0)
                {
                    string val = dt.Substring(Convert.ToInt32(HLocation.ToString() ?? TLocation.ToString()) + 1, MLocation - Convert.ToInt32(HLocation.ToString() ?? TLocation.ToString()) - 1);
                    val = val == null ? "0" : val;
                    result += val;
                }
            }
            return result;
        }

        public static string DateSplit(string Data, Char[] SplitSymbol, int SplitIndex)
        {
            string sResult = string.Empty;
            try
            {
                string[] arysplt = Data.Split(SplitSymbol);
                sResult = arysplt[SplitIndex];
            }
            catch { }
            return sResult;
        }



        public static bool Validatedate(string sdate, string sdbdate)
        {
            bool bStatus = false;
            try
            {

                sdate = sdate.Contains("/") ? (WKG.General.Extensions.FormatDate(WKG.General.Extensions.DateSplit(sdate, new char[] { ' ' }, 0),
                                                        "DD/MM/YYYY", "dd-MMM-yyyy") + " " + WKG.General.Extensions.DateSplit(sdate, new char[] { ' ' }, 1)) : sdate;

                DateTime dt1 = new DateTime();
                dt1 = Convert.ToDateTime(sdate);
                DateTime dt2 = new DateTime();
                dt2 = Convert.ToDateTime(sdbdate);

                int result = DateTime.Compare(dt1, dt2);
                if (result < 0 || result == 0)
                    return false;
                else
                    return true;
            }
            catch { }
            return bStatus;



        }

        public static string GenerateUniqueID()
        {
            DateTime date = DateTime.Now;
            string uniqueID = string.Format("{0}{1}{2}", date.Second, date.Millisecond, Guid.NewGuid().ToString("N").Substring(0, 9));
            return uniqueID;
        }

        public static object IsReqNull(string sValue)
        {
            if (sValue == string.Empty || sValue==null)
                return DBNull.Value;
            else
                return sValue;
        }
        public static string GetCurrencySymbol(string scnrncycd)
        {
            string scrncysymbol = string.Empty;
            return scrncysymbol = (scnrncycd == "GBP" ? "£" : scnrncycd == "EUR" ? "€" : scnrncycd == "USD" ? "$" : scnrncycd == "CZK" ? "Kč" : scnrncycd);
        }
        public static DateTime LfConvertToDateTime(string date)
        {
            try
            {
                return DateTime.Parse(date);
            }
            catch(Exception ex)
            {
                return DateTime.Now;
            }
        }
        public static string ReplaceWhiteSpaces(string textWithWhiteSpaces)
        {
            string res = textWithWhiteSpaces.ToLower();
            res = res.Replace(" ", ""); // normal space (U+0020)
            res = res.Replace(" ", ""); // non-breaking space (U+00A0)

            //res.Replace("\u00A0", "") //non-breaking space (U+00A0)

            return res;
        }

        #endregion
    }
}
