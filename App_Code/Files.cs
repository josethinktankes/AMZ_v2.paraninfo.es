using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;


    public static class Files
    {
        /// <summary>
        /// Comprueba si un fichero esta disponible para su uso validando que ya haya finalizado su escritura, este siendo utilizado por otro proceso o no existe
        /// </summary>
        /// <param name="file">Informacion de fichero</param>
        /// <returns>True en caso de que el fichero exista y no este bloqueado</returns>
        public static bool IsFileLocked(FileInfo file, FileShare share=FileShare.None)
        {
            FileStream stream = null;

            try
            {
                stream = file.Open(FileMode.Open, FileAccess.Read, share);
                //stream = file.OpenRead();
            }
            catch (IOException ex)
            {
                return true;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                }
            }

            return false;
        }

  
        public static void DeleteOldFiles(string path, string strDays)
        {
            try
            {
                double days = double.Parse(string.Format("-{0}", strDays));

                DateTime monthAgo = DateTime.Today.AddDays(days);

                foreach (string fileName in Directory.GetFiles(path))
                {
                    if (File.GetCreationTime(fileName) < monthAgo)
                    {
                        File.Delete(fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                //LoggerTxt.AddEvent(string.Format("Error al eliminar ficheros antiguos en la carpeta {0}: {1}", path, ex.ToString()));
            }
        }

         private static string modifiProperty(string v)
        {
            string replacement = Regex.Replace(v, @"\t|\n|\r", "");
            replacement = Regex.Replace(replacement, @";", ".");
            //replacement = Regex.Replace(replacement, @",", " ");
            return replacement;
        }

        private static List<PropertyInfo> RelevantPropertyInfos<T>(IEnumerable<string> propertyNames = null)
        {
            if (!(object.ReferenceEquals(propertyNames, null)) && propertyNames.Count() > 0)
            {
                var propertyInfos = typeof(T).GetProperties().Where(p => propertyNames.Contains(p.Name)).ToDictionary(pi => pi.Name, pi => pi);
                return (from propertyName in propertyNames where propertyInfos.ContainsKey(propertyName) select propertyInfos[propertyName]).ToList();
            }
            else
            {
                var propertyInfos = typeof(T).GetProperties();
                return propertyInfos.ToList();
            }


        }


    }
