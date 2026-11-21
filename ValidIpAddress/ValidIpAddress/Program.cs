using System;
namespace ValidIPAddress
{
    public class ListOfValidIPAddressProblem 
    {
      public List<string> validPermutaionOfIP = new List<string>();
      static void Main(string[] args)
      {
            ListOfValidIPAddressProblem obj = new ListOfValidIPAddressProblem();
            string ipAddress = "101023";
            obj.validPermutaionOfIP = obj.GetListOfValidIPAddress(ipAddress);
            Console.WriteLine("The List of valid IP address are given below");
            foreach(var item in obj.validPermutaionOfIP)
            {
                Console.WriteLine(item);
            }
        }
      
       public List<string> GetListOfValidIPAddress(string ipAddress) 
       {
         
          // Implementation goes here
          return new List<string>();
        }
        public string RestoreIpAddress(Stack<string>currentPossibleIp)
        {
            string s="";
            foreach(var item in currentPossibleIp)
            {
                s+=item+".";
            }
            return s;
        }
        public bool IsValidIpSubstring(string s)
        {
            int valueOfCurrentString = int.Parse(s);
            if(valueOfCurrentString < 255 & !s.StartsWith("0"))
            {
                return true;
            }
            return false;
        }
    }
}