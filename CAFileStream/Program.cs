namespace CAFileStream
{
     class Program
    {
        static void Main(string[] args)
        {
            // Example01();
            //Example02();
            //Example03();
            Example07();
            Console.ReadKey();
            
        }
        static void Example01()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample.txt";
            using (var fs = new FileStream(path,FileMode.Open,FileAccess.ReadWrite))
            {
                Console.WriteLine($"Length: {fs.Length} Byte(s)");
                Console.WriteLine($"Can Read: {fs.CanRead} ");
                Console.WriteLine($"Can Write: {fs.CanWrite} ");
                Console.WriteLine($"Can Seek: {fs.CanSeek} ");
                Console.WriteLine($"can Timeout: {fs.CanTimeout} ");
                Console.WriteLine($"Position: {fs.Position} ");
                fs.WriteByte(65);
                Console.WriteLine($"Position: {fs.Position}");
                fs.WriteByte(66);
                fs.WriteByte(13);
                for (byte i = 65; i < 123; i++)
                {
                    fs.WriteByte(i);
                }


            }
        }
        static void Example02()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample.txt";
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite))
            {

                byte[] data = new byte[fs.Length];
                int numBytesToRead=(int)fs.Length;
                int numBytesRead = 0;
                while (numBytesToRead > 0)
                {
                    int n=fs.Read(data, numBytesRead, numBytesToRead);
                    if(n==0)
                        break;
                    numBytesRead += n;
                    numBytesToRead -= n;
                }
                foreach (var b in data)
                {
                    Console.WriteLine(b);
                }
                string newPath = "C:\\Users\\Hp\\Desktop\\sample1.txt";
                using (var fsw = new FileStream(newPath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                {
                    fsw.Write(data, 0, data.Length);

                }
            }

        }
        static void Example03()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample2.txt";
            using (var fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {
                fs.Seek(20, SeekOrigin.Begin);
                fs.WriteByte(65);
                fs.Position = 0;
                for (int i = 0; i < fs.Length; i++)
                {
                    Console.WriteLine(fs.ReadByte());
                }

              
            }

        }
        static void Example04()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample3.txt";
            using (var sw = new StreamWriter(path))
            {
                sw.WriteLine("This is");
                sw.WriteLine("Is");
                sw.WriteLine("c#");
            }
        }
        static void Example05()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample3.txt";
            using (var sr = new StreamReader(path))
            {
                while (sr.Peek() > 0)
                {
                    Console.Write((char)sr.Read());
                }
            }
        }
        static void Example06()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample3.txt";
            using (var sr = new StreamReader(path))
            {
                string line;
                while ((line=sr.ReadLine())is not null)
                {
                    Console.WriteLine(line);
                }
            }
        }
        static void Example08()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample5.txt";
            string text ="C# Is Amazing Language";
            
            File.WriteAllText(path, text);
        }
        static void Example09()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample5.txt";
           
            var result= File.ReadAllText(path);
            Console.WriteLine(result);
        }
        static void Example10()
        {
            string path = "C:\\Users\\Hp\\Desktop\\sample5.txt";

            var lines = File.ReadAllLines(path);
            foreach (var line in lines)
            {
                Console.WriteLine(line);
            }
        }
    }

}
