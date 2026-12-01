using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {

        private string filepath;

        public string FilePath
        {

            get { return filepath; }
            set { filepath = value; }

        }

        public DeviceStprage(string csv_filepath)
        {
            this.FilePath = csv_filepath;
        }

        public bool fileExists()
        {
            return File.Exists(filepath);
        }


    }
}
