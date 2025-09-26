using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.Runtime.ConstrainedExecution;
using System.Text.Json;
using System.Diagnostics;
using WSCorreio;
using static System.Net.WebRequestMethods;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System;
using System.ComponentModel;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.Runtime.CompilerServices;

namespace CEP.DATA
{
    public class CEPViaCEP
    {
        public string cep { get; set; }
        public string logradouro { get; set; }
        public string complemento { get; set; }
        public string bairro { get; set; }
        public string localidade { get; set; }
        public string uf { get; set; }
        public string ibge { get; set; }
        public string gia { get; set; }
        public string ddd { get; set; }
        public string siafi { get; set; }
    }


    public class CEPBrasilAPI
    {
        public string cep { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string neighborhood { get; set; }
        public string street { get; set; }
        public string service { get; set; }
    }


    public class CEPOpenCEP
    {
        public string cep { get; set; }
        public string logradouro { get; set; }
        public string complemento { get; set; }
        public string bairro { get; set; }
        public string localidade { get; set; }
        public string uf { get; set; }
        public string ibge { get; set; }
    }

    public class ConsultaCEP
    {
        private static HttpClient client;

        private string _Cep;
        private string _Logradouro;
        private string _Complemento;
        private string _Localidade;
        private string _Bairro;
        private string _UF;
        private string _IBGE;
        private string _GIA;
        private string _DDD;
        private string _SIAFI;
        private string _API;

        public string Cep { get => _Cep; set => _Cep = value; }
        public string Logradouro { get => _Logradouro; set => _Logradouro = value; }
        public string Complemento { get => _Complemento; set => _Complemento = value; }
        public string Localidade { get => _Localidade; set => _Localidade = value; }
        public string Bairro { get => _Bairro; set => _Bairro = value; }
        public string UF { get => _UF; set => _UF = value; }
        public string IBGE { get => _IBGE; set => _IBGE = value; }
        public string GIA { get => _GIA; set => _GIA = value; }
        public string DDD { get => _DDD; set => _DDD = value; }
        public string SIAFI { get => _SIAFI; set => _SIAFI = value; }
        public string API { get => _API; set => _API = value; }


        private static void LogErrorToEventViewer(string errorMessage)
        {
            //string appName = "Consulta on-line de CEP";
            //using (EventLog eventLog = new EventLog("Application"))
            //{
            //    eventLog.Source = appName;
            //    eventLog.WriteEntry(errorMessage, EventLogEntryType.Error);
            //} 
        }
        

        public override string ToString()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            options.Converters.Add(new JsonDateTimeConverter());
            options.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;          string Result = JsonSerializer.Serialize(this, options);
            return Result;
        }

        private static async Task<ConsultaCEP> Map_ViaCEP(CEPViaCEP oViaCEP)
        {
            {
                ConsultaCEP _return = new ConsultaCEP();
                _return._Cep = oViaCEP.cep;
                _return.Logradouro = oViaCEP.logradouro;
                _return.Complemento = oViaCEP.complemento;
                _return.Localidade = oViaCEP.localidade;
                _return.Bairro = oViaCEP.bairro;
                _return.UF = oViaCEP.uf;
                _return.IBGE = oViaCEP.ibge;
                _return.GIA = oViaCEP.gia;
                _return.DDD = oViaCEP.ddd;
                _return.SIAFI = oViaCEP.siafi;
                _return.API = "https://viacep.com.br/ws/";
                return _return;
            }
        }
        private static async Task<ConsultaCEP> Map_OpenCEP(CEPOpenCEP openCEP)
        {
            ConsultaCEP _return = new ConsultaCEP();
            _return.Cep = openCEP.cep;
            _return.Logradouro = openCEP.logradouro;
            _return.Complemento = openCEP.complemento;
            _return.Localidade = openCEP.localidade;
            _return.Bairro = openCEP.bairro;
            _return.UF = openCEP.uf;
            _return.IBGE = openCEP.ibge;
            _return.GIA = string.Empty;
            _return.DDD = string.Empty;
            _return.SIAFI = string.Empty;
            _return.API = "https://opencep.com/v1/";
            return _return;
        }
        private static async Task<ConsultaCEP> Map_BrasilCEP(CEPBrasilAPI brasilAPI)
        {
            ConsultaCEP _return = new ConsultaCEP();
            _return.Cep = brasilAPI.cep;
            _return.Logradouro = brasilAPI.street;
            _return.Complemento = "";
            _return.Localidade = brasilAPI.city;
            _return.Bairro = brasilAPI.neighborhood;
            _return.UF = brasilAPI.state;
            _return.IBGE = "";
            _return.GIA = "";
            _return.DDD = "";
            _return.SIAFI = "";
            _return.API = "https://brasilapi.com.br/api/cep/v1/";
            return _return;
        }

