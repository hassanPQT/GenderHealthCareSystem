using BussinessObject.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PRN222_Final.Library;
using Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
	public class VnPayService : IVnPayService
	{
		private readonly IConfiguration _config;

    public VnPayService(IConfiguration config)
    {
        _config = config;
    }

    public string CreatePaymentUrl(PaymentInformationModel model, HttpContext context, string transactionType)
    {
        var vnPay = new VnPayLibrary();
        var timeNow = DateTime.Now;
        var tick = DateTime.Now.Ticks.ToString();

	

			vnPay.AddRequestData("vnp_Version", _config["Vnpay:Version"]);
			vnPay.AddRequestData("vnp_Command", _config["Vnpay:Command"]);
			vnPay.AddRequestData("vnp_TmnCode", _config["Vnpay:TmnCode"]);
			vnPay.AddRequestData("vnp_Amount", ((long)(model.Amount * 100)).ToString());
			vnPay.AddRequestData("vnp_CreateDate", timeNow.ToString("yyyyMMddHHmmss"));
			vnPay.AddRequestData("vnp_ExpireDate", timeNow.AddMinutes(15).ToString("yyyyMMddHHmmss"));
			vnPay.AddRequestData("vnp_CurrCode", _config["Vnpay:CurrCode"]);
			vnPay.AddRequestData("vnp_IpAddr", vnPay.GetIpAddress(context));
			vnPay.AddRequestData("vnp_Locale", _config["Vnpay:Locale"]);
			vnPay.AddRequestData("vnp_OrderInfo", model.OrderDescription);
			vnPay.AddRequestData("vnp_TxnRef", model.OrderId ?? Guid.NewGuid().ToString());
			vnPay.AddRequestData("vnp_OrderType", model.OrderType ?? "other");
			string returnUrl = transactionType switch
			{
				"APPOINTMENT" => _config["Vnpay:ReturnUrlAppointment"],
				"TESTBOOKING" => _config["Vnpay:ReturnUrlTestBooking"],
				_ => _config["Vnpay:ReturnUrlAppointment"]
			};
			vnPay.AddRequestData("vnp_ReturnUrl", returnUrl);

			Console.WriteLine("VNPay TmnCode: " + _config["Vnpay:TmnCode"]);

			return vnPay.CreateRequestUrl(_config["Vnpay:BaseUrl"], _config["Vnpay:HashSecret"]);
    }

    public PaymentResponseModel HandlePaymentCallback(IQueryCollection collection)
    {
        var vnPay = new VnPayLibrary();
        foreach (var (key, value) in collection)
        {
            if (key.StartsWith("vnp_")) vnPay.AddResponseData(key, value);
        }

        var inputHash = collection["vnp_SecureHash"];
        var isValid = vnPay.ValidateSignature(inputHash, _config["Vnpay:HashSecret"]);

        return new PaymentResponseModel
        {
            Success = isValid,
            OrderId = vnPay.GetResponseData("vnp_TxnRef"),
            PaymentId = vnPay.GetResponseData("vnp_TransactionNo"),
            OrderDescription = vnPay.GetResponseData("vnp_OrderInfo"),
            VnPayResponseCode = vnPay.GetResponseData("vnp_ResponseCode"),
            TransactionId = vnPay.GetResponseData("vnp_TransactionNo"),
            PaymentMethod = "VNPay",
            Token = inputHash
        };
    }

	}
}
