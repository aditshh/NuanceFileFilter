using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NuanceFileFilter
{
    class Program
    {
        static void Main(string[] args)
        {
            int counter = 0;
            string line;
            List<List<object>> o = new List<List<object>>();
            List<string> lines = new List<string>();
            List<string> nonReceivedLines = new List<string>();

            List<Tuple<string, List<string>>> tuples = new List<Tuple<string, List<string>>>();

            // Read the file and display it line by line.  
            StreamReader file = new StreamReader(@"C:\LocalTestEnvironment\nnc\NNC1012_ADT\NNC1012_ADT Clinical Interface (Delivery).1.LOG");
            string outFile = @"C:\LocalTestEnvironment\nnc\NNC1012_ADT\nnc1012-1.txt";
            while ((line = file.ReadLine()) != null)
            {
                if (line.ToUpper().Contains("RECEIVED MESSAGE"))
                {
                    Console.WriteLine("Received message :  " + line);
                    Tuple<string, List<string>> tup = new Tuple<string, List<string>>(counter.ToString(),new List<string>());
                    
                    lines.Add(line);

                    tup.Item2.AddRange(lines);

                    tuples.Add(tup);

                    counter++;
                }
                else
                {
                    if (lines.Count >0)
                    {
                        tuples[counter - 1].Item2.Add(line);

                        nonReceivedLines.Add(line);
                        lines.Add(line); 
                    }
                }
            }

            List<Tuple<string, List<string>>> importantTuples = new List<Tuple<string, List<string>>>();
            bool postDnFound = false;
            foreach (var tuple in tuples)
            {
                foreach (var item in tuple.Item2)
                {
                    if (item.ToUpper().Contains("POST DOWNLOAD EXECUTING "))
                    {
                        postDnFound = true;
                        break;
                    }
                }

                if (postDnFound == false)
                {
                    importantTuples.Add(tuple);
                }
            }

            string fileName = "";
            string receivedDate = "";
            string dDate = "";

            List<string> finalReport = new List<string>();
            foreach (var importantTuple in importantTuples)
            {
                foreach (var line1 in importantTuple.Item2)
                {
                    if (line1.ToUpper().Contains("RECEIVED MESSAGE"))
                    {
                        receivedDate = line1.Substring(0, 24);
                          int t = line1.IndexOf("'");
                        int t2 = line1.LastIndexOf("'");
                        fileName = line1.Substring(t+1, t2 - t);
                    }
                    if (line1.ToUpper().Contains("DELIVERED"))
                    {
                        dDate = line1.Substring(0, 24);
                    }
                }
                finalReport.Add($"{fileName}, {receivedDate}, {dDate}");
                Console.WriteLine($"{fileName}, {receivedDate}, {dDate}");
            }

            System.IO.File.WriteAllLines(outFile, finalReport.ToArray());
            
            if (importantTuples.Count()==0)
            {
                string[] aaaa = { "Count is 0" };

                System.IO.File.WriteAllLines(outFile, aaaa);
            }

            file.Close();
            System.Console.WriteLine("There were {0} lines.", importantTuples.Count());
            // Suspend the screen.  
            System.Console.ReadLine();
        }
    }
}
