using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKG.PDQ.Core.Domain
{
    public class PDQStatusOutput
    {
        public string Dcc { get; set; } = string.Empty;
        public string PdqInternalErrorStr { get; set; } = string.Empty;
        public string PdqInternalError { get; set; } = string.Empty;
        public string PdqResponseStatus { get; set; } = string.Empty;
        public string RESPONSECODE { get; set; } = string.Empty;
        public string LCustomerMileage { get; set; } = string.Empty;
        public string LTransactionRefNo { get; set; }
        public string LCashbackAmount { get; set; } = string.Empty;
        public string StrCustomerRegNo { get; set; } = string.Empty;
        public string StrSchemeName { get; set; } = string.Empty;
        public string StrCustomerReceipt { get; set; } = string.Empty;
        public string StrPanLast4Digits { get; set; } = string.Empty;
        public string StrPanFirst6Digits { get; set; } = string.Empty;
        public string StrTerminalId_ { get; set; } = string.Empty;
        public string StrMerchantNo { get; set; } = string.Empty;
        public string StrEmvAppicationLabel { get; set; } = string.Empty;
        public string StrEmvAppicationId { get; set; } = string.Empty;
        public string StrCurrencyCode { get; set; } = string.Empty;
        public string StrAuthorisationCode { get; set; } = string.Empty;
        public string CUSTOMERVERIFICATION { get; set; } = string.Empty;
        public string DATAENTRYMETHOD { get; set; } = string.Empty;
        public string BPrintFuelBunkerTotal { get; set; } = string.Empty;
        public string CARDCLASS { get; set; } = string.Empty;
        public int TransactionAmount { get; set; }
        public string OrginalResponse { get; set; } = string.Empty;
        public string PaymentProvider { get; set; } = string.Empty;
        public string PriorRef { get; set; } = string.Empty;
        public bool CancelStatus { get; set; } = false;
    }

    public class ApiPDQStatusOutput
    {
        public string accountType { get; set; }
        public string aid { get; set; }
        public string arc { get; set; }
        public string authorisationCode { get; set; }
        public string balance { get; set; }
        public string budgetNumber { get; set; }
        public string cardEntryType { get; set; }
        public string cardHolderName { get; set; }
        public string cardLanguagePreference { get; set; }
        public string cardSchemeName { get; set; }
        public string cardToken { get; set; }
        public string cardTypeId { get; set; }
        public string chipTransactionReport { get; set; }
        public string currency { get; set; }
        public string customerReceipt { get; set; }
        public string customerReference { get; set; }
        //public Dictionary<string,string> deviceStatus { get; set; }
        public DeviceStatus deviceStatus { get; set; }
        public int dueAmount { get; set; }
        public string errorMessage { get; set; }
        public string expiryDateMMYY { get; set; }
        public string finStatus { get; set; }
        public string iad { get; set; }
        public string issuerResponseCode { get; set; }
        public string maskedCardNumber { get; set; }
        public string merchantAddress { get; set; }
        public string merchantName { get; set; }
        public string merchantReceipt { get; set; }
        public object metadata { get; set; }
        public string mid { get; set; }
        public object moneyRemittanceOptions { get; set; }
        public Dictionary<string, string> multiLanguageErrorMessages { get; set; }
        public Dictionary<string, string> multiLanguageStatusMessages { get; set; }
        public string originalEFTTransactionID { get; set; } = string.Empty;
        public string paymentScenario { get; set; }
        public int requestedAmount { get; set; }
        public string rrn { get; set; }
        public string signatureUrl { get; set; }
        public string statusMessage { get; set; }
        public string tenderType { get; set; }
        public string tid { get; set; }
        public int tipAmount { get; set; }
        public int totalAmount { get; set; }
        public string transactionID { get; set; }
        public string transactionOrigin { get; set; }
        public string transactionReference { get; set; }
        public string tsi { get; set; }
        public string tvr { get; set; }
        public string type { get; set; }
        public string unMaskedPan { get; set; }
        public string verificationMethod { get; set; }
        public long efttimestamp { get; set; }
        public string efttransactionID { get; set; }
        public int tipPercentage { get; set; }
        public bool recoveredTransaction { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
    public class DeviceStatus
    {
        public string applicationName { get; set; } = string.Empty;
        public string applicationVersion { get; set; } = string.Empty;
        public string batteryCharging { get; set; } = string.Empty;
        public string batteryStatus { get; set; } = string.Empty;
        public string batterymV { get; set; } = string.Empty;
        public string bluetoothName { get; set; } = string.Empty;
        public string externalPower { get; set; } = string.Empty;
        public string serialNumber { get; set; } = string.Empty;
        public string statusMessage { get; set; } = string.Empty;
    }
}
