using System;
using System.Xml;
namespace XmlNodeLearning
{
    class Program
    {
        static void Main(string[] args)
        {
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(@"F:\EDIQUEUE\Incoming\Iccnet\Mapped\MIPC202505\GMITEST\Processed\BCE850.INVOICE 3507065010-3_PO10025979_1.xml");
            var node=xmlDocument.SelectSingleNode("//@InternalTransactionId");
            Console.WriteLine(node?.Value);
        }
    }
}