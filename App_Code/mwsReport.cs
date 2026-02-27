using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using MarketplaceWebService;
using MarketplaceWebService.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.UI.WebControls;

public class mwsReport
    {
        /// <summary>
        /// tiempo en milisegundos de espera antes de ejecutar un reintento
        /// </summary>
        public int SleepTimeMS { get; set; }

        /// <summary>
        /// numero maximo de reintentos antes de retornar
        /// </summary>
        public int MaxRetry { get; set; }
        Seller _Seller { get; set; }

        Destination _Destination { get; set; }

        public string ReportType { get; set; }

        public MWSReportsBLL MWS_ReportsBLL { get; set; }

        /// <summary>
        /// Se encarga de acceder a los informes disponibles en MWS report
        /// </summary>
        /// <param name="mRetry"></param>
        /// <param name="SleepTime"></param>
        public mwsReport(int mRetry, int SleepTime, Destination destination, Seller seller)
        {
            MaxRetry = mRetry;
            SleepTimeMS = SleepTime;
            _Destination = destination;
            _Seller = seller;

            MWS_ReportsBLL = new MWSReportsBLL(_Destination);
        }


        /// <summary>
        /// Se encarga de ejecutar una peticion MWS de un REPORT del tipo indicado, y dejarlo en la ruta indicada
        /// </summary>
        /// <param name="reportsPath">ruta destino report</param>
        /// <param name="reportType">tipo report a obtener</param>
        /// <returns></returns>
        public string GetReport(string reportsPath, string reportType)
        {

            int numRetry = 1;
            string filePath = string.Empty;
            try
            {
                string DoneReportStatus = ConfigurationManager.AppSettings["DoneReportStatus"];
                //se crea la peticion del informe deseado
                RequestReportResponse response = MWS_ReportsBLL.MWSInvokeRequestReport(reportType);
                //con el identificador obtenido en la respuesta se espera por su creacion
                //writeResponse(log, response);
                //response.RequestReportResult.ReportRequestInfo.ReportProcessingStatus=="_SUBMITTED_"
                string id = response.RequestReportResult.ReportRequestInfo.ReportRequestId;
                string ReportId = string.Empty;
                string ReportType = string.Empty;
                while (String.IsNullOrEmpty(ReportId) && (numRetry < MaxRetry))
                {
                    try
                    {
                        string status = string.Empty;
                        GetReportRequestListResponse responseList = MWS_ReportsBLL.MWSGetReportRequestList();
                        //writeResponse(log, responseList);
                        GetReportRequestListResult getReportListResult = responseList.GetReportRequestListResult;
                        List<ReportRequestInfo> reportInfoList = getReportListResult.ReportRequestInfo;
                        foreach (ReportRequestInfo reportInfo in reportInfoList)
                        {
                            if (reportInfo.ReportRequestId == id)
                            {
                                status = reportInfo.ReportProcessingStatus;
                                if (reportInfo.ReportProcessingStatus == DoneReportStatus)
                                {
                                    ReportId = reportInfo.GeneratedReportId;
                                    ReportType = reportInfo.ReportType;
                                }
                            }
                        }
                        if (String.IsNullOrEmpty(ReportId))
                        {
                           // label.Text = "Esperando peticion GetReportList [" + SleepTimeMS + "] RequestId[" + id + "] ReportProcessingStatus[" + status + "]";
                           // log.Debug("Esperando peticion GetReportList [" + SleepTimeMS + "] RequestId[" + id + "] ReportProcessingStatus[" + status + "]", true);
                            Thread.Sleep(SleepTimeMS);
                        }
                    }
                    catch (MarketplaceWebServiceException ex)
                    {
                        if (ex.ErrorCode == "RequestThrottled")
                        {
                       // label.Text = "Esperando peticion GetReportList [" + numRetry * SleepTimeMS + "] RequestThrottled";
                        // log.Debug("Esperando peticion GetReportList [" + numRetry * SleepTimeMS + "] RequestThrottled", true);
                        Thread.Sleep(numRetry * SleepTimeMS);
                            numRetry++;
                        }
                        else
                            throw ex;
                    }
                }

                filePath = reportsPath + reportType + ReportId + "_" + _Destination.SellerID + "_" + _Destination.Id + ".csv";
                //GetReportResponse responseReport = mwsReportsBLL.MWSGetReport(filePath, ReportId);
                GetReportResponse responseReport = MWS_ReportsBLL.MWSGetReport(filePath, ReportId);
                //writeResponse(log, responseReport);
            }
            catch (MarketplaceWebServiceException ex)
            {
            throw ex;
            //log.Debug("Caught Exception: " + ex.Message, true);
            //log.Debug("Response Status Code: " + ex.StatusCode, true);
            //log.Debug("Error Code: " + ex.ErrorCode, true);
            //log.Debug("Error Type: " + ex.ErrorType, true);
            //log.Debug("Request ID: " + ex.RequestId, true);
            //log.Debug("XML: " + ex.XML, true);
            //log.Debug("ResponseHeaderMetadata: " + ex.ResponseHeaderMetadata, true);

        }

        return filePath;
        }
        //public string GetReportInThread(string reportsPath, string reportType)
        //{

        //    Thread threadSeller = new Thread(() => GetReport(reportsPath, reportType));
        //    threadSeller.Name = "thread_" + reportType;
        //    threadSeller.Start();

        //    threadSeller.Join();
        //return threadSeller.
        //}


    //private void writeResponse(CompleteLog4Net log, GetReportListResponse response)
    //{
    //    log.Debug("Service Response");
    //    log.Debug("=============================================================================");
    //    log.Debug("");

    //    log.Debug("        GetReportListResponse");
    //    if (response.IsSetGetReportListResult())
    //    {
    //        log.Debug("            GetReportListResult");
    //        GetReportListResult getReportListResult = response.GetReportListResult;
    //        if (getReportListResult.IsSetNextToken())
    //        {
    //            log.Debug("                NextToken");
    //            log.Debug(string.Format("                    {0}", getReportListResult.NextToken));
    //        }
    //        if (getReportListResult.IsSetHasNext())
    //        {
    //            log.Debug("                HasNext");
    //            log.Debug(string.Format("                    {0}", getReportListResult.HasNext));
    //        }
    //        List<ReportInfo> reportInfoList = getReportListResult.ReportInfo;
    //        foreach (ReportInfo reportInfo in reportInfoList)
    //        {
    //            log.Debug("                ReportInfo");
    //            if (reportInfo.IsSetReportId())
    //            {
    //                log.Debug("                    ReportId");
    //                log.Debug(string.Format("                        {0}", reportInfo.ReportId));
    //            }
    //            if (reportInfo.IsSetReportType())
    //            {
    //                log.Debug("                    ReportType");
    //                log.Debug(string.Format("                        {0}", reportInfo.ReportType));
    //            }
    //            if (reportInfo.IsSetReportRequestId())
    //            {
    //                log.Debug("                    ReportRequestId");
    //                log.Debug(string.Format("                        {0}", reportInfo.ReportRequestId));
    //            }
    //            if (reportInfo.IsSetAvailableDate())
    //            {
    //                log.Debug("                    AvailableDate");
    //                log.Debug(string.Format("                        {0}", reportInfo.AvailableDate));
    //            }
    //            if (reportInfo.IsSetAcknowledged())
    //            {
    //                log.Debug("                    Acknowledged");
    //                log.Debug(string.Format("                        {0}", reportInfo.Acknowledged));
    //            }
    //            if (reportInfo.IsSetAcknowledgedDate())
    //            {
    //                log.Debug("                    AcknowledgedDate");
    //                log.Debug(string.Format("                        {0}", reportInfo.AcknowledgedDate));
    //            }
    //        }
    //    }
    //    if (response.IsSetResponseMetadata())
    //    {
    //        log.Debug("            ResponseMetadata");
    //        ResponseMetadata responseMetadata = response.ResponseMetadata;
    //        if (responseMetadata.IsSetRequestId())
    //        {
    //            log.Debug("                RequestId");
    //            log.Debug(string.Format("                    {0}", responseMetadata.RequestId));
    //        }
    //    }

    //    log.Debug("            ResponseHeaderMetadata");
    //    log.Debug("                RequestId");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.RequestId);
    //    log.Debug("                ResponseContext");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.ResponseContext);
    //    log.Debug("                Timestamp");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.Timestamp);
    //}


    //private void writeResponse(CompleteLog4Net log, GetReportResponse response)
    //{

    //    log.Debug("Service Response");
    //    log.Debug("=============================================================================");
    //    log.Debug("");

    //    log.Debug("        GetReportResponse");
    //    if (response.IsSetGetReportResult())
    //    {
    //        log.Debug("            GetReportResult");
    //        GetReportResult getReportResult = response.GetReportResult;
    //        if (getReportResult.IsSetContentMD5())
    //        {
    //            log.Debug("                ContentMD5");
    //            log.Debug(string.Format("                    {0}", getReportResult.ContentMD5));
    //        }
    //    }
    //    if (response.IsSetResponseMetadata())
    //    {
    //        log.Debug("            ResponseMetadata");
    //        ResponseMetadata responseMetadata = response.ResponseMetadata;
    //        if (responseMetadata.IsSetRequestId())
    //        {
    //            log.Debug("                RequestId");
    //            log.Debug(string.Format("                    {0}", responseMetadata.RequestId));
    //        }
    //    }

    //    log.Debug("            ResponseHeaderMetadata");
    //    log.Debug("                RequestId");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.RequestId);
    //    log.Debug("                ResponseContext");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.ResponseContext);
    //    log.Debug("                Timestamp");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.Timestamp);

    //}
    //private void writeResponse(CompleteLog4Net log, RequestReportResponse response)
    //{
    //    log.Debug("Service Response");
    //    log.Debug("=============================================================================");
    //    log.Debug("");

    //    log.Debug("        RequestReportResponse");

    //    if (response.IsSetRequestReportResult())
    //    {
    //        log.Debug("            RequestReportResult");
    //        RequestReportResult requestReportResult = response.RequestReportResult;
    //        ReportRequestInfo reportRequestInfo = requestReportResult.ReportRequestInfo;
    //        log.Debug("                  ReportRequestInfo");

    //        if (reportRequestInfo.IsSetReportProcessingStatus())
    //        {
    //            log.Debug("               ReportProcessingStatus");
    //            log.Debug(string.Format("                                  {0}", reportRequestInfo.ReportProcessingStatus));
    //        }
    //        if (reportRequestInfo.IsSetReportRequestId())
    //        {
    //            log.Debug("                      ReportRequestId");
    //            log.Debug(string.Format("                                  {0}", reportRequestInfo.ReportRequestId));
    //        }
    //        if (reportRequestInfo.IsSetReportType())
    //        {
    //            log.Debug("                           ReportType");
    //            log.Debug(string.Format("                                  {0}", reportRequestInfo.ReportType));
    //        }
    //        if (reportRequestInfo.IsSetStartDate())
    //        {
    //            log.Debug("                            StartDate");
    //            log.Debug(string.Format("                                  {0}", reportRequestInfo.StartDate));
    //        }
    //        if (reportRequestInfo.IsSetEndDate())
    //        {
    //            log.Debug("                              EndDate");
    //            log.Debug(string.Format("                                  {0}", reportRequestInfo.EndDate));
    //        }
    //        if (reportRequestInfo.IsSetSubmittedDate())
    //        {
    //            log.Debug("                        SubmittedDate");
    //            log.Debug(string.Format("                                  {0}", reportRequestInfo.SubmittedDate));
    //        }
    //    }
    //    if (response.IsSetResponseMetadata())
    //    {
    //        log.Debug("            ResponseMetadata");
    //        ResponseMetadata responseMetadata = response.ResponseMetadata;
    //        if (responseMetadata.IsSetRequestId())
    //        {
    //            log.Debug("                RequestId");
    //            log.Debug(string.Format("                    {0}", responseMetadata.RequestId));
    //        }
    //    }

    //    log.Debug("            ResponseHeaderMetadata");
    //    log.Debug("                RequestId");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.RequestId);
    //    log.Debug("                ResponseContext");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.ResponseContext);
    //    log.Debug("                Timestamp");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.Timestamp);

    //}
    //private void writeResponse(CompleteLog4Net log, GetReportRequestListResponse response)
    //{
    //    log.Debug("Service Response");
    //    log.Debug("=============================================================================");
    //    log.Debug("");

    //    log.Debug("        GetReportRequestListResponse");

    //    if (response.IsSetGetReportRequestListResult())
    //    {
    //        log.Debug("            GetReportRequestListResult");
    //        GetReportRequestListResult getReportRequestListResult = response.GetReportRequestListResult;
    //        List<ReportRequestInfo> reportRequestInfoList = getReportRequestListResult.ReportRequestInfo;

    //        foreach (ReportRequestInfo reportRequestInfo in reportRequestInfoList)
    //        {
    //            log.Debug("                  ReportRequestInfo");

    //            if (reportRequestInfo.IsSetReportProcessingStatus())
    //            {
    //                log.Debug("               ReportProcessingStatus");
    //                log.Debug(string.Format("                                  {0}", reportRequestInfo.ReportProcessingStatus));
    //            }
    //            if (reportRequestInfo.IsSetReportRequestId())
    //            {
    //                log.Debug("                      ReportRequestId");
    //                log.Debug(string.Format("                                  {0}", reportRequestInfo.ReportRequestId));
    //            }
    //            if (reportRequestInfo.IsSetGeneratedReportId())
    //            {
    //                log.Debug("                      GeneratedReportId");
    //                log.Debug(string.Format("                                  {0}", reportRequestInfo.GeneratedReportId));
    //            }
    //            if (reportRequestInfo.IsSetReportType())
    //            {
    //                log.Debug("                           ReportType");
    //                log.Debug(string.Format("                                  {0}", reportRequestInfo.ReportType));
    //            }
    //            if (reportRequestInfo.IsSetStartDate())
    //            {
    //                log.Debug("                            StartDate");
    //                log.Debug(string.Format("                                  {0}", reportRequestInfo.StartDate));
    //            }
    //            if (reportRequestInfo.IsSetEndDate())
    //            {
    //                log.Debug("                              EndDate");
    //                log.Debug(string.Format("                                  {0}", reportRequestInfo.EndDate));
    //            }
    //            if (reportRequestInfo.IsSetSubmittedDate())
    //            {
    //                log.Debug("                        SubmittedDate");
    //                log.Debug(string.Format("                                  {0}", reportRequestInfo.SubmittedDate));
    //            }
    //        }
    //    }
    //    if (response.IsSetResponseMetadata())
    //    {
    //        log.Debug("            ResponseMetadata");
    //        ResponseMetadata responseMetadata = response.ResponseMetadata;
    //        if (responseMetadata.IsSetRequestId())
    //        {
    //            log.Debug("                RequestId");
    //            log.Debug(string.Format("                    {0}", responseMetadata.RequestId));
    //        }
    //    }

    //    log.Debug("            ResponseHeaderMetadata");
    //    log.Debug("                RequestId");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.RequestId);
    //    log.Debug("                ResponseContext");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.ResponseContext);
    //    log.Debug("                Timestamp");
    //    log.Debug("                    " + response.ResponseHeaderMetadata.Timestamp);

    //}

}

