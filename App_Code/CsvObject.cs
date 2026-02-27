using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

public class CsvObject
    {
        public IEnumerable<string[]> Data { get; set; }
        public string[] Header { get; set; }

    /// <summary>
    /// Contiene la informacion del csv obtenido
    /// </summary>
    /// <param name="headerrow"></param>
    /// <param name="enumerable"></param>
    public CsvObject(string reportType, string[] headerrow, IEnumerable<string[]> enumerable)
        {

            this.Header = GetReportTypeColumns(reportType, headerrow).ToArray();
            this.Data = enumerable;
        }

        /// <summary>
        /// Obtiene el numero de columna del dato cuya header se buscar
        /// </summary>
        public int GetPosition(string header)
        {
            int position = -1;
            for (int i = 0; i < Header.Length; i++)
            {
                if(Header[i].ToUpper()==header.ToUpper())
                {
                    position = i;
                    continue;
                }
            }
            return position;
        }


        internal List<string> GetReportTypeColumns(string reportType, string[] headerrow)
        {
            List<string> result = new List<string>();
            switch (reportType)
            {
                //listado sku	asin	price	quantity
                case AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_FLAT_FILE_OPEN_LISTINGS_DATA_:
                    {
                        result.Add("SKU");
                        result.Add("ASIN");
                        result.Add("PRICE");
                        result.Add("QUANTITY");
                        break;
                    }
                //listado sku	product-name	asin	field-name	alert-type	current-value	last-updated	alert-name	status	explanation			
                case AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DEFECT_DATA_:
                    {
                        result.Add("SKU");
                        result.Add("PRODUCT-NAME");
                        result.Add("ASIN");
                        result.Add("FIELD-NAME");
                        result.Add("ALERT-TYPE");
                        result.Add("CURRENT-VALUE");
                        result.Add("LAST-UPDATED");
                        result.Add("ALERT-NAME");
                        result.Add("STATUS");
                        result.Add("EXPLANATION");
                        break;
                    }
                //por defecto se obtienen las cabeceras disponibles en el fichero, NO FUNCIONA PARA JAPON
                default:
                    {
                        for (int i = 0; i < headerrow.Length; i++)
                        {
                            result.Add(headerrow[i]);
                        }
                        break;
                    }
            }
            return result;
        }

        public static CsvObject ReadCSV(int maxRetry, int SleepTimeMS, string reportType, string csvReport, char separator, int numHeaders)
        {
            CsvObject dataCsV = null;

            int numRetry = 1;
            bool result = false;
            while ((!result) && (numRetry < maxRetry))
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(csvReport);
                    if (!Files.IsFileLocked(fileInfo, FileShare.Read))
                    {
                        var contents = File.ReadAllText(csvReport).Split('\n');
                        var csv = from line in contents
                                  select line.Split(separator).ToArray();
                        int headerRows = numHeaders;
                        var headerrow = csv.First();
                        dataCsV = new CsvObject(reportType, headerrow, csv.Skip(headerRows)/*.TakeWhile(r => r.Length > 1 && r.Last().Trim().Length > 0)*/);
                        result = true;
                    }
                    else
                    {
                        Thread.Sleep(numRetry * SleepTimeMS);
                        numRetry++;
                    }

                }
                catch (Exception ex)
                {
                    Thread.Sleep(numRetry * SleepTimeMS);
                    numRetry++;
                }
            }
            // return data;
            return dataCsV;

        }

    }