        private static async Task<ConsultaCEP> Map_CEPCorreio(enderecoERP oEndereco)
        {
            ConsultaCEP _return = new ConsultaCEP();
            _return.Cep = oEndereco.cep;
            _return.Logradouro = oEndereco.end;
            _return.Complemento = oEndereco.complemento2;
            _return.Localidade = oEndereco.cidade;
            _return.Bairro = oEndereco.bairro;
            _return.UF = oEndereco.uf;
            _return.IBGE = string.Empty;
            _return.GIA = string.Empty;
            _return.DDD = string.Empty;
            _return.SIAFI = string.Empty;
            _return.API = "https://apps.correio.com.br/SigepMasterJPA/AtendeClienteService/AtendeCliente?esdl";
            return _return;
        }

        public static async Task<ConsultaCEP?> BuscaCEP(string strCEP)
        {
            ConsultaCEP? oRetorno = null;
            using (HttpClientHandler oHttpClientHandler = new HttpClientHandler())
            {
                string url = "";
                using (client = new HttpClient())
                {
                    url = $"https://viacep.com.br/ws/{strCEP}/json/";
                    try
                    {
                        HttpResponseMessage response = await client.GetAsync(url);
                        if (response.IsSuccessStatusCode)
                        {
                            string jsonContent = await response.Content.ReadAsStringAsync();

                            try
                            {
                                CEPViaCEP oViaCEP = JsonSerializer.Deserialize<CEPViaCEP>(jsonContent);
                                if (oViaCEP.cep != null)
                                {
                                    oRetorno = await Map_ViaCEP(oViaCEP);
                                }
                            }
                            catch (System.Exception ex)
                            {
                                LogErrorToEventViewer(ex.Message);
                            }
                        }
                    }
                    catch (System.Exception ex)
                    {
                        LogErrorToEventViewer(ex.Message);
                    }

                    if (oRetorno == null)
                    {
                        url = $"https://brasilapi.com.br/api/cep/v1/{strCEP}";
                        try
                        {
                            HttpResponseMessage response = await client.GetAsync(url);
                            if (response.IsSuccessStatusCode)
                            {
                                string jsonContext = await response.Content.ReadAsStringAsync();
                                try
                                {
                                    CEPBrasilAPI oBrasilAPI = JsonSerializer.Deserialize<CEPBrasilAPI>(jsonContext);
                                    if (oBrasilAPI.cep != null)
                                    {
                                        oRetorno = await Map_BrasilCEP(oBrasilAPI);
                                    }
                                }
                                catch (System.Exception ex)
                                {
                                    LogErrorToEventViewer(ex.Message);
                                }
                            }
                        }
                        catch (System.Exception ex)
                        {
                            LogErrorToEventViewer(ex.Message);
                        }

                        if (oRetorno == null)
                        {
                            url = $"https://opencep.com/v1/{strCEP}";
                            try
                            {
                                HttpResponseMessage response = await client.GetAsync(url);
                                if (response.IsSuccessStatusCode)
                                {
                                    string jsonContext = await response.Content.ReadAsStringAsync();
                                    try
                                    {
                                        CEPOpenCEP oOpenCEP = JsonSerializer.Deserialize<CEPOpenCEP>(jsonContext);
                                        if (oOpenCEP.cep != null)
                                        {
                                            oRetorno = await Map_OpenCEP(oOpenCEP);
                                        }
                                    }
                                    catch (System.Exception ex)
                                    {
                                        LogErrorToEventViewer(ex.Message);
                                    }
                                }
                            }
                            catch (System.Exception ex)
                            {
                                LogErrorToEventViewer(ex.Message);
                            }
                        }
                    }
                }

                if (oRetorno == null)
                {
                    try
                    {
                        AtendeClienteClient correiosService = new AtendeClienteClient();
                        await correiosService.OpenAsync();
                        WSCorreio.consultaCEPResponse resposta = await correiosService.consultaCEPAsync(strCEP);
                        oRetorno = await Map_CEPCorreio(resposta.@return);
                        if (oRetorno.Cep == null) oRetorno = null;
                        await correiosService.CloseAsync();
                    }
                    catch (System.Exception ex)
                    {
                        LogErrorToEventViewer(ex.Message);
                    }
                }
            }
            return oRetorno;
        }
    }
}

