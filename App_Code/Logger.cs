using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.IO;
using System.Threading;

public static class LoggerTxt
{
    public static void AddEvent(string message)
    {
        string fullfilePath = ConfigurationManager.AppSettings["RutaLog"];
        string dir = Path.GetDirectoryName(fullfilePath);
        string fileName = Path.GetFileNameWithoutExtension(fullfilePath);
        string fileExtension = Path.GetExtension(fullfilePath);
        string filePath = dir + "\\" + fileName + DateTime.Now.Date.ToString("yyyyMMdd") + fileExtension;
        TextWriter streamWriter;
        if (File.Exists(filePath))
        {
            while (FicheroBloqueado(filePath))
            {
                Thread.Sleep(4000);
            }
            streamWriter = File.AppendText(filePath);
        }
        else
            streamWriter = File.CreateText(filePath);

        StringBuilder sb = new StringBuilder();
        sb.AppendFormat("\t{0}:\t{1}", DateTime.Now.ToString(), message);
        streamWriter.WriteLine(sb.ToString());

        streamWriter.Flush();

        streamWriter.Close();

        Console.WriteLine(sb.ToString());

    }
    public static bool FicheroBloqueado(string filePath)
    {
        FileInfo file = new FileInfo(filePath);
        FileStream stream = null;

        try
        {
            stream = file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException)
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

}

