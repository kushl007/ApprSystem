using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApprSystem_Utility
{
    public class ErrorLogUtility
    {
		private static ErrorLogUtility obj = null;
		public static ErrorLogUtility GetInstance()
		{
			if (obj == null)
			{
				obj = new ErrorLogUtility();
			}
			return obj;
		}

		public void LogErrorMessage(string msg)
		{
			string path = @"C:\Users\kusal\OneDrive\Desktop\error\Errorlog.txt";

			using (StreamWriter sw = new StreamWriter(path, append: true))
			{
				sw.WriteLine("\n" + DateTime.Now.ToString() + "\n");
				sw.WriteLine(msg);
				sw.WriteLine("----------------------------------------------------------");

			}
		}
	}
}
