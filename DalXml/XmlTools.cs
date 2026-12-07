
namespace Dal;
using System.IO;

using DO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

static class XMLTools
{
    const string s_xmlDir = @"..\xml\";
    static XMLTools()
    {
        if (!Directory.Exists(s_xmlDir))
            Directory.CreateDirectory(s_xmlDir);
    }

    #region SaveLoadWithXMLSerializer
    public static void SaveListToXMLSerializer<T>(List<T> list, string xmlFileName) where T : class
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            using FileStream file = new(xmlFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
            new XmlSerializer(typeof(List<T>)).Serialize(file, list);
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to create xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
    public static List<T> LoadListFromXMLSerializer<T>(string xmlFileName) where T : class
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            if (!File.Exists(xmlFilePath)) return new();

            using FileStream file = new(xmlFilePath, FileMode.Open);
            XmlSerializer x = new(typeof(List<T>));
            var result = x.Deserialize(file) as List<T>;

            if (result != null) return result;

            file.Close();
            File.Delete(xmlFilePath);
            return new();
        }
        catch (Exception ex)
        {
            try
            {
                if (File.Exists(xmlFilePath))
                    File.Delete(xmlFilePath);
            }
            catch { }

            if (ex is InvalidOperationException || ex.Message.Contains("XML"))
                return new();

            throw new DalXMLFileLoadCreateException($"fail to load xml file: {xmlFilePath}, {ex.Message}");
        }
    }
    #endregion

    #region SaveLoadWithXElement
    public static void SaveListToXMLElement(XElement rootElem, string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            rootElem.Save(xmlFilePath);
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to create xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
    public static XElement LoadListFromXMLElement(string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            if (File.Exists(xmlFilePath))
            {
                XElement root = XElement.Load(xmlFilePath);

                
                if (xmlFileName == "data-config.xml" && root.Element("Clock") == null)
                {
                    File.Delete(xmlFilePath);
                }
                else
                {
                    return root;
                }
            }

            

            if (xmlFileName == "data-config.xml")
            {
                XElement configRoot = new("data-config");
                configRoot.Add(new XElement("NextOrderId", "1000"));
                configRoot.Add(new XElement("NextCourierId", "1000"));
                configRoot.Add(new XElement("NextDeliveryId", "2000"));
                configRoot.Add(new XElement("Clock", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")));
                configRoot.Add(new XElement("ManagerId", "312548967"));
                configRoot.Add(new XElement("ManagerPassword", "Sarona123"));
                configRoot.Add(new XElement("CompanyAddress", "מתחם שרונה, תל אביב-יפו"));
                configRoot.Add(new XElement("Latitude", "32.0688"));
                configRoot.Add(new XElement("Longitude", "34.7865"));
                configRoot.Add(new XElement("MaxCompanyDeliveryDistance", "50"));
                configRoot.Add(new XElement("AvgSpeedCar", "35.6"));
                configRoot.Add(new XElement("AvgSpeedMoto", "32"));
                configRoot.Add(new XElement("AvgSpeedBike", "32"));
                configRoot.Add(new XElement("AvgSpeedWalk", "4.0"));
                configRoot.Add(new XElement("MaxDeliveryTime", "01:00:00"));
                configRoot.Add(new XElement("RiskTime", "00:45:00"));
                configRoot.Add(new XElement("InactiveTime", "01:30:00"));
                configRoot.Save(xmlFilePath);
                return configRoot;
            }

            // לקבצים אחרים, צור קובץ ריק
            XElement rootElem = new(xmlFileName);
            rootElem.Save(xmlFilePath);
            return rootElem;
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to load xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
    #endregion

    #region XmlConfig
    public static int GetAndIncreaseConfigIntVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        int nextId = root.ToIntNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        root.Element(elemName)?.SetValue((nextId + 1).ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
        return nextId;
    }
    public static int GetConfigIntVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        int num = root.ToIntNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return num;
    }
    public static DateTime GetConfigDateVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        DateTime dt = root.ToDateTimeNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return dt;
    }
    public static void SetConfigIntVal(string xmlFileName, string elemName, int elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue((elemVal).ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    public static void SetConfigDateVal(string xmlFileName, string elemName, DateTime elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue((elemVal).ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    public static string GetConfigStringVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        string str = (string?)root.Element(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return str;
    }
    internal static void SetConfigStringVal(string xmlFileName, string elemName, string elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue(elemVal);// We deleted ToString becouse the elemval is already string
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    public static string? GetConfigStringNVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        string str = (string?)root.Element(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return str;
    }
    internal static void SetConfigStringNVal(string xmlFileName, string elemName, string? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue(elemVal ?? "");// We deleted ToString becouse the elemval is already string
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    internal static double GetConfigDoubleVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        double num = root.ToDoubleNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return num;
    }

    internal static void SetConfigDoubleVal(string xmlFileName, string elemName, double elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue(elemVal.ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    internal static double? GetConfigDoubleNVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        double num = root.ToDoubleNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return num;
    }

    internal static void SetConfigDoubleNVal(string xmlFileName, string elemName, double? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue(elemVal?.ToString() ?? "");
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    internal static TimeSpan GetConfigTimeSpanVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        TimeSpan timeSpn = root.ToTimeSpanNullable(elemName) ?? throw new FormatException($"can't convert:  {xmlFileName}, {elemName}");
        return timeSpn;
    }

    internal static void SetConfigTimeSpanVal(string xmlFileName, string elemName, TimeSpan elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        root.Element(elemName)?.SetValue((elemVal).ToString());
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    #endregion


    #region ExtensionFuctions
    public static T? ToEnumNullable<T>(this XElement element, string name) where T : struct, Enum =>
        Enum.TryParse<T>((string?)element.Element(name), out var result) ? (T?)result : null;
    public static DateTime? ToDateTimeNullable(this XElement element, string name) =>
        DateTime.TryParse((string?)element.Element(name), out var result) ? (DateTime?)result : null;
    public static double? ToDoubleNullable(this XElement element, string name) =>
        double.TryParse((string?)element.Element(name), out var result) ? (double?)result : null;
    public static int? ToIntNullable(this XElement element, string name) =>
        int.TryParse((string?)element.Element(name), out var result) ? (int?)result : null;
    public static TimeSpan? ToTimeSpanNullable(this XElement element, string name) =>
   TimeSpan.TryParse((string?)element.Element(name), out var result) ? (TimeSpan?)result : null;

    #endregion

}
