using System.Xml.Linq;

class Program
{
    static void Main()
    {

        XDocument xmlDocument = XDocument.Load("F:\\EDIQUEUE\\Incoming\\Iccnet\\Mapped\\STLOUIS202401\\149825353\\EL4B9XDF1 (1)_1.xml");
        var listOfProcessableElements = xmlDocument
                .Descendants()
                .SelectMany(e => e.Ancestors()
                    .Where(a => a.Name.LocalName != "Envelope" && a.Name.LocalName != "FlatFile"))
                .Distinct();
        foreach (var element in listOfProcessableElements)
        {
            Console.WriteLine($"Element: {element.Name.LocalName}, Value: {element.Value}");
        }
    }
}
