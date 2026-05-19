using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    internal class mahasiswa
    {
        private string nim;
        private string name;

        public mahasiswa(string nim, string name)
        {
            this.nim = nim;
            this.name = name;
        }

        public void tampil()
        {
            Console.WriteLine($"nama mahasiswa: {name} nim: {nim}");
        }
    }
}
