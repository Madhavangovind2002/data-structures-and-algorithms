using System;
using System.Xml;
namespace FFXMLArranger
{
    class Program
    {
        static void Main(string[] args)
        {
            Program program = new Program();
            string FFXMLPath = "C:\\Users\\mdhanabalan\\Downloads\\ros810.05-03-25_09-26-0052.xml__638772726059923855__810__SEESCANDY_BE_51.out_COSTCO_SplitDocument_1fb1d972-8e68-4b16-8527-a7a8fa815e98.out";
            XmlDocument ffxmlDocument = new XmlDocument();
            ffxmlDocument.Load(FFXMLPath);
            IDictionary<string, XmlNode> ListOfProcessedParents = new Dictionary<string, XmlNode>();
            List<XmlNode> ListofProcessedNodes = new List<XmlNode>();
            string XPath= "Envelope/Detail/HDR";
            XPath = program.CheckIfSplitterHeaderHasDetailSegment(XPath);
            var listOfHeaders = ffxmlDocument.SelectNodes(XPath);
            // Change the following line in Main:
            // IDictionary<string , string> ListofParentChild = GetListOfParents();
            // to:
            IDictionary<string, string> ListofParentChild = GetListOfParents();
            foreach (XmlNode flatFileSegment in listOfHeaders)
            {
                if (ListofParentChild.ContainsKey(flatFileSegment.Name))
                {
                    string parentName = ListofParentChild[flatFileSegment.Name];
                    XmlAttribute internalTransactionId = flatFileSegment?.Attributes?["InternalTransactionId"];
                    var parentNode = program.CheckAndReturnParentNodeIfPresentInListOFProcessedNodes(ListofProcessedNodes, parentName);
                    //After getting the Parent Node remove that
                    if (internalTransactionId is not null)
                    {
                        flatFileSegment.Attributes.Remove(internalTransactionId);
                    }
                    parentNode.AppendChild(flatFileSegment);
                    ListofProcessedNodes.Add(flatFileSegment);
                }
                else
                {
                    ListofProcessedNodes.Add(flatFileSegment);
                }
            }
        }
        public XmlNode GetParentNodeBasedOnTheInternalTransactionId(string guidOfCurrentTransaction, XmlNodeList parentNodes)
        {
            foreach (XmlNode parentNode in parentNodes)
            {
                var internalTransactionId = parentNode.Attributes["InternalTransactionId"]?.Value;
                if (internalTransactionId == guidOfCurrentTransaction)
                {
                    return parentNode;
                }
            }
            return null;
        }

        // Change the method signature:
        public static IDictionary<string, string> GetListOfParents()
        {

            IDictionary<string, string> ListofParentChild = new Dictionary<string, string>();

            ListofParentChild.Add("SHP", "BEG");

            ListofParentChild.Add("ORD", "SHP");

            ListofParentChild.Add("PCK", "ORD");

            ListofParentChild.Add("ITM", "PCK");

            ListofParentChild.Add("END", "BEG");

            return ListofParentChild;

        }
        public XmlNode CheckAndReturnParentNodeIfPresentInListOFProcessedNodes(List<XmlNode> xmlNodeList, string parentName)
        {
            List<XmlNode> listOfMatchingNode = new List<XmlNode>();
            foreach (XmlNode node in xmlNodeList)
            {
                if (node.Name == parentName)
                {
                    listOfMatchingNode.Add(node);
                }
            }

            if (listOfMatchingNode.Count > 1)
            {
                return listOfMatchingNode[listOfMatchingNode.Count-1];
            }
            else if(listOfMatchingNode.Count==1)
            {
                return listOfMatchingNode[0];
            }
            return null;
        }

        private string CheckIfSplitterHeaderHasDetailSegment(string headerXpath)
        {
            int startIndex= headerXpath.IndexOf("/Detail");
            if (startIndex == -1) return null;
            int endindex = headerXpath.IndexOf("/", startIndex+1);
            if(endindex == -1) return null;
            string headerXPathOftransaction = headerXpath.Substring(0, startIndex) + headerXpath.Substring(endindex, headerXpath.Length-endindex);
            return headerXPathOftransaction;
        }
    }
}