using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cSharpPrac
{
    internal class TestIO
    {
        public void testDir() 
        {
            /*
             * Directory for CRUD of directories
             */

            DirectoryInfo currDir = new DirectoryInfo(".");
            Console.WriteLine(currDir.Name);
            Console.WriteLine(currDir.FullName);
            Console.WriteLine(currDir.Parent);

            DirectoryInfo myDir = new DirectoryInfo(@"C:\Users\farhanshahriar\Desktop");
            Console.WriteLine(myDir.Attributes);
            Console.WriteLine(myDir.CreationTime);

            string path = @"C:\Users\farhanshahriar\Desktop\newDir";
            Console.WriteLine(Directory.Exists(path));

            Directory.CreateDirectory(path);            

            /*
             * File for CRUD of files
             */

            string myPath = path + "\\newFile.txt";
            FileStream fileStream = File.Create(myPath);
            fileStream.Close();
            File.WriteAllText(myPath, "farhan shahriar\n");
            File.AppendAllText(myPath, "farhan ishtiak\n");
            File.AppendAllLines(myPath, new string[] { "gary sobers", "colin ackerman", "midford shams" });

            Console.WriteLine(File.ReadAllText(myPath));
            foreach (var val in File.ReadAllLines(myPath))
            {
                Console.WriteLine(val);
            }

            File.Delete(myPath);

            /*
             * In c# there are mainly 3 categories of Stream
             * 1. FileStream
             *      a. BufferedStream
             *      b. MemorySream # this one stores data temorarily in RAM. we are hardly going to use this.
             * 2. StreamReader/StreamWriter
             * 3. BinaryReader/BinaryWriter
             */

            /*
             * FileStream: reads/writes 1 byte at a time from the RAM. 
             * It does not have any encoding. RAW byte from specific memory location.
             * It is the user's responsibility how they want to represent a byte or chunk of bytes.
             * we are probably never going to use this.
             */

            // FileStream: read/write single byte at a time
            FileStream fstream = new FileStream(myPath, FileMode.Create);
            fstream.WriteByte((byte)'f');
            fstream.WriteByte((byte)'a');
            fstream.WriteByte((byte)'r');
            fstream.WriteByte((byte)'h');
            fstream.WriteByte((byte)'a');
            fstream.WriteByte((byte)'n'); 
            fstream.Position = 0;
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine((char)fstream.ReadByte());
            }
            fstream.Close();

            File.Delete(myPath);

            // FileStream: read/write many bytes at a time. Probably uses bufferedStream in the background
            FileStream fs = File.Open(myPath, FileMode.Create);
            byte[] arr = Encoding.Default.GetBytes("farhan");
            fs.Write(arr, 0, arr.Length);

            fs.Position = 0;
            byte[] arr2 = new byte[arr.Length];
            fs.Read(arr2, 0, arr2.Length);
            Console.WriteLine(Encoding.Default.GetString(arr2));
            fs.Close();

            File.Delete(myPath);

            /*
             * BufferedStream: reads/writes multiple byte at a time from the RAM. 
             * It does not have any encoding. RAW byte from specific memory location.
             * It is the user's responsibility how they want to represent a byte or chunk of bytes.
             * we are probably never going to use this.
             */
            using (FileStream fileStream1 = File.Create(myPath))
            using (BufferedStream bs = new BufferedStream(fileStream1))
            {
                byte[] arr3 = Encoding.Default.GetBytes("niloy ishtiak");
                bs.Write(arr3, 0, arr3.Length);
                bs.Position = 0;

                byte[] arr4 = new byte[arr3.Length];
                bs.Read(arr4, 0, arr4.Length);
                Console.WriteLine(Encoding.Default.GetString(arr4));
            }

            File.Delete(myPath);

            /*
             * StreamWriter/StreamReader: Uses FileStream or BufferedStream in background. 
             * Reads/Writes Texts. Uses Encoding. ex: UTF-8
             * It would consider everything as a string 
             * and store the encoding(ASCII or UTF-8) value in file while writing
             * and decode using the encoding type while reading from a file. 
             * All data unit would have a fixed size of byte/s(either 1 byte or 2 byte etc.).
             * WE ARE MOSTLY GOING YO USE THIS.
             */

            //StreamWriter sw = new StreamWriter(myPath);
            StreamWriter sw = new StreamWriter(myPath, true, Encoding.UTF8);
            //StreamWriter sw = File.CreateText(myPath);
            sw.WriteLine("farhan shahriar");
            sw.WriteLine("another line");
            sw.Close();

            //StreamReader sr = new StreamReader(myPath);
            StreamReader sr = new StreamReader(myPath, Encoding.UTF8);
            //StreamReader sr = File.OpenText(myPath);
            string line = "";
            while ((line = sr.ReadLine()) != null) Console.WriteLine(line);
            sr.Close();

            File.Delete(myPath);


            /*
             * BinaryWriter/BinaryReader: Uses FileStream or BufferedStream in background.
             * Reads/Writes everything int, short, double, float, boolean, char, string etc. 
             * It consider everything as it is. int as int. float as float. 
             * It store the actual binary value of an int(4 bytes) or a double(8 bytes) in file while writing
             * we must know when we wrote which type of data. 
             * Each data unit can be of variable sizes of byte/s.
             * This mostly represents images or video files.
             * WE ARE Sometimes GOING YO USE THIS.
             */
            using (FileStream fileStream2 = File.Create(myPath))
            using (BinaryWriter bw = new BinaryWriter(fileStream2))
            {
                bw.Write(32);
                bw.Write(64L);
                bw.Write(23.22);
                bw.Write(23.22f);
                bw.Write(23.22M);
                bw.Write('c');
                bw.Write("farhan");
                bw.Write(true);
                bw.Write(24242424626246);
            }

            using (FileStream fileStream2 = File.OpenRead(myPath))
            using (BinaryReader br = new BinaryReader(fileStream2))
            {
                Console.WriteLine(br.ReadInt32());
                Console.WriteLine(br.ReadInt64());
                Console.WriteLine(br.ReadDouble());
                Console.WriteLine(br.ReadSingle()); // float
                Console.WriteLine(br.ReadDecimal());
                Console.WriteLine(br.ReadChar());
                Console.WriteLine(br.ReadString());
                Console.WriteLine(br.ReadBoolean());
                Console.WriteLine(br.ReadInt64());
            }

            File.Delete(myPath);
            Directory.Delete(path);
        }
    }
}
